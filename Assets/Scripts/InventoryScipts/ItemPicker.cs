using UnityEngine;
//Este codigo é responsável por pegar o item e adicionar ao inventário
public class ItemPicker : MonoBehaviour
{
    public string itemName;  // Nome do item que será usado para identificá-lo no inventário

    private void OnMouseDown()
    {
        if (InventoryController.Instance != null)
        {
            InventoryController.Instance.AddItem(itemName);  // Passa o nome do item para o InventoryController
            Destroy(gameObject);                             // Destroi o item após ser apanhado
        }
    }
}