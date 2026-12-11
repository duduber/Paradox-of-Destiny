using UnityEngine;

public class CoroaMirrorController : MonoBehaviour
{
    public string requiredItem = "Coroa"; // Item necessário para ativar os objetos
    public GameObject[] objectsToShow; // Array de objetos a ativar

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
        string selectedItem = InventoryController.Instance?.GetSelectedItem();
        if (selectedItem == requiredItem)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

}