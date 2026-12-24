using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class DatosNivelJSON
{
    public string nombre;
    public string[] recuerdo;
    public string mision;
    public int objetivos;
    public string[] alCompletar;
}

[System.Serializable]
public class HistoriaJSON
{
    public string[] intro;
    public string[] epifania;
    public string[] atrapado;
    public string[] victoria;
    public DatosNivelJSON[] niveles;
}

[System.Serializable]
public class DatosNivel
{
    public string nombre;
    [TextArea] public string[] recuerdo;
    [Tooltip("Texto de la misión. {0} = conseguidos, {1} = total")]
    public string mision;
    public int objetivos = 3;
    [TextArea] public string[] alCompletar;
    public AudioClip musica;
}

public enum EstadoJuego
{
    Intro,
    Explorando,
    EnMision,
    Epifania,
    Persecucion,
    Victoria
}

/// <summary>
/// Controlador del juego (patrón Singleton). Lleva la máquina de estados, el nivel
/// actual y el recuento de la misión. No consulta a nadie en cada frame: reacciona a
/// los eventos que lanzan las pistas, los recolectables, Kanye y la zona segura.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Niveles (recuerdos)")]
    public DatosNivel[] niveles;

    [Header("Textos")]
    [TextArea] public string[] intro;
    [TextArea] public string[] epifania;
    [TextArea] public string[] victoria;
    [TextArea] public string[] atrapado;

    public string escenaVictoria = "Menu";   
    public float esperaAntesDeSalir = 5f;

    [Header("Música")]
    public AudioClip musicaIntro;
    public AudioClip musicaEpifania;
    public AudioClip musicaPersecucion;
    public AudioClip musicaVictoria;

    [Header("Referencias")]
    public AvatarMovimiento jugador;
    public float duracionEpifania = 16f;

    public EstadoJuego Estado { get; private set; }
    public int NivelActual { get; private set; }

    private int conseguidos;
    private float temporizador;
    private Vector3 puntoReaparicion;

    // Singleton: controla que solo existe un GameManager
    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        CargarHistoriaDesdeJSON();
    }

    // Carga los dialogos desde un json
    void CargarHistoriaDesdeJSON()
    {
        TextAsset archivo = Resources.Load<TextAsset>("historia");
        if (archivo == null)
        {
            Debug.LogError("No se encontró Assets/Recursos/historia.json");
            return;
        }

        HistoriaJSON historia = JsonUtility.FromJson<HistoriaJSON>(archivo.text);

        intro = historia.intro;
        epifania = historia.epifania;
        atrapado = historia.atrapado;
        victoria = historia.victoria;

        // Actualiza los textos de cada nivel sin borrar los AudioClip de música
        for (int i = 0; i < historia.niveles.Length && i < niveles.Length; i++)
        {
            niveles[i].nombre = historia.niveles[i].nombre;
            niveles[i].recuerdo = historia.niveles[i].recuerdo;
            niveles[i].mision = historia.niveles[i].mision;
            niveles[i].objetivos = historia.niveles[i].objetivos;
            niveles[i].alCompletar = historia.niveles[i].alCompletar;
        }
    }

    void OnEnable()
    {
        EventosJuego.OnPistaEncontrada += AlEncontrarPista;
        EventosJuego.OnObjetoConseguido += AlConseguirObjeto;
        EventosJuego.OnAtrapado += AlSerAtrapado;
        EventosJuego.OnVictoria += AlVencer;
        EventosJuego.OnDialogoTerminado += AlTerminarDialogo;
    }

    void OnDisable()
    {
        EventosJuego.OnPistaEncontrada -= AlEncontrarPista;
        EventosJuego.OnObjetoConseguido -= AlConseguirObjeto;
        EventosJuego.OnAtrapado -= AlSerAtrapado;
        EventosJuego.OnVictoria -= AlVencer;
        EventosJuego.OnDialogoTerminado -= AlTerminarDialogo;
    }

    // Inicio del juego en el estado de introducción
    void Start()
    {
        Estado = EstadoJuego.Intro;
        NivelActual = 0;
        ControlMusica.Cambiar(musicaIntro);
        EventosJuego.LanzarDialogo(intro);
        EventosJuego.LanzarObjetivo("Explora los pasillos y mira los objetos que brillan");
        Estado = EstadoJuego.Explorando;
    }
    
    // Gestiona la persecución 
    void Update()
    {
        if (Estado != EstadoJuego.Epifania) return;

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f) IniciarPersecucion();
    }

    // ---------- Respuestas a eventos ----------

    void AlEncontrarPista(int nivel)
    {
        if (Estado != EstadoJuego.Explorando || nivel != NivelActual) return;

        DatosNivel datos = niveles[nivel];
        Estado = EstadoJuego.EnMision;
        conseguidos = 0;
        ControlMusica.Cambiar(datos.musica);
        EventosJuego.LanzarSonido(TipoSonido.Pista);
        EventosJuego.LanzarDialogo(datos.recuerdo);
        ActualizarObjetivo();
    }

    void AlConseguirObjeto(int nivel)
    {
        if (Estado != EstadoJuego.EnMision || nivel != NivelActual) return;

        conseguidos++;
        ActualizarObjetivo();
        if (conseguidos >= niveles[nivel].objetivos) CompletarNivel();
    }

    void AlSerAtrapado()
    {
        if (Estado != EstadoJuego.Persecucion) return;

        EventosJuego.LanzarDialogo(atrapado);
        EventosJuego.LanzarSonido(TipoSonido.Atrapado);
        jugador.Teletransportar(puntoReaparicion);
    }

    void AlVencer()
    {
        if (Estado != EstadoJuego.Persecucion) return;

        Estado = EstadoJuego.Victoria;
        ControlMusica.Cambiar(musicaVictoria);
        EventosJuego.LanzarDialogo(victoria);
        EventosJuego.LanzarObjetivo("¡Has escapado de los Backrooms! Gracias por jugar");
    }
    
    void AlTerminarDialogo()
    {
        if (Estado != EstadoJuego.Victoria) return;
        if (!string.IsNullOrEmpty(escenaVictoria))
            SceneManager.LoadScene(escenaVictoria);
    }
    // ---------- Flujo del juego ----------

    void ActualizarObjetivo()
    {
        DatosNivel datos = niveles[NivelActual];
        string texto = string.Format(datos.mision, conseguidos, datos.objetivos);
        EventosJuego.LanzarObjetivo("Nivel " + (NivelActual + 1) + " - " + datos.nombre + "\n" + texto);
    }

    void CompletarNivel()
    {
        EventosJuego.LanzarDialogo(niveles[NivelActual].alCompletar);
        EventosJuego.LanzarNivelCompletado(NivelActual);
        EventosJuego.LanzarSonido(TipoSonido.Puerta);
        NivelActual++;

        if (NivelActual >= niveles.Length)
        {
            IniciarEpifania();
            return;
        }

        Estado = EstadoJuego.Explorando;
        ControlMusica.Cambiar(musicaIntro);
        EventosJuego.LanzarObjetivo("Has recordado algo. Una puerta se ha abierto: sigue explorando");
    }

    void IniciarEpifania()
    {
        Estado = EstadoJuego.Epifania;
        temporizador = duracionEpifania;
        ControlMusica.Cambiar(musicaEpifania);
        EventosJuego.LanzarDialogo(epifania);
        EventosJuego.LanzarObjetivo("...");
        EventosJuego.LanzarEpifania();
    }

    void IniciarPersecucion()
    {
        Estado = EstadoJuego.Persecucion;
        puntoReaparicion = jugador.transform.position;
        ControlMusica.Cambiar(musicaPersecucion);
        EventosJuego.LanzarObjetivo("¡HUYE DE KANYE!\nBusca la salida de luz verde");
        EventosJuego.LanzarPersecucion();
    }
}
