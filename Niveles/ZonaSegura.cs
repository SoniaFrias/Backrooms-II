using UnityEngine;

/// <summary>
/// Salida de los Backrooms. Es un collider con isTrigger: cuando el jugador entra
/// durante la persecución se lanza la victoria.
/// </summary>
public class ZonaSegura : MonoBehaviour
{
    public Light luz;

    void OnEnable() { EventosJuego.OnPersecucion += Iluminar; }
    void OnDisable() { EventosJuego.OnPersecucion -= Iluminar; }

    void Start()
    {
        if (luz != null) luz.enabled = false;
    }

    void Iluminar()
    {
        if (luz != null) luz.enabled = true;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        GameManager gm = GameManager.Instancia;
        if (gm != null && gm.Estado == EstadoJuego.Persecucion) EventosJuego.LanzarVictoria();
    }
}
