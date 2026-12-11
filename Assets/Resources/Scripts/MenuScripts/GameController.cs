using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public void Pausa()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Additive); // Adiciona o menu sem destruir a cena do jogo
    }
}
