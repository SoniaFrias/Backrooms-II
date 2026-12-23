using UnityEngine;

/// <summary>
/// Clase base abstracta para los objetos interactuables con la mirada. 
/// Un objeto pertenece a un nivel y mientras se está mirando "late" para 
/// indicar que la interacción está en marcha.
/// Implementa la interfaz IMirable
/// </summary>
public abstract class ObjetoMirable : MonoBehaviour
{
    [Tooltip("Índice del nivel (0 = primero) al que pertenece el objeto")]
    public int nivel;
    public float tiempoMirada = 1f;
    public float amplitudLatido = 0.08f;

    protected bool mirandome;
    protected Vector3 escalaOriginal;

    public abstract bool PuedeMirarse { get; }
    public float TiempoMirada => tiempoMirada;

    protected virtual void Awake()
    {
        escalaOriginal = transform.localScale;
    }

    public virtual void AlEntrarMirada() { mirandome = true; }

    public virtual void AlSalirMirada()
    {
        mirandome = false;
        transform.localScale = escalaOriginal;
    }

    public abstract void AlCompletarMirada();

    // Si se está mirando el objeto se escala para simular un latido
    protected virtual void Update()
    {
        if (!mirandome) return;
        float latido = 1f + Mathf.Sin(Time.time * 12f) * amplitudLatido;
        transform.localScale = escalaOriginal * latido;
    }

    // -------------Utilizado en las clases hijas------------
    // True si está en la misión del nivel indicado
    protected static bool EnMisionDe(int nivel)
    {
        GameManager gm = GameManager.Instancia;
        return gm != null && gm.Estado == EstadoJuego.EnMision && gm.NivelActual == nivel;
    }

}
