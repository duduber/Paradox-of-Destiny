using UnityEngine;

public class MessageUntrigger : MonoBehaviour
{
    [Tooltip("Mensagem mostrada se o item estiver errado ou nenhum selecionado (usa uma chave, ex: 'PRECISA_CHAVE')")]
    public string mensagemSemItem;

    public string itemNecessario;
    private bool itemFoiUsado = false;

    public void OnMouseDown()
    {
        if (itemFoiUsado) return;

        string itemSelecionado = InventoryController.Instance?.GetSelectedItem();

        Debug.Log($"Item selecionado no clique: '{itemSelecionado}'");
        Debug.Log($"Item necessário: '{itemNecessario}'");

        if (!string.IsNullOrEmpty(itemSelecionado) && itemSelecionado.Trim() == itemNecessario.Trim())
        {
            Debug.Log("✅ Item correto selecionado. Nenhuma mensagem será mostrada.");
            itemFoiUsado = true;
            return;
        }

        if (MessageTriggerController.Instance != null)
        {
            Debug.Log("❌ Item não está correto. Mostrando legenda.");
            string textoTraduzido = LanguageManager.Instance.Traduzir(mensagemSemItem);
            MessageTriggerController.Instance.TriggerMensagemExterna(textoTraduzido);
        }
    }
}
