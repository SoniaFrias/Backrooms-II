using UnityEngine;

public class BalanceoProcedural : MonoBehaviour
{
    public Transform modelo;
    public float velocidadBalanceo = 9f;
    public float alturaSalto = 0.08f;
    public float inclinacionFrontal = 8f;
    public float inclinacionLateral = 5f;

    private Vector3 posInicial;
    private Quaternion rotInicial;

    void Awake()
    {
        if (modelo != null)
        {
            posInicial = modelo.localPosition;
            rotInicial = modelo.localRotation;
        }
    }

    void Update()
    {
        if (modelo == null) return;

        float onda = Mathf.Sin(Time.time * velocidadBalanceo);

        modelo.localPosition = posInicial + Vector3.up * Mathf.Abs(onda) * alturaSalto;
        modelo.localRotation = rotInicial * Quaternion.Euler(inclinacionFrontal, 0f, onda * inclinacionLateral);
    }
}