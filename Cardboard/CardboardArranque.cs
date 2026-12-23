using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Management;

/// <summary>
/// Arranque de Google Cardboard: pide escanear el QR del visor la primera vez,
/// mantiene la pantalla encendida, recarga los parámetros del visor y gestiona los
/// botones de ajustes y cerrar. 
/// En el editor, sin visor, desactiva el TrackedPoseDriver para poder mirar con el ratón.
/// </summary>
public class CardboardArranque : MonoBehaviour
{
    public TrackedPoseDriver seguimientoCabeza;

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.brightness = 1f;
        // Limita a 60 FPS para evitar cinetosis en móvil
        Application.targetFrameRate = 60;
        
        // Comprueba si se está ejecutando en unity o apk
        bool hayXR = XRGeneralSettings.Instance != null
                    && XRGeneralSettings.Instance.Manager != null
                    && XRGeneralSettings.Instance.Manager.activeLoader != null;

        if (!hayXR || Application.isEditor)
        {
            if (seguimientoCabeza != null) seguimientoCabeza.enabled = false;
            enabled = false;
            return;
        }
        
        if (!Api.HasDeviceParams()) Api.ScanDeviceParams();
    }

    void Update()
    {
        if (Api.IsGearButtonPressed) Api.ScanDeviceParams();
        if (Api.IsCloseButtonPressed) Application.Quit();
        if (Api.IsTriggerHeldPressed) Api.Recenter();
        if (Api.HasNewDeviceParams()) Api.ReloadDeviceParams();
        Api.UpdateScreenParams();
    }
}
