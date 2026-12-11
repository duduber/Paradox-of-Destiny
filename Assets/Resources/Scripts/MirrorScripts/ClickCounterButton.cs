using UnityEngine;
using UnityEngine.UI;

public class ClickCounterButton : MonoBehaviour
{
    public Button button; // O botão a ser clicado
    public GameObject[] imagesToActivate; // Imagens a serem ativadas
    public GameObject[] imagesToDeactivate; // Imagens a serem desativadas
    public string requiredItem = "Coroa"; // Item a ser removido após 3 cliques

    private int clickCount = 0;
    private const int requiredClicks = 3;

    private void Start()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClick);
        }
    }

    private void OnButtonClick()
    {
        clickCount++;
        if (clickCount >= requiredClicks)
        {
            ActivateImages();
            DeactivateImages();
            InventoryController.Instance?.RemoveItem(requiredItem); // Remove a Coroa do inventário
            clickCount = 0; // Reinicia o contador

        }
    }

    private void ActivateImages()
    {
        foreach (GameObject obj in imagesToActivate)
        {
            if (obj != null) obj.SetActive(true);
        }
    }

    private void DeactivateImages()
    {
        foreach (GameObject obj in imagesToDeactivate)
        {
            if (obj != null) obj.SetActive(false);
        }
    }
}