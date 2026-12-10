using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Este script permite alternar entre diferentes ImageDisplays (ex: paredes numa sala em point-and-click),
// usando dois botões (próximo e anterior) com um efeito de piscar (fade preto rápido) entre transições.
public class ImageDisplayController : MonoBehaviour
{
    public GameObject[] imageDisplays;     // Lista dos GameObjects que representam as paredes/imagens
    private int currentIndex = 0;          // Índice da imagem atualmente visível

    public Button nextButton;              // Botão para mudar para a imagem seguinte
    public Button previousButton;          // Botão para voltar à imagem anterior
    public Image blackScreen;              // Imagem preta usada para o efeito de piscar
    public float blinkDuration = 0.5f;     // Duração do "piscar" em segundos

    void Start()
    {
        // Lê o nome do último ImageDisplay ativo guardado no ficheiro de save
        string savedName = SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;

        // Procura no array de imagens qual tem o nome igual ao guardado no save
        for (int i = 0; i < imageDisplays.Length; i++)
        {
            if (imageDisplays[i].name == savedName)
            {
                currentIndex = i;
                break;
            }
        }

        // Ativa apenas a imagem correspondente ao índice atual
        UpdateImageDisplay();

        // Liga o botão "next" ao método com efeito de piscar
        if (nextButton != null)
            nextButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowNextImage()));
        else
            Debug.LogWarning("nextButton não está atribuído.");

        // Liga o botão "previous" ao método com efeito de piscar
        if (previousButton != null)
            previousButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowPreviousImage()));
        else
            Debug.LogWarning("previousButton não está atribuído.");
    }

    // Pisca o ecrã e muda para a próxima imagem
    IEnumerator BlinkAndShowNextImage()
    {
        yield return StartCoroutine(Blink());
        ShowNextImage();
    }

    // Pisca o ecrã e muda para a imagem anterior
    IEnumerator BlinkAndShowPreviousImage()
    {
        yield return StartCoroutine(Blink());
        ShowPreviousImage();
    }

    // Mostra o efeito de piscar (aparece e desaparece o ecrã preto)
    IEnumerator Blink()
    {
        if (blackScreen != null)
        {
            blackScreen.gameObject.SetActive(true);
            yield return new WaitForSeconds(blinkDuration);
            blackScreen.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("blackScreen não está atribuído.");
        }
    }

    // Avança para a imagem seguinte (circular)
    void ShowNextImage()
    {
        imageDisplays[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % imageDisplays.Length;
        UpdateImageDisplay();
    }

    // Volta para a imagem anterior (circular)
    void ShowPreviousImage()
    {
        imageDisplays[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + imageDisplays.Length) % imageDisplays.Length;
        UpdateImageDisplay();
    }

    // Atualiza o estado das imagens: desativa todas e ativa apenas a atual
    void UpdateImageDisplay()
    {
        foreach (var display in imageDisplays)
        {
            if (display != null)
                display.SetActive(false);
        }

        if (imageDisplays[currentIndex] != null)
        {
            imageDisplays[currentIndex].SetActive(true);
        }
    }
}
