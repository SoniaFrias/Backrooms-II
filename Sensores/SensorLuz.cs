using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Linterna del zorro controlada por el sensor de luz ambiental del móvil
/// (LightSensor del Input System, solo Android). 
/// Cuanto más oscura esté la habitación real, más fuerte alumbra la linterna en los Backrooms.
/// </summary>
public class SensorLuz : MonoBehaviour
{
    public Light linterna;
    public float intensidadMaxima = 6f;
    public float luxOscuro = 5f;
    public float luxClaro = 120f;
    public float suavizado = 3f;
    private float intensidadObjetivo;

    void Start()
    {
        if (LightSensor.current != null)
        {
            InputSystem.EnableDevice(LightSensor.current);
            Debug.Log("Sensor de luz activado");
        }
        intensidadObjetivo = intensidadMaxima * 0.5f;
    }

    void Update()
    {
        if (LightSensor.current != null && LightSensor.current.enabled)
        {
            float lux = LightSensor.current.lightLevel.ReadValue();
            float oscuridad = 1f - Mathf.InverseLerp(luxOscuro, luxClaro, lux);
            intensidadObjetivo = intensidadMaxima * oscuridad;
        }
        linterna.intensity = Mathf.Lerp(linterna.intensity, intensidadObjetivo, suavizado * Time.deltaTime);
    }

    void OnDisable()
    {
        if (LightSensor.current != null) InputSystem.DisableDevice(LightSensor.current);
    }
}
