using UnityEngine;

/// <summary>
/// Altavoz de la prueba de sonido (nivel 2). Se enciende si, mientras lo miras,
/// el micrófono detecta voz por encima del umbral durante un tiempo seguido.
/// La retícula no lo activa por sí sola: el tiempo de mirada es muy alto y es el
/// propio altavoz el que decide cuándo se ha superado la prueba.
/// </summary>
public class Altavoz : ObjetoMirable
{
    [Tooltip("Voz por encima del ruido de fondo (SensorMicrofono.NivelVoz, 0-1)")]
    public float umbral = 0.3f;
    public float segundosNecesarios = 0.6f;
    public Light luz;
    public Renderer cono;
    public Color colorEncendido = new Color(0.2f, 1f, 0.4f);

    private static bool avisoMostrado;

    // El proyecto tiene desactivada la recarga de dominio al entrar en Play:
    // los campos estáticos se reinician a mano.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { avisoMostrado = false; }
    private float acumulado;
    private bool encendido;

    public override bool PuedeMirarse => !encendido && EnMisionDe(nivel);

    protected override void Awake()
    {
        base.Awake();
        tiempoMirada = 9999f;
        if (luz != null) luz.enabled = false;
    }

    protected override void Update()
    {
        base.Update();
        if (!mirandome || encendido || SensorMicrofono.Instancia == null) return;

        float nivelVoz = SensorMicrofono.Instancia.NivelVoz;
        acumulado = nivelVoz > umbral ? acumulado + Time.deltaTime : Mathf.Max(0f, acumulado - Time.deltaTime);
        // El altavoz vibra más cuanto más fuerte hablas
        transform.localScale = escalaOriginal * (1f + nivelVoz * 0.15f);

        if (acumulado >= segundosNecesarios) Encender();
    }

    public override void AlEntrarMirada()
    {
        base.AlEntrarMirada();
        if (avisoMostrado) return;
        avisoMostrado = true;
        EventosJuego.LanzarDialogo("¡Probando, probando! (habla o grita al micrófono; Espacio o botón A si no tienes)");
    }

    void Encender()
    {
        encendido = true;
        AlSalirMirada();
        if (luz != null) luz.enabled = true;
        if (cono != null) cono.material.color = colorEncendido;
        EventosJuego.LanzarSonido(TipoSonido.Altavoz);
        EventosJuego.LanzarObjetoConseguido(nivel);
    }

    public override void AlCompletarMirada() { }
}
