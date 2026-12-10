using UnityEngine;
using System.Collections;

public class CoroaMirrorController : MonoBehaviour
{
    public string requiredItem = "Coroa"; // Item necessário para ativar os objetos
    public GameObject[] objectsToShow; // Array de objetos a ativar
    public GameObject[] Butoes;

    private bool jaUsado = false; // Evita reexecução

    void Start()
    {
        // Certifica-te de que os objetos começam desativados
        foreach (GameObject obj in objectsToShow)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    void OnMouseDown()
    {
        if (jaUsado) return;

        string selectedItem = InventoryController.Instance?.GetSelectedItem();
        if (selectedItem == requiredItem)
        {
            jaUsado = true;

            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }

            // Remove o item do inventário
            InventoryController.Instance.RemoveItem(requiredItem);
        }

        //desativar os butoes
        foreach (GameObject butao in Butoes)
        {
            if (butao != null)
                butao.SetActive(false);
        }
    }

}
