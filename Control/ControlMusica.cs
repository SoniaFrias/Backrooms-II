using UnityEngine;

[System.Serializable]
public class EfectoSonido
{
    public TipoSonido tipo;
    public AudioClip clip;
    [Tooltip("Segundo del clip desde el que se reproduce el fragmento")]
    public float inicio;
    public float duracion = 0.6f;
    public float tono = 1f;
}

/// <summary>
/// Música de fondo con fundido cruzado entre dos AudioSource y efectos de sonido.
/// Los efectos son WAV cortos sintetizados para el proyecto (Assets/Juego/Audio); cada
/// efecto admite reproducir solo un fragmento (inicio/duración) y cambiar el tono.
/// Todo el fundido se hace en Update.
/// </summary>
public class ControlMusica : MonoBehaviour
{
    private static ControlMusica instancia;

    public AudioSource fuenteA;
    public AudioSource fuenteB;
    public AudioSource fuenteEfectos;
    public float volumenMusica = 0.6f;
    public float duracionFundido = 2f;
    public EfectoSonido[] efectos;

    private AudioSource activa;
    private AudioSource saliente;
    private float progresoFundido = 1f;
    private float finEfecto;

    void Awake()
    {
        instancia = this;
        activa = fuenteA;
        saliente = fuenteB;
    }

    void OnEnable() { EventosJuego.OnSonido += ReproducirEfecto; }
    void OnDisable() { EventosJuego.OnSonido -= ReproducirEfecto; }

    public static void Cambiar(AudioClip clip)
    {
        if (instancia == null || clip == null || instancia.activa.clip == clip) return;
        instancia.EmpezarFundido(clip);
    }

    void EmpezarFundido(AudioClip clip)
    {
        AudioSource libre = saliente;
        saliente = activa;
        activa = libre;
        activa.clip = clip;
        activa.loop = true;
        activa.volume = 0f;
        activa.Play();
        progresoFundido = 0f;
    }

    void Update()
    {
        if (progresoFundido < 1f)
        {
            progresoFundido = Mathf.Min(1f, progresoFundido + Time.deltaTime / duracionFundido);
            activa.volume = volumenMusica * progresoFundido;
            saliente.volume = volumenMusica * (1f - progresoFundido);
            if (progresoFundido >= 1f) saliente.Stop();
        }

        if (fuenteEfectos.isPlaying && Time.time >= finEfecto) fuenteEfectos.Stop();
    }

    void ReproducirEfecto(TipoSonido tipo)
    {
        // El array está ordenado como el enum TipoSonido (acceso directo)
        int indice = (int)tipo;
        if (efectos == null || indice >= efectos.Length) return;
        EfectoSonido efecto = efectos[indice];
        if (efecto == null || efecto.clip == null) return;

        fuenteEfectos.clip = efecto.clip;
        fuenteEfectos.pitch = efecto.tono;
        fuenteEfectos.time = Mathf.Min(efecto.inicio, efecto.clip.length - 0.1f);
        fuenteEfectos.Play();
        finEfecto = Time.time + efecto.duracion;
    }
}
