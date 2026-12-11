using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ImageDisplayController : MonoBehaviour
{
    public GameObject[] imageDisplays;
    private int currentIndex = 0;

    public Button nextButton;
    public Button previousButton;
    public Image blackScreen;
    public float blinkDuration = 0.5f;

    void Start()
    {
        // Verifica qual ImageDisplay está guardado no save
        string savedName = SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;


        for (int i = 0; i < imageDisplays.Length; i++)
        {
            if (imageDisplays[i].name == savedName)
            {
                currentIndex = i;
                break;
            }
        }

        UpdateImageDisplay();

        if (nextButton != null)
            nextButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowNextImage()));
        else
            Debug.LogWarning("nextButton não está atribuído.");

        if (previousButton != null)
            previousButton.onClick.AddListener(() => StartCoroutine(BlinkAndShowPreviousImage()));
        else
            Debug.LogWarning("previousButton não está atribuído.");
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
        imageDisplays[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % imageDisplays.Length;
        UpdateImageDisplay();
    }

    void ShowPreviousImage()
    {
        imageDisplays[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + imageDisplays.Length) % imageDisplays.Length;
        UpdateImageDisplay();
    }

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
