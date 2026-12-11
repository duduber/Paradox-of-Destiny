using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void Continuar()
    {
        SceneManager.UnloadSceneAsync("Menu"); // Fecha apenas o menu
    }

    public void Sair()
    {
        Application.Quit(); // Fecha o jogo
    }
}
