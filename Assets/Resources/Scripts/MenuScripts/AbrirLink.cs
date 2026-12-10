using UnityEngine;

public class AbrirLink : MonoBehaviour
{
    public void AbrirCanal()
    {
        //Este script abre el canal de youtube de Guisadoo onde está publicado o walkthrough do jogo.
        Application.OpenURL("https://www.youtube.com/@Guisadoo");
    }
}
