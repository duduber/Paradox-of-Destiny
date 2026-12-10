using UnityEngine;

//Ao clicar com o item certo em algum objeto faz aparecer coisas utilizado nos targets e na porta final
public class ItemActivationController : MonoBehaviour
{
    public string requiredItem;  // Item necessário para interagir
    public GameObject objectToAppear;  // Objeto que vai aparecer ao clicar

    private void OnMouseDown()
    {
        string selectedItem = InventoryController.Instance?.GetSelectedItem();
        if (selectedItem == requiredItem)
        {
            InventoryController.Instance?.RemoveSelectedItem();

            if (objectToAppear != null)
                objectToAppear.SetActive(true);

            gameObject.SetActive(false); // ← CORREÇÃO
        }
    }

}