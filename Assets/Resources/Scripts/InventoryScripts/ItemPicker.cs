using UnityEngine;

// Este script deve ser colocado num objeto do jogo que o jogador pode apanhar (ex: chave, item, etc.)
public class ItemPicker : MonoBehaviour
{
    // Nome do item (deve ser igual ao usado no sistema de inventário e no sistema de save)
    public string itemName;

    // Referência ao Collider2D deste objeto (usado para ativar/desativar colisões)
    private Collider2D col;

    // Este método é chamado assim que o objeto é criado (antes do Start)
    private void Awake()
    {
        // Obtém o componente Collider2D deste objeto (ex: BoxCollider2D)
        col = GetComponent<Collider2D>();
    }

    // Este método é chamado quando o jogo começa (ou o objeto é ativado)
    void Start()
    {
        string estado = null;

        // Verifica se já existe um save e se este item foi guardado no sistema
        if (SaveManager.Instance != null && SaveManager.Instance.currentSave.estadosDosItens.TryGetValue(itemName, out estado))
        {
            // Se o item estiver marcado como "false" (já apanhado) ou "true" (usado), ele é desativado
            if (estado == "false" || estado == "true")
            {
                gameObject.SetActive(false); // Esconde o objeto do mundo
            }
        }
    }

    // Este método é chamado sempre que o objeto é ativado na cena
    private void OnEnable()
    {
        // Inicia uma rotina para reativar o collider (importante para evitar bugs)
        StartCoroutine(ReactivateCollider());
    }

    // Rotina que espera um frame para forçar o collider a ser reativado
    private System.Collections.IEnumerator ReactivateCollider()
    {
        yield return new WaitForEndOfFrame(); // Espera até o final do frame atual

        if (col != null)
        {
            col.enabled = false; // Desativa o collider
            col.enabled = true;  // E ativa novamente (corrige erros de física ao reativar objetos)
        }
    }

    // Este método é chamado quando o jogador clica com o rato em cima do objeto
    private void OnMouseDown()
    {
        // Garante que o inventário existe
        if (InventoryController.Instance == null)
        {
            Debug.LogWarning("InventoryController não encontrado!");
            return;
        }

        // Tenta adicionar o item ao inventário
        bool foiAdicionado = InventoryController.Instance.AddItem(itemName);

        if (foiAdicionado)
        {
            // Marca o item como "apanhado mas ainda não usado" no save (estado = false)
            SaveManager.Instance.currentSave.estadosDosItens[itemName] = "false";

            // Desativa o objeto, já foi apanhado
            gameObject.SetActive(false);
        }
    }
}
