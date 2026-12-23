using UnityEngine;

/// <summary>
/// Pared que separa dos zonas. Cuando se completa el nivel indicado se hunde en el
/// suelo con Transform.Translate escalado por Time.deltaTime. Si tiene un candado
/// con Rigidbody cinemático, al abrirse lo suelta para que caiga por la gravedad.
/// </summary>
public class Puerta : MonoBehaviour
{
    [Tooltip("Se abre al completar este nivel (0 = primero)")]
    public int nivel;
    public float velocidad = 1.2f;
    public float profundidad = 3.2f;
    public Rigidbody candado;

    private bool abriendo;
    private float recorrido;

    void OnEnable() { EventosJuego.OnNivelCompletado += AlCompletarNivel; }
    void OnDisable() { EventosJuego.OnNivelCompletado -= AlCompletarNivel; }

    void AlCompletarNivel(int completado)
    {
        if (completado != nivel) return;
        abriendo = true;

        if (candado == null) return;
        candado.transform.SetParent(null);
        candado.isKinematic = false;
        candado.AddForce(transform.forward * 2f, ForceMode.Impulse);
    }

    void Update()
    {
        if (!abriendo) return;

        float paso = velocidad * Time.deltaTime;
        transform.Translate(Vector3.down * paso, Space.World);
        recorrido += paso;
        if (recorrido >= profundidad) gameObject.SetActive(false);
    }
}
