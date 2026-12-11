using System.Collections;  // Adiciona a diretiva using necessária
using UnityEngine;
using UnityEngine.UI;  // Necessário para interagir com os botões UI

public class ImageDisplayController : MonoBehaviour
{
    public GameObject[] imageDisplays;  // Arranjo dos GameObjects ImageDisplay1 a ImageDisplay4
    private int currentIndex = 0;  // Índice do GameObject atual

    public Button nextButton;  // Botão para avançar para a próxima imagem
    public Button previousButton;  // Botão para voltar para a imagem anterior
    public Image blackScreen;  // Imagem preta para a piscada
    public float blinkDuration = 0.5f;  // Duração da piscada

    void Start()
    {
        // Inicializa a primeira imagem (imageDisplay1)
        UpdateImageDisplay();

        // Adiciona ouvintes aos botões para navegação
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowNextImage()));
        }
        else
        {
            Debug.LogWarning("nextButton não está atribuído.");
        }

        if (previousButton != null)
        {
            previousButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowPreviousImage()));
        }
        else
        {
            Debug.LogWarning("previousButton não está atribuído.");
        }
    }

    IEnumerator BlinkAndShowNextImage()
    {
        yield return StartCoroutine(Blink());
        ShowNextImage();
    }

    IEnumerator BlinkAndShowPreviousImage()
    {
        yield return StartCoroutine(Blink());
        ShowPreviousImage();
    }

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

    void ShowNextImage()
    {
        // Desativa o GameObject atual
        if (imageDisplays[currentIndex] != null)
        {
            imageDisplays[currentIndex].SetActive(false);
        }

        // Incrementa o índice e, se for maior que 3 (último índice), volta a 0
        currentIndex = (currentIndex + 1) % imageDisplays.Length;

        // Ativa o próximo GameObject
        UpdateImageDisplay();
    }

    void ShowPreviousImage()
    {
        // Desativa o GameObject atual
        if (imageDisplays[currentIndex] != null)
        {
            imageDisplays[currentIndex].SetActive(false);
        }

        // Decrementa o índice e, se for menor que 0, volta a 3 (último índice)
        currentIndex = (currentIndex - 1 + imageDisplays.Length) % imageDisplays.Length;

        // Ativa o GameObject anterior
        UpdateImageDisplay();
    }

    void UpdateImageDisplay()
    {
        // Ativa o GameObject atual
        if (imageDisplays[currentIndex] != null)
        {
            imageDisplays[currentIndex].SetActive(true);
        }
    }
}
