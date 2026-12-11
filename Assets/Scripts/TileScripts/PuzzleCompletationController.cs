using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PuzzleCompletationController : MonoBehaviour
{
    public Image imageToChange;
    public Sprite completedSprite;
    public GameObject gameObjectToShow;
    public Button tileButton;
    public GameObject jogoUI;
    public Camera mainCamera; // Referência à câmera principal

    private bool jogadorSaiuPeloBotao = false;

    void Start()
    {
        PlayerPrefs.SetInt("PuzzleCompleted", 0); // Sempre inicia o puzzle como não resolvido
        PlayerPrefs.Save();

        // Obtém a referência à câmera principal
        mainCamera = Camera.main;
    }

    public void JogadorSaiuPeloBotao()
    {
        jogadorSaiuPeloBotao = true;
        ReativarJogoUI();
    }

    public void PuzzleCompletado()
    {
        // As mudanças sempre acontecem quando o puzzle é completado
        imageToChange.sprite = completedSprite;
        gameObjectToShow.SetActive(true);
        tileButton.interactable = false;
        tileButton.gameObject.SetActive(false);

        PlayerPrefs.SetInt("PuzzleCompleted", 1);
        PlayerPrefs.Save();

        ReativarJogoUI();
    }

    private void ReativarJogoUI()
    {
        SceneManager.UnloadSceneAsync("Tile");

        if (jogoUI != null)
        {
            jogoUI.SetActive(true);
        }

        // Reativar a câmera principal da cena do jogo
        if (mainCamera != null)
        {
            mainCamera.gameObject.SetActive(true);
        }
    }
}

