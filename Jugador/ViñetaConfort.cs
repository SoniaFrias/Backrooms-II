using UnityEngine;

/// <summary>
/// Reduce el mareo: mientras el jugador se desplaza, cierra una viñeta oscura en la
/// periferia (tunneling) y la abre suavemente al pararse. 
/// La velocidad se calcula a partir de lo que se ha movido el jugador en el plano desde el frame anterior.
/// </summary>
public class VinetaConfort : MonoBehaviour
{
    public Transform jugador;
    public Renderer esfera;
    [Range(0f, 1f)] public float intensidadMaxima = 0.9f;
    public float velocidadCierre = 4f;

    private Vector3 posicionAnterior;
    private float intensidad;

    void Start()
    {
        posicionAnterior = jugador.position;
        esfera.enabled = false;
    }

    void LateUpdate()
    {
        if (Time.deltaTime <= 0f) return;

        Vector3 desplazamiento = Vector3.ProjectOnPlane(jugador.position - posicionAnterior, Vector3.up);
        posicionAnterior = jugador.position;

        float rapidez = desplazamiento.magnitude / Time.deltaTime;
        float objetivo = rapidez > 0.2f && rapidez < 20f ? intensidadMaxima : 0f;
        intensidad = Mathf.MoveTowards(intensidad, objetivo, velocidadCierre * Time.deltaTime);

        esfera.enabled = intensidad > 0.001f;
        if (esfera.enabled) esfera.material.SetFloat("_Intensidad", intensidad);
    }
}
