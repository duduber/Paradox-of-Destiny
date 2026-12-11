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
    public Camera mainCamera;

    public GameObject objetoA;
    public GameObject objetoB;

    private bool jogadorSaiuPeloBotao = false;
    private bool puzzleFoiCompletado = false;
    private bool chaveApanhada = false; // NOVO

    void Awake()
    {
        if (objetoA == null || objetoB == null)
        {
            Debug.LogWarning("Objetos não atribuídos.");
            enabled = false;
            return;
        }
    }

    void Start()
    {
        mainCamera = Camera.main;
    }

    public void JogadorSaiuPeloBotao()
    {
        jogadorSaiuPeloBotao = true;
        ReativarJogoUI();
    }

    public void PuzzleCompletado()
    {
        puzzleFoiCompletado = true;

        imageToChange.sprite = completedSprite;
        gameObjectToShow.SetActive(true);

        if (tileButton != null)
        {
            tileButton.interactable = false;
            tileButton.gameObject.SetActive(false);
        }

        if (!chaveApanhada && objetoB != null) // Só mostra a chave se ainda não foi apanhada
            objetoB.SetActive(true);

        ReativarJogoUI();
    }

    private void ReativarJogoUI()
    {
        SceneManager.UnloadSceneAsync("Tile");

        if (jogoUI != null)
            jogoUI.SetActive(true);

        if (mainCamera != null)
            mainCamera.gameObject.SetActive(true);
    }

    void Update()
    {
        if (!puzzleFoiCompletado && objetoA != null && objetoB != null)
        {
            objetoB.SetActive(objetoA.activeSelf);
        }
    }

    public bool PuzzleFoiCompletado()
    {
        return puzzleFoiCompletado;
    }

    public void AplicarEstadoPuzzleCompleto()
    {
        puzzleFoiCompletado = true;

        imageToChange.sprite = completedSprite;
        gameObjectToShow.SetActive(true);

        if (tileButton != null)
        {
            tileButton.interactable = false;
            tileButton.gameObject.SetActive(false);
        }

        if (!chaveApanhada && objetoB != null)
            objetoB.SetActive(true);
    }

    // NOVOS MÉTODOS PARA O SISTEMA DE SAVE
    public void ChaveFoiApanhadaNoJogo()
    {
        chaveApanhada = true;

        if (objetoB != null)
            objetoB.SetActive(false);
    }

    public bool ChaveFoiApanhada()
    {
        return chaveApanhada;
    }

    public void EsconderChave()
    {
        chaveApanhada = true;

        if (objetoB != null)
            objetoB.SetActive(false);
    }
}
