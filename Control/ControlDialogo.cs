using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Muestra los pensamientos del zorro y el objetivo actual con TextMeshPro 3D colgado
/// de la cámara. Las líneas se guardan por bloques en una cola:
/// Update avanza una línea cada vez y la escribe letra a letra.
/// </summary>
public class ControlDialogo : MonoBehaviour
{
    public TextMeshPro textoDialogo;
    public TextMeshPro textoObjetivo;
    public float letrasPorSegundo = 35f;
    public float segundosMinimos = 2.2f;
    public float segundosPorLetra = 0.045f;

    private readonly Queue<string[]> bloques = new Queue<string[]>();
    private string[] bloqueActual;
    private int indiceLinea;
    private float letrasVisibles;
    private float tiempoRestante;
    private bool mostrando;

    void OnEnable()
    {
        EventosJuego.OnDialogo += Encolar;
        EventosJuego.OnObjetivo += CambiarObjetivo;
    }

    void OnDisable()
    {
        EventosJuego.OnDialogo -= Encolar;
        EventosJuego.OnObjetivo -= CambiarObjetivo;
    }

    void Start()
    {
        textoDialogo.text = "";
    }

    void Encolar(string[] lineas)
    {
        if (lineas == null || lineas.Length == 0) return;
        bloques.Enqueue(lineas);
    }

    void CambiarObjetivo(string texto)
    {
        textoObjetivo.text = texto;
    }

    void Update()
    {
        if (!mostrando)
        {
            if (bloqueActual == null || indiceLinea >= bloqueActual.Length)
            {
                if (bloques.Count == 0) return;
                bloqueActual = bloques.Dequeue();
                indiceLinea = 0;
            }
            MostrarSiguiente(bloqueActual[indiceLinea]);
            indiceLinea++;
        }

        letrasVisibles += letrasPorSegundo * Time.deltaTime;
        textoDialogo.maxVisibleCharacters = (int)letrasVisibles;

        if (letrasVisibles < textoDialogo.text.Length) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante > 0f) return;

        mostrando = false;
        if (bloques.Count == 0 && indiceLinea >= bloqueActual.Length)
        {
            textoDialogo.text = "";
            EventosJuego.LanzarDialogoTerminado();
        }
    }

    void MostrarSiguiente(string linea)
    {
        textoDialogo.text = linea;
        textoDialogo.maxVisibleCharacters = 0;
        letrasVisibles = 0f;
        tiempoRestante = Mathf.Max(segundosMinimos, linea.Length * segundosPorLetra);
        mostrando = true;
    }
}
