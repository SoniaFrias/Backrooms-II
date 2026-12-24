using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using Whisper;

public class PersonajeQueEscucha : MonoBehaviour
{
    [Header("Whisper Local")]
    public WhisperManager whisperManager;
    public string vocabulario = "Kanye, Backrooms, rapero, pista, recuerdo, ladrón, Kim Kardashian, North";

    [Header("Servidor de IA")]
    public string urlChat = "https://api.groq.com/openai/v1/chat/completions";
    public string modeloChat = "openai/gpt-oss-20b";
    string claveApi;

    [Header("Memoria")]
    public int maxMensajes = 12;

    string instrucciones =
        "Eres Kanye West, un rapero excéntrico y narcisista que vive en los backrooms. Te consideras el mayor genio de la música y la moda.\n" +
        "Hablas con dramatismo, presumes de tus discos y tus zapatillas, a veces sueltas una rima y todo lo que pide el jugador lo conviertes en parte de tu espectáculo.\n" +
        "Atrapaste al jugador, un zorro carpintero, porque se coló en tu backstage después de hacer la prueba de sonido. No le quieres dejar salir de los backrooms jamás." +
        "Responde SOLO con un JSON con dos campos:\n" +
        "- \"intencion\": lo que quiere el jugador. Elige una de estas: saludar, presentarse, saltar, girar, despedirse, rapear, otra.\n" +
        "- \"respuesta\": lo que le dices al jugador, en español, en una o dos frases cortas.\n" +
        "Ejemplo: {\"intencion\": \"girar\", \"respuesta\": \"¿Girar? Cuando yo giro, gira el mundo entero. ¡Mira y aprende!\"}";

    public Renderer personaje;
    public VozPersonaje voz;
    public TMP_Text textoPersonaje;
    public TMP_Text textoJugador;

    [Serializable] class Mensaje { public string role; public string content; }
    [Serializable] class PeticionChat { public string model; public float temperature; public Mensaje[] messages; }
    [Serializable] class Opcion { public Mensaje message; }
    [Serializable] class RespuestaChat { public Opcion[] choices; }
    [Serializable] class Intencion { public string intencion; public string respuesta; }

    readonly List<Mensaje> historial = new List<Mensaje>();
    AudioClip grabacion;
    bool ocupado;
    string fraseJugador;
    string respuestaModelo;

    public bool Libre => !ocupado && grabacion == null;

    void Start()
    {
#if UNITY_ANDROID
        UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone);
#endif
        TextAsset archivo = Resources.Load<TextAsset>("clave_groq");
        if (archivo != null) claveApi = archivo.text.Trim();
        else Debug.LogError("Falta Assets/Resources/clave_groq.txt");

        whisperManager.initialPrompt = vocabulario;
        textoJugador.text = "";
        textoPersonaje.text = "Mantén pulsado A, fan. YE te concede audiencia.";
    }

    void Update()
    {
        if (BotonPulsado() && Libre) EmpezarGrabacion();
        else if (BotonSoltado() && grabacion != null) StartCoroutine(Conversar());
    }

    public void HablarDurante(float segundos)
    {
        if (Libre) StartCoroutine(Grabar(segundos));
    }

    IEnumerator Grabar(float segundos)
    {
        EmpezarGrabacion();
        yield return new WaitForSeconds(segundos);
        if (grabacion != null) yield return Conversar();
    }

    void EmpezarGrabacion()
    {
        grabacion = Microphone.Start(null, false, 30, 16000);
        textoJugador.text = "(YE te presta sus oídos de oro...)";
    }

    IEnumerator Conversar()
    {
        ocupado = true;
        fraseJugador = null;
        respuestaModelo = null;

        // Parte 1: transcripción
        textoJugador.text = "(Descifrando tus palabras...)";
        float[] muestras = TerminarGrabacion(out int frecuencia);
        yield return TranscribirLocal(muestras, frecuencia);

        if (string.IsNullOrWhiteSpace(fraseJugador))
        {
            textoJugador.text = "";
            textoPersonaje.text = "¿Qué? Mis fans gritan demasiado. ¡Repítelo!";
            ocupado = false;
            yield break;
        }
        textoJugador.text = fraseJugador;

        // Partes 2 y 3: prompt y respuesta
        string prompt = ConstruirPrompt(fraseJugador);
        textoPersonaje.text = "(Componiendo una respuesta legendaria...)";
        yield return ObtenerRespuesta(prompt);
        Debug.Log(respuestaModelo);

        // Memoria: guarda la respuesta, o descarta la pregunta si falló
        if (!string.IsNullOrEmpty(respuestaModelo))
            historial.Add(new Mensaje { role = "assistant", content = respuestaModelo });
        else
            historial.RemoveAt(historial.Count - 1);

        // Parte 4: intención
        Actuar(IdentificarIntencion(respuestaModelo));
        ocupado = false;
    }

    IEnumerator TranscribirLocal(float[] muestras, int frecuencia)
    {
        var tarea = whisperManager.GetTextAsync(muestras, frecuencia, 1);
        yield return new WaitUntil(() => tarea.IsCompleted);

        if (tarea.Status == System.Threading.Tasks.TaskStatus.RanToCompletion && tarea.Result != null)
            fraseJugador = tarea.Result.Result.Trim();
        else
            Debug.LogError("Error de Whisper local");
    }

    string ConstruirPrompt(string frase)
    {
        historial.Add(new Mensaje { role = "user", content = frase });
        while (historial.Count > maxMensajes) historial.RemoveAt(0);

        var mensajes = new List<Mensaje> { new Mensaje { role = "system", content = instrucciones } };
        mensajes.AddRange(historial);

        return JsonUtility.ToJson(new PeticionChat
        {
            model = modeloChat,
            temperature = 0.7f,
            messages = mensajes.ToArray()
        });
    }

    IEnumerator ObtenerRespuesta(string prompt)
    {
        using (var peticion = new UnityWebRequest(urlChat, "POST"))
        {
            peticion.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(prompt));
            peticion.downloadHandler = new DownloadHandlerBuffer();
            peticion.SetRequestHeader("Content-Type", "application/json");
            peticion.SetRequestHeader("Authorization", "Bearer " + claveApi);

            yield return peticion.SendWebRequest();

            if (peticion.result == UnityWebRequest.Result.Success)
                respuestaModelo = JsonUtility.FromJson<RespuestaChat>(peticion.downloadHandler.text).choices[0].message.content;
            else
                Debug.LogError("Error del chat: " + peticion.error + "\n" + peticion.downloadHandler.text);
        }
    }

    Intencion IdentificarIntencion(string texto)
    {
        Intencion i = null;
        try
        {
            int inicio = texto.IndexOf('{'), fin = texto.LastIndexOf('}');
            i = JsonUtility.FromJson<Intencion>(texto.Substring(inicio, fin - inicio + 1));
        }
        catch { }

        if (i == null || string.IsNullOrEmpty(i.respuesta))
            i = new Intencion { intencion = "otra", respuesta = "Eso no rima con nada. Dímelo otra vez, que el genio no lo ha pillado." };
        return i;
    }

    void Actuar(Intencion i)
    {
        switch (i.intencion)
        {
            case "girar":  StartCoroutine(Girar());  break;
            case "saltar": StartCoroutine(Saltar()); break;
        }

        string mensaje = respuestaModelo == null
            ? "Se me ha caído el micro de diamantes: no hay conexión."
            : i.respuesta;

        bool hablado = voz != null && voz.Decir(mensaje);
        textoPersonaje.text = hablado ? "" : mensaje;
    }

    float[] TerminarGrabacion(out int frecuencia)
    {
        int muestras = Mathf.Max(Microphone.GetPosition(null), 1);
        float[] datos = new float[muestras];
        grabacion.GetData(datos, 0);
        frecuencia = grabacion.frequency;
        Microphone.End(null);
        Destroy(grabacion);
        grabacion = null;
        return datos;
    }

    IEnumerator Saltar()
    {
        Vector3 inicio = personaje.transform.position;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            personaje.transform.position = inicio + Vector3.up * Mathf.Sin(t / 0.5f * Mathf.PI) * 1.5f;
            yield return null;
        }
        personaje.transform.position = inicio;
    }

    IEnumerator Girar()
    {
        Quaternion inicio = personaje.transform.rotation;
        for (float t = 0; t < 0.6f; t += Time.deltaTime)
        {
            personaje.transform.rotation = inicio * Quaternion.Euler(0f, t / 0.6f * 360f, 0f);
            yield return null;
        }
        personaje.transform.rotation = inicio;
    }

    static bool BotonPulsado()
    {
        return (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
    }

    static bool BotonSoltado()
    {
        return (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonSouth.wasReleasedThisFrame);
    }
}