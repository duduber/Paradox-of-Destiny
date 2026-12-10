using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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

    // Método chamado quando o botão é clicado
    private void OnButtonClick()
    {
        clickCount++; // Incrementa o número de cliques realizados (O butão é ativo quando tem 3 cliques)

        // Verifica se o número de cliques atingiu o necessário
        if (clickCount >= requiredClicks)
        {
            ActivateImages(); // Ativa as imagens necessárias (chave final)
            StartCoroutine(DelayBeforeStartCoroutine()); // aguarda uns segundos para nao ser instantano
            DeactivateImages(); // Desativa as imagens que não são mais necessárias 
            InventoryController.Instance?.RemoveItem(requiredItem); // Remove o item necessário (Coroa) do inventário
            clickCount = 0; // Reinicia o contador para permitir futuras ativações (porem o botao ja foi desativado em cima)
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


    private IEnumerator DelayBeforeStartCoroutine()
    {
        yield return new WaitForSeconds(1.1f);
    }
}