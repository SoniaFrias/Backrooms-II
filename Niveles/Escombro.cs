using UnityEngine;

/// <summary>
/// Escombro con Rigidbody que bloquea un pasillo. Escucha el evento de
/// sacudida del acelerómetro: si el jugador está cerca, recibe un impulso con
/// AddForce que lo aparta del jugador y hacia arriba. 
/// Después se encoge en Update hasta desaparecer, para que el pasillo quede libre seguro.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Escombro : MonoBehaviour
{
    public float radioEfecto = 9f;
    public float fuerza = 9f;

    public float tiempoDesaparicion = 2.5f;

    private Rigidbody cuerpo;
    private bool empujado;
    private float tiempo;
    private Vector3 escalaInicial;

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody>();
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        if (!empujado) return;

        tiempo += Time.deltaTime;
        float t = Mathf.Clamp01(tiempo / tiempoDesaparicion);
        transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, t * t);
        if (t >= 1f) gameObject.SetActive(false);
    }
    void OnEnable() { EventosJuego.OnAgitar += Empujar; }
    void OnDisable() { EventosJuego.OnAgitar -= Empujar; }

    void Empujar()
    {
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.jugador == null) return;

        Vector3 desdeJugador = transform.position - gm.jugador.transform.position;
        if (empujado || desdeJugador.magnitude > radioEfecto) return;

        empujado = true;
        cuerpo.isKinematic = false;

        Vector3 direccion = Vector3.ProjectOnPlane(desdeJugador, Vector3.up).normalized + Vector3.up * 0.6f;
        cuerpo.AddForce(direccion * fuerza, ForceMode.Impulse);
        cuerpo.AddTorque(Random.insideUnitSphere * fuerza, ForceMode.Impulse);
        EventosJuego.LanzarSonido(TipoSonido.Golpe);
    }
}
