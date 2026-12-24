using UnityEngine;

public class VozPersonaje : MonoBehaviour
{
    public float tono = 0.8f;    
    public float velocidad = 1.1f;

    AndroidJavaObject tts;
    bool lista;

    class AlIniciar : AndroidJavaProxy
    {
        VozPersonaje voz;
        public AlIniciar(VozPersonaje v) : base("android.speech.tts.TextToSpeech$OnInitListener") { voz = v; }
        void onInit(int estado) { voz.lista = estado == 0; }
    }

    void Start()
    {
        if (Application.platform != RuntimePlatform.Android) return;
        var actividad = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
            .GetStatic<AndroidJavaObject>("currentActivity");
        tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", actividad, new AlIniciar(this));
    }

    public bool Decir(string texto)
    {
        if (!lista) return false;
        tts.Call<int>("setLanguage", new AndroidJavaObject("java.util.Locale", "es", "ES"));
        tts.Call<int>("setPitch", tono);
        tts.Call<int>("setSpeechRate", velocidad);
        tts.Call<int>("speak", texto, 0, new AndroidJavaObject("android.os.Bundle"), "respuesta");
        return true;
    }

    void OnDestroy() { tts?.Call("shutdown"); }
}