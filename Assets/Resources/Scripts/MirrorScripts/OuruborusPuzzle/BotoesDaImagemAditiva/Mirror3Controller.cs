using UnityEngine;

public class Mirror3Controller : MonoBehaviour
{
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
        
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    
}
