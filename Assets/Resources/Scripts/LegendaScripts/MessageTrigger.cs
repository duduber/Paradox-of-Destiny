using UnityEngine;

public class MessageTrigger : MonoBehaviour
{
    [Tooltip("Usa uma chave de texto como 'GAVETAS_FECHADAS'")]
    public string messageText; // Chave da mensagem

    public string GetTextoTraduzido()
    {
        return LanguageManager.Instance.Traduzir(messageText);
    }
}
