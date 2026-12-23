using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lee el volumen del micrófono 
/// Microphone.Start graba en bucle en un AudioClip; cada frame se copian las últimas
/// muestras con GetData y se calcula el pico de amplitud.
///
/// Detalles para móvil:
///  - Se pide el permiso con Application.RequestUserAuthorization y no se arranca
///    el micrófono hasta tenerlo; mientras tanto se vuelve a comprobar en Update.
///  - Se usa la frecuencia que admite el dispositivo (GetDeviceCaps), no una fija.
///  - Se espera a que el micrófono empiece a escribir (GetPosition > 0); si no
///    arranca en unos segundos, se reinicia.
///  - Cada móvil da niveles distintos, así que se estima el ruido de fondo y la
///    voz se mide por encima de él (NivelVoz).
/// Sin micrófono se puede simular el grito con Espacio o el botón A.
/// </summary>
public class SensorMicrofono : MonoBehaviour
{
    public static SensorMicrofono Instancia { get; private set; }

    public int frecuenciaPreferida = 48000;
    public int muestrasVentana = 1024;
    public float suavizado = 10f;
    [Tooltip("Velocidad con la que el ruido de fondo sigue al nivel cuando hay sonido")]
    public float adaptacionRuido = 0.5f;
    public float segundosMaximosArranque = 3f;

    /// <summary>Pico de volumen entre 0 y 1 (suavizado).</summary>
    public float Nivel { get; private set; }
    /// <summary>Nivel por encima del ruido de fondo (0-1): lo que cuenta como voz.</summary>
    public float NivelVoz { get; private set; }
    public float RuidoFondo { get; private set; }
    public bool Disponible { get; private set; }

    private enum EstadoMicro { SinPermiso, Arrancando, Grabando, SinDispositivo }
    private EstadoMicro estado = EstadoMicro.SinPermiso;

    private AudioClip grabacion;
    private string dispositivo;
    private float[] ventana;
    private float tiempoArrancando;

    void Awake()
    {
        Instancia = this;
        ventana = new float[muestrasVentana];
    }

    void Start()
    {
        if (!Application.HasUserAuthorization(UserAuthorization.Microphone))
            Application.RequestUserAuthorization(UserAuthorization.Microphone);
    }

    void Update()
    {
        // Máquina de estados en Update en lugar de corrutinas con bucles de espera
        switch (estado)
        {
            case EstadoMicro.SinPermiso:
                if (Application.HasUserAuthorization(UserAuthorization.Microphone)) Arrancar();
                break;
            case EstadoMicro.Arrancando:
                ComprobarArranque();
                break;
        }

        bool simulando = Simulando();
        float pico = estado == EstadoMicro.Grabando ? LeerPico() : 0f;
        if (simulando) pico = 1f;
        Nivel = Mathf.Lerp(Nivel, pico, suavizado * Time.deltaTime);

        // El ruido de fondo baja rápido y sube despacio: así no "se come" la voz
        float velocidad = Nivel < RuidoFondo ? 5f : adaptacionRuido;
        RuidoFondo = Mathf.Lerp(RuidoFondo, Nivel, velocidad * Time.deltaTime);
        NivelVoz = simulando ? 1f : Mathf.Clamp01((Nivel - RuidoFondo) * 4f);
    }

    void Arrancar()
    {
        if (Microphone.devices.Length == 0)
        {
            estado = EstadoMicro.SinDispositivo;
            Debug.LogWarning("No hay micrófono: se usará Espacio / botón A para simularlo.");
            return;
        }

        dispositivo = Microphone.devices[0];
        Microphone.GetDeviceCaps(dispositivo, out int minima, out int maxima);
        // 0 y 0 significa que admite cualquier frecuencia
        int frecuencia = (minima == 0 && maxima == 0) ? frecuenciaPreferida : Mathf.Clamp(frecuenciaPreferida, minima, maxima);

        grabacion = Microphone.Start(dispositivo, true, 1, frecuencia);
        tiempoArrancando = 0f;
        estado = grabacion != null ? EstadoMicro.Arrancando : EstadoMicro.SinDispositivo;
        Debug.Log("Micrófono usado: " + dispositivo + " a " + frecuencia + " Hz");
    }

    void ComprobarArranque()
    {
        if (Microphone.GetPosition(dispositivo) > 0)
        {
            estado = EstadoMicro.Grabando;
            Disponible = true;
            return;
        }

        tiempoArrancando += Time.deltaTime;
        if (tiempoArrancando < segundosMaximosArranque) return;

        // No ha empezado a grabar: se reinicia (pasa a veces en iOS justo tras dar el permiso)
        Microphone.End(dispositivo);
        Arrancar();
    }

    float LeerPico()
    {
        int posicion = Microphone.GetPosition(dispositivo) - muestrasVentana;
        // El clip es circular: si aún no hay 1024 muestras desde el inicio, se leen las del final
        if (posicion < 0) posicion += grabacion.samples;
        if (posicion < 0) return 0f;

        grabacion.GetData(ventana, posicion);
        return Mathf.Max(ventana.Max(), -ventana.Min());
    }

    bool Simulando()
    {
        bool teclado = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
        bool mando = Gamepad.current != null && Gamepad.current.buttonSouth.isPressed;
        return teclado || mando;
    }

    void OnApplicationPause(bool pausa)
    {
        // Al volver de segundo plano iOS puede cortar la grabación: se vuelve a arrancar
        if (pausa || estado == EstadoMicro.SinPermiso || estado == EstadoMicro.SinDispositivo) return;
        Microphone.End(dispositivo);
        Arrancar();
    }

    void OnDestroy()
    {
        if (!string.IsNullOrEmpty(dispositivo)) Microphone.End(dispositivo);
    }
}
