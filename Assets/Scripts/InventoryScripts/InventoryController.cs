using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//este codigo e responssvel por controlar o inventsrio, adicionar itens e selecionar itens, e atualizar a UI do inventsrio, e tambem por manter a lista de itens disponeveis.
public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;

    public List<ItemData> itemDataList = new List<ItemData>();  // Lista dos itens disponeveis
    public Image[] inventorySlots;                              // Os 4 slots de inventario
    private List<ItemData> inventory = new List<ItemData>();    // Itens apanhados
    private int selectedSlot = -1;                              // Nenhum item selecionado por padrao

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddItem(string itemName)
    {
        if (inventory.Count < inventorySlots.Length)  // Se houver espaco no inventario
        {
            // Procurar o item na lista de dados de itens
            ItemData newItem = itemDataList.Find(item => item.itemName == itemName);
            if (newItem != null)
            {
                inventory.Add(newItem);  // Adiciona o item ao inventario
                UpdateInventoryUI();  // Atualiza a UI do inventario
                Debug.Log("Item apanhado: " + itemName);
            }
            else
            {
                Debug.LogWarning("Item não encontrado na lista de dados!");
            }
        }
        else
        {
            Debug.Log("Inventário cheio!");
        }
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (i < inventory.Count)
            {
                inventorySlots[i].sprite = inventory[i].itemSprite;  // Atualiza o sprite do item no slot
                inventorySlots[i].enabled = true;
            }
            else
            {
                inventorySlots[i].sprite = null;  // Limpa o slot se estiver vazio
                inventorySlots[i].enabled = false;
            }
        }
    }

    public void SelectItem(int slotIndex)
    {
        if (slotIndex < inventory.Count)
        {
            selectedSlot = slotIndex;
            Debug.Log("Item selecionado: " + inventory[slotIndex].itemName);
        }
    }
}