using UnityEngine;

public class MessageUntrigger : MonoBehaviour
{
    [TextArea]
    public string mensagemSemItem;
    public string itemNecessario;
    private bool itemFoiUsado = false; // Evita exibir a legenda após o item ser usado

    public void OnMouseDown() // Agora é público e pode ser chamado de fora
    {
        if (itemFoiUsado) return; // Se o item foi usado, não faz nada

        string itemSelecionado = InventoryController.Instance?.GetSelectedItem();

        Debug.Log($"Item selecionado no clique: '{itemSelecionado}'");
        Debug.Log($"Item necessário: '{itemNecessario}'");

        if (!string.IsNullOrEmpty(itemSelecionado) && itemSelecionado.Trim() == itemNecessario.Trim())
        {
            Debug.Log("✅ Item correto selecionado. Nenhuma mensagem será mostrada.");
            itemFoiUsado = true; // Marca que o item foi utilizado
            return;
        }

        if (MessageTriggerController.Instance != null)
        {
            Debug.Log("❌ Item não está correto. Mostrando legenda.");
            MessageTriggerController.Instance.TriggerMensagemExterna(mensagemSemItem);
        }
    }
}
