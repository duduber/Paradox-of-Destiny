using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public GameObject jogoUI; // Referência à UI do jogo

    public void LoadPuzzleScene()
    {
        // Desativa a UI do jogo
        jogoUI.SetActive(false);

        // Carrega a cena do puzzle
        SceneManager.LoadScene("Tile", LoadSceneMode.Additive);
    }

    public void UnloadPuzzleScene()
    {
        // Reativa a UI do jogo
        jogoUI.SetActive(true);

        // Descarrega a cena do puzzle
        SceneManager.UnloadSceneAsync("Tile");
    }
}

