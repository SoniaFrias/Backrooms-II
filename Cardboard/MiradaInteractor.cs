using UnityEngine;

/// <summary>
/// Interactuador por mirada.
/// Cada frame lanza un Physics.Raycast desde la cámara. 
/// Si el collider pertenece a un ObjetoMirable, la retícula cambia de color y crece.
/// Al llenarse el tiempo de mirada se llama a AlCompletarMirada.
/// </summary>
public class MiradaInteractor : MonoBehaviour
{
    public float distanciaMaxima = 12f;
    public LayerMask capas = ~0; // Todas las capas

    [Header("Retícula")]
    public Transform reticula;
    public Renderer rendererReticula;
    public float distanciaReticula = 2f;
    public float escalaMinima = 0.03f;
    public float escalaMaxima = 0.08f;
    public Color colorNormal = new Color(1f, 1f, 1f, 0.7f);
    public Color colorInteractuable = new Color(1f, 0.85f, 0.2f, 0.9f);

    private ObjetoMirable mirado; // último objeto mirado
    private float progreso;

    void Update()
    {
        Ray rayo = new Ray(transform.position, transform.forward);
        ObjetoMirable nuevo = null;
        float distancia = distanciaReticula;

        if (Physics.Raycast(rayo, out RaycastHit impacto, distanciaMaxima, capas, QueryTriggerInteraction.Ignore))
        {
            nuevo = impacto.collider.GetComponentInParent<ObjetoMirable>();
            distancia = Mathf.Min(distanciaReticula, impacto.distance - 0.05f);
            if (nuevo != null && !nuevo.PuedeMirarse) nuevo = null;
        }

        CambiarObjetivo(nuevo);
        AvanzarProgreso();
        ColocarReticula(distancia);
    }

    void CambiarObjetivo(ObjetoMirable nuevo)
    {
        if (nuevo == mirado) return;

        if (mirado != null) mirado.AlSalirMirada();
        mirado = nuevo;
        progreso = 0f;
        if (mirado != null) mirado.AlEntrarMirada();
    }

    void AvanzarProgreso()
    {
        if (mirado == null) return;

        progreso += Time.deltaTime / Mathf.Max(0.01f, mirado.TiempoMirada);
        if (progreso < 1f) return;

        ObjetoMirable completado = mirado;
        mirado = null;
        progreso = 0f;
        completado.AlCompletarMirada();
    }

    void ColocarReticula(float distancia)
    {
        if (reticula == null) return;

        distancia = Mathf.Max(0.3f, distancia);
        reticula.localPosition = new Vector3(0f, 0f, distancia);
        float escala = Mathf.Lerp(escalaMinima, escalaMaxima, progreso) * distancia / distanciaReticula;
        reticula.localScale = Vector3.one * escala;
        if (rendererReticula != null)
            rendererReticula.material.color = mirado != null ? colorInteractuable : colorNormal;
    }
}