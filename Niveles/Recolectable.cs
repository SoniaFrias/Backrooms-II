using UnityEngine;

/// <summary>
/// Objeto de una misión que se consigue mirándolo.
/// Dos modos:
///  - gira sobre sí mismo (Transform.Rotate escalado con Time.deltaTime),
///  - "saltarín": tiene Rigidbody y, mientras su misión está activa, da saltos con
///    AddForce en direcciones aleatorias para huir del jugador.
/// Al conseguirlo se oculta.
/// </summary>
public class Recolectable : ObjetoMirable
{
    public bool saltarin;
    public float fuerzaSalto = 4f;
    public float intervaloSalto = 2.5f;
    public float velocidadGiro = 60f;

    private Rigidbody cuerpo;
    private float proximoSalto;
    private bool conseguido;

    public override bool PuedeMirarse => !conseguido && EnMisionDe(nivel);

    protected override void Awake()
    {
        base.Awake();
        cuerpo = GetComponent<Rigidbody>();
        // Inicio del temporizador
        proximoSalto = Random.Range(1f, intervaloSalto); // para que no salten a la vez
    }

    // Si el objeto no es saltarín gira
    protected override void Update()
    {
        if (!saltarin)
        {
            transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
            base.Update();
        }
    }

    // Gestiona el salto para los objetos saltarines 
    void FixedUpdate()
    {
        if (!saltarin || cuerpo == null || conseguido || !EnMisionDe(nivel) || mirandome) return;

        proximoSalto -= Time.fixedDeltaTime;
        if (proximoSalto > 0f) return;

        proximoSalto = intervaloSalto + Random.Range(-0.5f, 0.5f);
        Vector2 dir = Random.insideUnitCircle.normalized; // dirección aleatoria
        Vector3 impulso = new Vector3(dir.x, 1.2f, dir.y) * fuerzaSalto;
        cuerpo.AddForce(impulso, ForceMode.Impulse);
        cuerpo.AddTorque(Random.insideUnitSphere * fuerzaSalto * 0.3f, ForceMode.Impulse);
    }

    // Al mirar el objeto deja de moverse
    public override void AlEntrarMirada()
    {
        base.AlEntrarMirada();
        if (cuerpo != null) cuerpo.linearVelocity *= 0.2f;
    }

    // El objeto se oculta y se lanzan los eventos
    public override void AlCompletarMirada()
    {
        conseguido = true;
        AlSalirMirada();
        EventosJuego.LanzarSonido(TipoSonido.Recoger);
        EventosJuego.LanzarObjetoConseguido(nivel);
        GameManager gm = GameManager.Instancia;
        if (gm != null && gm.jugador != null) gm.jugador.AnimarRecoger();
        gameObject.SetActive(false);
    }
}
