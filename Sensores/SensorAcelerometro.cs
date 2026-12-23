using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Detecta cuándo se agita el móvil con el acelerómetro del Input System
/// El sensor está deshabilitado por defecto, así que se habilita con InputSystem.EnableDevice. 
/// Se compara la aceleración de cada frame con una media suavizada: un cambio brusco por encima del umbral es una sacudida.
/// </summary>
public class SensorAcelerometro : MonoBehaviour
{
    public float umbralSacudida = 1.6f;
    public float tiempoEntreSacudidas = 0.8f;

    private Vector3 mediaAceleracion;
    private float espera;

    void Start()
    {
        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
            mediaAceleracion = Accelerometer.current.acceleration.ReadValue();
        }
    }

    void Update()
    {
        espera -= Time.deltaTime;
        if (espera > 0f) return;

        if (HaySacudida())
        {
            espera = tiempoEntreSacudidas;
            EventosJuego.LanzarAgitar();
        }
    }

    bool HaySacudida()
    {
        if (Accelerometer.current == null || !Accelerometer.current.enabled) return false;

        Vector3 aceleracion = Accelerometer.current.acceleration.ReadValue();
        float cambio = (aceleracion - mediaAceleracion).magnitude;
        mediaAceleracion = Vector3.Lerp(mediaAceleracion, aceleracion, 5f * Time.deltaTime);
        return cambio > umbralSacudida;
    }

    void OnDisable()
    {
        if (Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
    }
}
