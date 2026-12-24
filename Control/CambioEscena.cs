using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : ObjetoMirable
{
    public string nombreEscena;

    public override bool PuedeMirarse => true;

    public override void AlCompletarMirada()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}