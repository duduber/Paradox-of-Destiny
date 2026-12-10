using UnityEngine;

// Este script é usado em objetos clicáveis onde o jogador precisa de usar o item correto.
// Se o item errado (ou nenhum) estiver selecionado, uma mensagem é mostrada na UI.
// Se o item estiver certo, não aparece nada e o uso é considerado válido.

public class MessageUntrigger : MonoBehaviour
{
    // Texto da mensagem que será mostrada se o item não for o correto.
    // Usa uma chave de tradução (ex: "PRECISA_CHAVE") para suporte a múltiplos idiomas.
    [Tooltip("Mensagem mostrada se o item estiver errado ou nenhum selecionado (usa uma chave, ex: 'PRECISA_CHAVE')")]
    public string mensagemSemItem;

    // Nome exato do item necessário (deve coincidir com o nome usado no InventoryController)
    public string itemNecessario;

    // Controla se o item já foi usado corretamente uma vez. Evita mostrar mensagens após uso.
    private bool itemFoiUsado = false;

    // Este método é chamado automaticamente quando o jogador clica neste objeto com o rato
    public void OnMouseDown()
    {
        // Se o item já foi usado corretamente antes, não faz mais nada
        if (itemFoiUsado) return;

        // Obtém o nome do item atualmente selecionado no inventário
        string itemSelecionado = InventoryController.Instance?.GetSelectedItem();

        // Debug: mostra na consola qual item está selecionado e qual é o necessário
        Debug.Log($"Item selecionado no clique: '{itemSelecionado}'");
        Debug.Log($"Item necessário: '{itemNecessario}'");

        // Se o item selecionado for válido e for igual ao item necessário
        if (!string.IsNullOrEmpty(itemSelecionado) && itemSelecionado.Trim() == itemNecessario.Trim())
        {
            // Item correto. Marca como usado e não mostra nenhuma mensagem
            Debug.Log("Item correto selecionado. Nenhuma mensagem será mostrada.");
            itemFoiUsado = true;
            return;
        }

        // Se o item for inválido ou incorreto, mostra a mensagem de erro na UI
        if (MessageTriggerController.Instance != null)
        {
            Debug.Log("Item não está correto. Mostrando legenda.");

            // Traduz a mensagem usando o sistema de idiomas
            string textoTraduzido = LanguageManager.Instance.Traduzir(mensagemSemItem);

            // Mostra a legenda temporária
            MessageTriggerController.Instance.TriggerMensagemExterna(textoTraduzido);
        }
    }
}
