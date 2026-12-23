using UnityEngine;

/// <summary>
/// Fluorescente de los Backrooms
/// Parpadea de vez en cuando con Perlin noise y cuando empieza la persecución, se vuelve rojo.
/// </summary>
[RequireComponent(typeof(Light))]
public class LucesParpadeo : MonoBehaviour
{
    public float probabilidadParpadeo = 0.15f;
    public Color colorPersecucion = new Color(1f, 0.15f, 0.1f);

    private Light luz;
    private float intensidadBase;
    private float semilla;

    void Awake()
    {
        luz = GetComponent<Light>();
        intensidadBase = luz.intensity;
        semilla = Random.value * 100f; // Cada luz tiene su semilla
    }

    void OnEnable() { EventosJuego.OnPersecucion += Alarma; }
    void OnDisable() { EventosJuego.OnPersecucion -= Alarma; }

    void Alarma()
    {
        luz.color = colorPersecucion;
        probabilidadParpadeo = 0.5f;
    }

    void Update()
    {
        float ruido = Mathf.PerlinNoise(semilla, Time.time * 3f);
        bool apagada = ruido < probabilidadParpadeo;
        luz.intensity = apagada ? intensidadBase * 0.1f : intensidadBase;
    }
}
