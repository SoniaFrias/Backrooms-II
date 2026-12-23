using UnityEngine;

/// <summary>
/// Esfera invertida alrededor de la cámara que se funde suavemente a un color.
/// Se usa en la epifanía y cuando Kanye te persigue/atrapa (rojo).
/// </summary>
public class EfectoFundido : MonoBehaviour
{
    public Renderer esfera;
    public Color colorEpifania = new Color(1f, 0.96f, 0.85f); // Blanco cálido
    public Color colorAtrapado = new Color(0.75f, 0.05f, 0.05f); // Rojo más oscuro

    [Header("Suavidad")]
    [Range(0f, 1f)] public float alfaMaxEpifania = 0.35f;
    [Range(0f, 1f)] public float alfaMaxAtrapado = 0.45f;
    [Range(0f, 1f)] public float alfaMaxPersecucion = 0.22f;
    public float velocidadEntrada = 1.5f; 
    public float velocidadSalida = 0.6f;  

    private Color color;
    private float alfaActual;
    private float alfaObjetivo;

    void OnEnable()
    {
        EventosJuego.OnEpifania += Epifania;
        EventosJuego.OnAtrapado += Atrapado;
        EventosJuego.OnPersecucion += Persecucion;
    }

    void OnDisable()
    {
        EventosJuego.OnEpifania -= Epifania;
        EventosJuego.OnAtrapado -= Atrapado;
        EventosJuego.OnPersecucion -= Persecucion;
    }

    void Start() { Aplicar(); }

    void Epifania() { Destello(colorEpifania, alfaMaxEpifania); }
    void Atrapado() { Destello(colorAtrapado, alfaMaxAtrapado); }
    void Persecucion() { Destello(colorAtrapado, alfaMaxPersecucion); }

    void Destello(Color nuevo, float intensidad)
    {
        color = nuevo;
        alfaObjetivo = intensidad;
    }

    void Update()
    {
        // Si estamos subiendo hacia el objetivo (fade-in)
        if (alfaObjetivo > 0f)
        {
            alfaActual = Mathf.MoveTowards(alfaActual, alfaObjetivo, velocidadEntrada * Time.deltaTime);
            // Cuando llega al máximo, empieza a desvanecerse
            if (Mathf.Approximately(alfaActual, alfaObjetivo))
                alfaObjetivo = 0f;
            Aplicar();
            return;
        }

        // Si estamos bajando hacia 0 (fade-out)
        if (alfaActual > 0f)
        {
            alfaActual = Mathf.MoveTowards(alfaActual, 0f, velocidadSalida * Time.deltaTime);
            Aplicar();
        }
    }

    void Aplicar()
    {
        esfera.enabled = alfaActual > 0.001f;
        esfera.material.color = new Color(color.r, color.g, color.b, alfaActual);
    }
}