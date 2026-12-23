using System.IO;
using UnityEngine;

/// <summary>
/// Espejo de los Backrooms. Muestra lo que capta la cámara
/// frontal del móvil con WebCamTexture asignada a la mainTexture del material,
/// así que el jugador "se ve a sí mismo" cuando el zorro se pregunta quién es.
/// Al mirarlo el tiempo suficiente guarda una foto (Texture2D + EncodeToPNG) en
/// Application.persistentDataPath.
/// La cámara solo se enciende cuando el jugador se acerca.
/// </summary>
public class EspejoCamara : ObjetoMirable
{
    public Renderer pantalla;
    public float distanciaEncendido = 10f;

    private WebCamTexture camara;
    private bool descubierto;
    private int fotos;

    public override bool PuedeMirarse => !descubierto;

    protected override void Awake()
    {
        base.Awake();
        tiempoMirada = 2.5f;
        amplitudLatido = 0.02f;
    }

    void Start()
    {
        WebCamDevice[] dispositivos = WebCamTexture.devices;
        if (dispositivos.Length == 0)
        {
            Debug.LogWarning("No hay cámara: el espejo quedará oscuro.");
            return;
        }

        // Preferimos la cámara frontal; si no existe, la primera de la lista
        WebCamDevice elegido = System.Array.Find(dispositivos, d => d.isFrontFacing);
        if (string.IsNullOrEmpty(elegido.name)) elegido = dispositivos[0];
        Debug.Log("Cámara usada en el espejo: " + elegido.name);

        camara = new WebCamTexture(elegido.name, 640, 480, 30);
        pantalla.material.mainTexture = camara;
    }

    protected override void Update()
    {
        base.Update();
        if (camara == null) return;

        GameManager gm = GameManager.Instancia;
        bool cerca = gm != null && Vector3.Distance(gm.jugador.transform.position, transform.position) < distanciaEncendido;
        if (cerca && !camara.isPlaying) camara.Play();
        if (!cerca && camara.isPlaying) camara.Pause();
    }

    public override void AlCompletarMirada()
    {
        descubierto = true;
        AlSalirMirada();
        HacerFoto();
        EventosJuego.LanzarPistaEncontrada(nivel);
    }

    void HacerFoto()
    {
        if (camara == null || !camara.isPlaying) return;

        Texture2D foto = new Texture2D(camara.width, camara.height);
        foto.SetPixels(camara.GetPixels());
        foto.Apply();
        fotos++;
        string ruta = Path.Combine(Application.persistentDataPath, "recuerdo_" + fotos + ".png");
        File.WriteAllBytes(ruta, foto.EncodeToPNG());
        Debug.Log("Foto del espejo guardada en " + ruta);
    }

    void OnDestroy()
    {
        if (camara != null) camara.Stop();
    }
}
