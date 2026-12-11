using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoVoltar : MonoBehaviour
{
    public GameObject tileCanvas; // Canvas da Scene Tile

    public void JogoVoltar()
    {
        // Envia uma mensagem ao PuzzleCompletationController indicando que o jogador saiu pelo botão
        PuzzleCompletationController puzzleController = FindObjectOfType<PuzzleCompletationController>();
        if (puzzleController != null)
        {
            puzzleController.JogadorSaiuPeloBotao();
        }

        // Desativar o Canvas da Scene Tile
        if (tileCanvas != null)
        {
            tileCanvas.SetActive(false);
        }

        // Fechar a Scene Tile
        SceneManager.UnloadSceneAsync("Tile");
    }
}

