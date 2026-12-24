using UnityEngine;

/// <summary>
/// Notificador central del juego (patrón Observador con delegados y eventos de C#).
/// Ningún script necesita conocer a los demás: el que provoca un cambio llama a un
/// método Lanzar... y todos los que estén suscritos ejecutan su función de respuesta.
/// Cada suscriptor se da de baja en OnDisable para no dejar referencias colgando.
/// </summary>
public static class EventosJuego
{
    public delegate void Notificacion();
    public delegate void NotificacionNivel(int nivel);
    public delegate void NotificacionTexto(string texto);
    public delegate void NotificacionLineas(string[] lineas);
    public delegate void NotificacionSonido(TipoSonido tipo);

    // Diálogos y textos de la interfaz
    public static event Notificacion OnDialogoTerminado;
    public static event NotificacionLineas OnDialogo;
    public static event NotificacionTexto OnObjetivo;

    // Progreso de los niveles
    public static event NotificacionNivel OnPistaEncontrada;
    public static event NotificacionNivel OnObjetoConseguido;
    public static event NotificacionNivel OnNivelCompletado;

    // Final del juego
    public static event Notificacion OnEpifania;
    public static event Notificacion OnPersecucion;
    public static event Notificacion OnAtrapado;
    public static event Notificacion OnVictoria;

    // Sensores
    public static event Notificacion OnAgitar;

    // Efectos de sonido
    public static event NotificacionSonido OnSonido;

    public static void LanzarDialogo(params string[] lineas) { OnDialogo?.Invoke(lineas); }
    public static void LanzarDialogoTerminado() { OnDialogoTerminado?.Invoke(); }
    public static void LanzarObjetivo(string texto) { OnObjetivo?.Invoke(texto); }
    public static void LanzarPistaEncontrada(int nivel) { OnPistaEncontrada?.Invoke(nivel); }
    public static void LanzarObjetoConseguido(int nivel) { OnObjetoConseguido?.Invoke(nivel); }
    public static void LanzarNivelCompletado(int nivel) { OnNivelCompletado?.Invoke(nivel); }
    public static void LanzarEpifania() { OnEpifania?.Invoke(); }
    public static void LanzarPersecucion() { OnPersecucion?.Invoke(); }
    public static void LanzarAtrapado() { OnAtrapado?.Invoke(); }
    public static void LanzarVictoria() { OnVictoria?.Invoke(); }
    public static void LanzarAgitar() { OnAgitar?.Invoke(); }
    public static void LanzarSonido(TipoSonido tipo) { OnSonido?.Invoke(tipo); }
}

public enum TipoSonido
{
    Recoger,
    Pista,
    Puerta,
    Altavoz,
    Golpe,
    Atrapado
}

