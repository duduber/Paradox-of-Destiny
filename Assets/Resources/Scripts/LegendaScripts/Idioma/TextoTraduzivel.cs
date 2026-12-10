using TMPro;
using UnityEngine;

// Este script é usado para traduzir automaticamente um texto da UI (TextMeshPro) com base na linguagem selecionada.
// Deve ser colocado em objetos de texto (TextMeshProUGUI) que mostrem frases fixas no ecrã, como botões, instruções, etc.

public class TextoTraduzivel : MonoBehaviour
{
    // Chave usada para identificar o texto no sistema de idiomas.
    // Exemplo: "BEM_VINDO", "USE_SETAS", "INICIAR_JOGO"
    public string chave;

    // Referência ao componente de texto onde será aplicada a tradução
    private TextMeshProUGUI textoTMP;

    // Ao iniciar, obtém o componente de texto e atualiza-o com o texto traduzido
    void Start()
    {
        textoTMP = GetComponent<TextMeshProUGUI>();
        AtualizarTexto();
    }

    // Pode ser chamado manualmente para forçar a atualização da tradução (ex: ao mudar o idioma durante o jogo)
    public void AtualizarTexto()
    {
        // Garante que o componente está atribuído
        if (textoTMP == null)
            textoTMP = GetComponent<TextMeshProUGUI>();

        // Se o sistema de idiomas estiver pronto e a chave for válida, aplica a tradução
        if (LanguageManager.Instance != null && !string.IsNullOrEmpty(chave))
        {
            textoTMP.text = LanguageManager.Instance.Traduzir(chave);
        }
    }
}
