using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonTileController : MonoBehaviour
{
    public GameObject jogoUI; // UI da Scene Jogo
    public Button tileButton;
    private Camera mainCamera; // Referência à câmera principal

    void Start()
    {
       /* PlayerPrefs.SetInt("PuzzleCompleted", 0); // Garante que o puzzle sempre começa não resolvido
        PlayerPrefs.Save();*/

        bool puzzleResolvido = PlayerPrefs.GetInt("PuzzleCompleted", 0) == 1;
        tileButton.interactable = !puzzleResolvido;
        tileButton.gameObject.SetActive(!puzzleResolvido);

        // Obtém a referência à câmera principal
        mainCamera = Camera.main;
    }

    public void Tile()
    {
        if (jogoUI != null)
            jogoUI.SetActive(false);

        // Desativa a câmera principal da cena do jogo
        if (mainCamera != null)
            mainCamera.gameObject.SetActive(false);

        SceneManager.LoadScene("Tile", LoadSceneMode.Additive);
    }
}

