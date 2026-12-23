using UnityEngine;

/// <summary>
/// Hereda de ObjetoMirable
/// Objeto que despierta un recuerdo.
/// Solo responde cuando es la pista del nivel que toca. 
/// Mientras espera ser descubierta flota y gira despacio con brillo.
/// </summary>
public class Pista : ObjetoMirable
{
    public Light brillo;
    public float velocidadGiro = 30f;
    public float alturaFlotacion = 0.1f;

    private Vector3 posicionInicial;
    private bool descubierta;

    public override bool PuedeMirarse => !descubierta;

    protected override void Awake()
    {
        base.Awake();
        posicionInicial = transform.position;
        tiempoMirada = 1.5f;
        if (brillo != null) brillo.enabled = true;
    }

    // Gira mientras no se ha encontrado 
    protected override void Update()
    {
        base.Update();
        if (descubierta) return;

        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
        transform.position = posicionInicial + Vector3.up * Mathf.Sin(Time.time * 2f) * alturaFlotacion;
    }

    public override void AlCompletarMirada()
    {
        descubierta = true;
        AlSalirMirada();
        if (brillo != null) brillo.enabled = false; // desactiva el brillo
        EventosJuego.LanzarPistaEncontrada(nivel);
    }
}
