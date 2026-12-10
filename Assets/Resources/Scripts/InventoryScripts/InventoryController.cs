using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Controlador principal do inventário do jogador
public class InventoryController : MonoBehaviour
{
    // Instância estática para permitir acesso global ao inventário
    public static InventoryController Instance;

    // Lista de todos os itens que podem existir no jogo (preenchida no Inspector)
    public List<ItemData> itemDataList = new List<ItemData>();

    // Referência aos espaços visuais do inventário (imagens que mostram os itens)
    public Image[] inventorySlots;

    // Lista de itens atualmente guardados no inventário
    private readonly List<ItemData> inventory = new List<ItemData>();

    // Índice do slot (espaço) atualmente selecionado pelo jogador
    private int selectedSlot = -1;

    // Som que toca ao apanhar um item
    public AudioClip itemPickupSound;


    // Função chamada automaticamente assim que o jogo inicia
    private void Awake()
    {
        // Garante que só existe uma instância deste script no jogo
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Não destruir ao trocar de cena (importante para o SaveManager)
        }
        else
        {
            Destroy(gameObject); // Se já houver outra instância, destrói esta
            return;
        }

        Debug.Log("InventoryController inicializado.");
        SetupSlotClicks(); // Prepara os botões para que possas clicar nos slots
    }

    // Associa ações de clique a cada slot do inventário
    private void SetupSlotClicks()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            int index = i; // Guarda o índice para o clique

            // Garante que há um componente para reagir a cliques
            EventTrigger trigger = inventorySlots[i].GetComponent<EventTrigger>();
            if (trigger == null)
                trigger = inventorySlots[i].gameObject.AddComponent<EventTrigger>();

            // Cria o evento de clique
            EventTrigger.Entry entry = new EventTrigger.Entry
            {
                eventID = EventTriggerType.PointerClick
            };
            entry.callback.AddListener((data) => SelectItem(index));
            trigger.triggers.Add(entry);

            // Garante que o destaque (Outline) está presente e desativado
            Outline outline = inventorySlots[i].GetComponent<Outline>();
            if (outline == null)
                outline = inventorySlots[i].gameObject.AddComponent<Outline>();

            outline.enabled = false;
        }
    }

    // Tenta adicionar um item ao inventário
    public bool AddItem(string itemName)
    {
        // Verifica se já está cheio
        if (inventory.Count >= inventorySlots.Length)
        {
            Debug.Log("Inventário cheio!");

            // Mostra mensagem na UI traduzida
            if (MessageTriggerController.Instance != null)
                MessageTriggerController.Instance.TriggerMensagemExterna(LanguageManager.Instance.Traduzir("INVENTARIO_CHEIO"));

            return false;
        }

        // Procura os dados do item na lista principal
        ItemData newItem = itemDataList.Find(item => item.itemName == itemName);
        if (newItem == null)
        {
            Debug.LogWarning("Item não encontrado nos dados!");
            return false;
        }

        // Adiciona à lista do inventário
        inventory.Add(newItem);
        UpdateInventoryUI(); // Atualiza a imagem

        Debug.Log("Item adicionado ao inventário: " + itemName);
        GetComponent<AudioSource>()?.PlayOneShot(itemPickupSound); // Toca o som

        // Mostra mensagem na UI com nome traduzido
        if (MessageTriggerController.Instance != null)
        {
            string obtido = LanguageManager.Instance.Traduzir("ITEM_OBTIDO");
            string nomeTraduzido = LanguageManager.Instance.Traduzir(newItem.itemName);
            MessageTriggerController.Instance.TriggerMensagemExterna(obtido + " " + nomeTraduzido);
        }

        return true;
    }

    // Atualiza os gráficos do inventário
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

            // Se tiver item nesse slot, mostra a imagem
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

            // Ativa o contorno se este slot estiver selecionado
            if (outline != null)
            {
                outline.enabled = (i == selectedSlot);
                outline.effectColor = Color.yellow;
                outline.effectDistance = new Vector2(5f, 5f);
            }
        }
    }

    // Seleciona um item ao clicar num slot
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

        // Mostra o nome do item na legenda
        string nomeVisivel = LanguageManager.Instance.Traduzir(inventory[slotIndex].itemName);
        if (MessageTriggerController.Instance != null)
            MessageTriggerController.Instance.TriggerMensagemExterna(nomeVisivel);
    }

    // Retorna o nome do item selecionado
    public string GetSelectedItem()
    {
        if (selectedSlot >= 0 && selectedSlot < inventory.Count)
            return inventory[selectedSlot].itemName;

        return null;
    }

    // Remove o item que está selecionado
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
        AtualizarEstadoItensUsados(); // Marca o item como usado no save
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

        AtualizarEstadoItensUsados(); // Marca como usado
    }

    // Usa um item no alvo, como por exemplo abrir um baú com uma chave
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
            target.GetComponent<ChestController>().OpenChest(); // Abre o baú
        }

        RemoveSelectedItem(); // Remove o item após usar
    }

    // Retorna quantos itens estão no inventário
    public int GetInventoryCount()
    {
        return inventory.Count;
    }

    // Retorna o número total de espaços disponíveis
    public int GetInventorySize()
    {
        return inventorySlots.Length;
    }

    // Devolve os dados de um item por posição (útil para UI ou debug)
    public ItemData GetItemByIndex(int index)
    {
        if (index >= 0 && index < inventory.Count)
            return inventory[index];
        return null;
    }

    // Retorna os nomes dos itens atuais (para guardar no save)
    public List<string> GetItemNames()
    {
        List<string> nomes = new List<string>();
        foreach (var item in inventory)
            nomes.Add(item.itemName);
        return nomes;
    }

    // Restaura o inventário a partir de nomes guardados no save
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
        AtualizarEstadoItensUsados(); // Garante que os itens desaparecidos sejam marcados como usados
    }

    // Marca como "usado" qualquer item que desapareceu do inventário
    private void AtualizarEstadoItensUsados()
    {
        var estados = SaveManager.Instance.currentSave.estadosDosItens;
        var nomesNoInventario = GetItemNames();

        List<string> itensParaAtualizar = new();

        foreach (var item in estados.Keys)
        {
            if (estados[item] == "false" && !nomesNoInventario.Contains(item))
            {
                itensParaAtualizar.Add(item); // Foi usado
            }
        }

        foreach (var item in itensParaAtualizar)
        {
            estados[item] = "true";
            Debug.Log("Item usado detectado automaticamente: " + item);
        }
    }
}
