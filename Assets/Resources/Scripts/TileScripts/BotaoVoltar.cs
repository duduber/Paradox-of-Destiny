using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoVoltar : MonoBehaviour
{
    public GameObject tileCanvas; // Canvas da Scene Tile

    public void JogoVoltar()
    {
        PuzzleCompletationController puzzleController = FindObjectOfType<PuzzleCompletationController>();
        if (puzzleController != null)
        {
            puzzleController.JogadorSaiuPeloBotao();
        }

        if (tileCanvas != null)
        {
            tileCanvas.SetActive(false);
        }

        SceneManager.UnloadSceneAsync("Tile");

    }

}

