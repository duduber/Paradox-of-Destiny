using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance;

    // Lista completa de itens possíveis (configurada no Inspector)
    public List<ItemData> itemDataList = new List<ItemData>();

    // Referência aos slots de inventário (configurar no Inspector)
    public Image[] inventorySlots;

    // Itens atualmente guardados no inventário
    private readonly List<ItemData> inventory = new List<ItemData>();

    // Índice do slot selecionado
    private int selectedSlot = -1;

    // Som ao pegar um item
    public AudioClip itemPickupSound;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ← essencial para o SaveManager funcionar
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("InventoryController inicializado.");
        SetupSlotClicks();
    }



    // Configura evento de clique em cada slot
    private void SetupSlotClicks()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            int index = i;

            // Cria componente de evento (EventTrigger) se não existir
            EventTrigger trigger = inventorySlots[i].GetComponent<EventTrigger>();
            if (trigger == null)
                trigger = inventorySlots[i].gameObject.AddComponent<EventTrigger>();

            // Configura o clique
            EventTrigger.Entry entry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerClick
            };
            entry.callback.AddListener((data) => SelectItem(index));
            trigger.triggers.Add(entry);

            // Garante que o Outline existe e começa desativado
            Outline outline = inventorySlots[i].GetComponent<Outline>();
            if (outline == null)
                outline = inventorySlots[i].gameObject.AddComponent<Outline>();

            outline.enabled = false;
        }
    }

    // Adiciona item ao inventário (se houver espaço)
    public bool AddItem(string itemName)
    {
        if (inventory.Count >= inventorySlots.Length)
        {
            Debug.Log("Inventário cheio!");

            if (MessageTriggerController.Instance != null)
                MessageTriggerController.Instance.TriggerMensagemExterna(LanguageManager.Instance.Traduzir("INVENTARIO_CHEIO"));

            return false;
        }

        ItemData newItem = itemDataList.Find(item => item.itemName == itemName);
        if (newItem == null)
        {
            Debug.LogWarning("Item não encontrado nos dados!");
            return false;
        }

        inventory.Add(newItem);
        UpdateInventoryUI();
        Debug.Log("Item adicionado ao inventário: " + itemName);

        GetComponent<AudioSource>()?.PlayOneShot(itemPickupSound);

        if (MessageTriggerController.Instance != null)
        {
            string obtido = LanguageManager.Instance.Traduzir("ITEM_OBTIDO");
            string nomeTraduzido = LanguageManager.Instance.Traduzir(newItem.itemName);
            MessageTriggerController.Instance.TriggerMensagemExterna(obtido + " " + nomeTraduzido);
        }

        return true;
    }





    // Atualiza a aparência dos slots de inventário
    private void UpdateInventoryUI()
    {
        if (inventorySlots == null || inventorySlots.Length == 0)
        {
            Debug.LogWarning("Slots de inventário não definidos.");
            return;
        }

        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i] == null) continue;

            Image slotImage = inventorySlots[i];
            Outline outline = slotImage.GetComponent<Outline>();

            if (i < inventory.Count && inventory[i] != null)
            {
                slotImage.sprite = inventory[i].itemSprite;
                slotImage.enabled = true;
            }
            else
            {
                slotImage.sprite = null;
                slotImage.enabled = false;
            }

            if (outline != null)
            {
                outline.enabled = (i == selectedSlot);
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
        }
    }


    // Seleciona um item ao clicar no slot
    public void SelectItem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= inventory.Count)
        {
            Debug.LogWarning("Slot vazio ou índice inválido.");
            return;
        }

        selectedSlot = slotIndex;
        Debug.Log("Item selecionado: " + inventory[slotIndex].itemName);
        UpdateInventoryUI();

        // Mostra o nome traduzido do item na legenda
        string nomeVisivel = LanguageManager.Instance.Traduzir(inventory[slotIndex].itemName);
        if (MessageTriggerController.Instance != null)
            MessageTriggerController.Instance.TriggerMensagemExterna(nomeVisivel);
    }



    // Retorna o nome do item selecionado (caso exista)
    public string GetSelectedItem()
    {
        if (selectedSlot >= 0 && selectedSlot < inventory.Count)
            return inventory[selectedSlot].itemName;

        return null;
    }

    // Remove o item selecionado do inventário
    public void RemoveSelectedItem()
    {
        if (selectedSlot < 0 || selectedSlot >= inventory.Count)
        {
            Debug.LogWarning("Nenhum item selecionado para remover.");
            return;
        }

        Debug.Log("Removendo item: " + inventory[selectedSlot].itemName);
        inventory.RemoveAt(selectedSlot);
        selectedSlot = -1;
        UpdateInventoryUI();
        // Depois de UpdateInventoryUI();
        AtualizarEstadoItensUsados();

    }

    // Remove um item específico pelo nome
    public void RemoveItem(string itemName)
    {
        ItemData itemToRemove = inventory.Find(item => item.itemName == itemName);
        if (itemToRemove != null)
        {
            inventory.Remove(itemToRemove);
            Debug.Log("Item removido do inventário: " + itemName);
            UpdateInventoryUI();
        }
        else
        {
            Debug.LogWarning("Item não encontrado no inventário: " + itemName);
        }
        // Depois de UpdateInventoryUI();
        AtualizarEstadoItensUsados();

    }

    // Exemplo de interação: coloca um item no target
    public void PlaceItemOnTarget(GameObject target)
    {
        if (selectedSlot < 0 || selectedSlot >= inventory.Count)
        {
            Debug.LogWarning("Nenhum item selecionado ou posição inválida.");
            return;
        }

        string selectedItem = inventory[selectedSlot].itemName;
        Debug.Log("Colocando item: " + selectedItem + " no objeto: " + target.name);

        if (target.CompareTag("Chest") && selectedItem == "ChaveMisteriosa")
        {
            Debug.Log("Baú destrancado!");
            target.GetComponent<ChestController>().OpenChest();
        }

        RemoveSelectedItem();
    }

    public int GetInventoryCount()
    {
        return inventory.Count;
    }

    public int GetInventorySize()
    {
        return inventorySlots.Length;
    }

    public ItemData GetItemByIndex(int index)
    {
        if (index >= 0 && index < inventory.Count)
            return inventory[index];
        return null;
    }





    //Save/Load Inventory Data (SaveManager.cs) - SaveManager.cs 
    public List<string> GetItemNames()
    {
        List<string> nomes = new List<string>();
        foreach (var item in inventory)
            nomes.Add(item.itemName);
        return nomes;
    }

    public void RestoreFromSave(List<string> nomes)
    {
        inventory.Clear();

        foreach (string nome in nomes)
        {
            ItemData item = itemDataList.Find(x => x.itemName == nome);
            if (item != null)
                inventory.Add(item);
        }

        UpdateInventoryUI();
        // Depois de UpdateInventoryUI();
        AtualizarEstadoItensUsados();

    }

    private void AtualizarEstadoItensUsados()
    {
        var estados = SaveManager.Instance.currentSave.estadosDosItens;
        var nomesNoInventario = GetItemNames();

        // Passo 1: encontrar quais precisam de atualização
        List<string> itensParaAtualizar = new();

        foreach (var item in estados.Keys)
        {
            if (estados[item] == "false" && !nomesNoInventario.Contains(item))
            {
                itensParaAtualizar.Add(item);
            }
        }

        // Passo 2: atualizar fora do foreach original
        foreach (var item in itensParaAtualizar)
        {
            estados[item] = "true";
            Debug.Log("Item usado detectado automaticamente: " + item);
        }
    }





}