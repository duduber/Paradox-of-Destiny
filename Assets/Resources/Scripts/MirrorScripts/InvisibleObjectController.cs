using UnityEngine;

public class InvisibleObjectController : MonoBehaviour
{
    public string requiredItem;  // Item necessário para interagir
    public GameObject[] objectsToActivate;  // Objetos que vão aparecer ao clicar
    public GameObject objectToDestroy;  // Objeto que será destruído junto

    private bool activated = false;

    private void OnMouseDown()
    {
        if (activated) return;

        string selectedItem = InventoryController.Instance.GetSelectedItem();
        if (selectedItem == requiredItem)
        {
            MessageUntrigger messageUntrigger = GetComponent<MessageUntrigger>();
            if (messageUntrigger != null)
            {
                messageUntrigger.OnMouseDown();
            }

            InventoryController.Instance.RemoveSelectedItem();
            ActivateObjects();

            // CORREÇÃO: em vez de Destroy
            gameObject.SetActive(false);
            if (objectToDestroy != null) objectToDestroy.SetActive(false);
        }
    }


    private void ActivateObjects()
    {
        activated = true;
        foreach (GameObject obj in objectsToActivate)
        {
            if (obj != null) obj.SetActive(true);
        }
    }
}
