using TMPro;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Kanye West, el perseguidor final. Está oculto hasta que empieza la persecución;
/// entonces aparece detrás del jugador (sobre la NavMesh) y lo persigue con un
/// NavMeshAgent por el laberinto. Si lo alcanza lanza OnAtrapado; si el jugador
/// llega a la zona segura reconoce la derrota y desaparece encogiéndose.
/// Cuando está cerca hace vibrar el móvil como aviso háptico.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class KanyePerseguidor : MonoBehaviour
{
    public enum EstadoKanye { Oculto, Gritando, Persiguiendo, Esperando, Derrotado }

    public Transform modelo;
    public TextMeshPro bocadillo;
    public Transform puntoAparicionRespaldo;
    public float distanciaAparicion = 11f;
    public float distanciaCaptura = 1.3f;
    public float tiempoGrito = 2.5f;
    public float tiempoEsperaTrasCaptura = 3f;
    public float distanciaVibracion = 6f;

    [TextArea] public string[] frasesPersecucion =
    {
        "¡VUELVE AL CONCIERTO!",
        "¡NADIE SE SUBE A MI ESCENARIO!",
        "¡SOY UN GENIO Y TE VOY A PILLAR!",
        "¡NO PUEDES ESCONDERTE EN LOS BACKROOMS!"
    };
    public string fraseAparicion = "¡¡TÚ!! ¡TE ENCONTRÉ, ZORRO!";
    public string fraseVictoria = "Has vencido, zorro... esta vez.";

    public EstadoKanye Estado { get; private set; } = EstadoKanye.Oculto;

    private NavMeshAgent agente;
    private Transform jugador;
    private Vector3 puntoAparicion;
    private float temporizador;
    private float proximoRecalculo;
    private float proximaFrase;
    private float proximaVibracion;
    private int indiceFrase;
    private Vector3 escalaInicial;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        escalaInicial = transform.localScale;
    }

    void OnEnable()
    {
        EventosJuego.OnPersecucion += Aparecer;
        EventosJuego.OnAtrapado += AlAtrapar;
        EventosJuego.OnVictoria += AlPerder;
    }

    void OnDisable()
    {
        EventosJuego.OnPersecucion -= Aparecer;
        EventosJuego.OnAtrapado -= AlAtrapar;
        EventosJuego.OnVictoria -= AlPerder;
    }

    void Start()
    {
        jugador = GameManager.Instancia.jugador.transform;
        MostrarModelo(false);
        agente.enabled = false;
    }

    void Aparecer()
    {
        Camera cam = Camera.main;
        Vector3 atras = Vector3.ProjectOnPlane(-cam.transform.forward, Vector3.up).normalized;
        Vector3 candidato = jugador.position + atras * distanciaAparicion;

        puntoAparicion = NavMesh.SamplePosition(candidato, out NavMeshHit hit, 6f, NavMesh.AllAreas)
            ? hit.position : puntoAparicionRespaldo.position;

        transform.position = puntoAparicion;
        MostrarModelo(true);
        agente.enabled = true;
        agente.Warp(puntoAparicion);
        Decir(fraseAparicion);
        CambiarEstado(EstadoKanye.Gritando, tiempoGrito);
    }

    void Update()
    {
        if (Estado == EstadoKanye.Oculto) return;

        MirarAlJugador();
        Balancear();

        temporizador -= Time.deltaTime;

        if (Estado == EstadoKanye.Gritando || Estado == EstadoKanye.Esperando)
        {
            if (temporizador <= 0f) CambiarEstado(EstadoKanye.Persiguiendo, 0f);
            return;
        }

        if (Estado == EstadoKanye.Derrotado)
        {
            if (temporizador > 2f) return;
            transform.localScale = escalaInicial * Mathf.Max(0f, temporizador / 2f);
            if (temporizador <= 0f) gameObject.SetActive(false);
            return;
        }

        Perseguir();
    }

    void Perseguir()
    {
        if (Time.time >= proximoRecalculo)
        {
            proximoRecalculo = Time.time + 0.2f;
            agente.SetDestination(jugador.position);
        }

        if (Time.time >= proximaFrase)
        {
            proximaFrase = Time.time + 4f;
            Decir(frasesPersecucion[indiceFrase]);
            indiceFrase = (indiceFrase + 1) % frasesPersecucion.Length;
        }

        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia < distanciaVibracion && Time.time >= proximaVibracion)
        {
            proximaVibracion = Time.time + 1f;
            Vibrar();
        }

        if (distancia < distanciaCaptura) EventosJuego.LanzarAtrapado();
    }

    void AlAtrapar()
    {
        agente.Warp(puntoAparicion);
        Decir("¡TE PILLÉ! Otra vez...");
        CambiarEstado(EstadoKanye.Esperando, tiempoEsperaTrasCaptura);
    }

    void AlPerder()
    {
        agente.isStopped = true;
        Decir(fraseVictoria);
        EventosJuego.LanzarDialogo("Kanye: \"" + fraseVictoria + "\"");
        CambiarEstado(EstadoKanye.Derrotado, 5f);
    }

    void CambiarEstado(EstadoKanye nuevo, float duracion)
    {
        Estado = nuevo;
        temporizador = duracion;
        if (agente.enabled) agente.isStopped = nuevo != EstadoKanye.Persiguiendo;
    }

    void MirarAlJugador()
    {
        Vector3 hacia = Vector3.ProjectOnPlane(jugador.position - transform.position, Vector3.up);
        if (hacia.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hacia), 6f * Time.deltaTime);
    }

    void Balancear()
    {
        // Kanye no tiene animaciones: un balanceo procedural le da vida al correr
        if (modelo == null) return;
        float ritmo = agente.enabled ? agente.velocity.magnitude : 0f;
        modelo.localPosition = Vector3.up * Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.08f * Mathf.Min(1f, ritmo);
        modelo.localRotation = Quaternion.Euler(8f * Mathf.Min(1f, ritmo), 0f, Mathf.Sin(Time.time * 9f) * 5f * Mathf.Min(1f, ritmo));
    }

    void Decir(string frase)
    {
        if (bocadillo != null) bocadillo.text = frase;
    }

    void MostrarModelo(bool visible)
    {
        if (modelo != null) modelo.gameObject.SetActive(visible);
        if (bocadillo != null) bocadillo.gameObject.SetActive(visible);
    }

    void Vibrar()
    {
    #if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
    #endif
    }
}
