using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public GameObject jogoUI; // Referência à UI do jogo

    public void LoadPuzzleScene()
    {
        jogoUI.SetActive(false);
        SceneManager.LoadScene("Tile", LoadSceneMode.Additive);
    }

    public void UnloadPuzzleScene()
    {
        jogoUI.SetActive(true);
        SceneManager.UnloadSceneAsync("Tile");
    }

}

