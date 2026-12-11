using TMPro;
using UnityEngine;

public class TextoTraduzivel : MonoBehaviour
{
    public string chave; // Exemplo: "BEM_VINDO", "USE_SETAS"

    private TextMeshProUGUI textoTMP;

    void Start()
    {
        textoTMP = GetComponent<TextMeshProUGUI>();
        AtualizarTexto();
    }

    public void AtualizarTexto()
    {
        if (textoTMP == null) textoTMP = GetComponent<TextMeshProUGUI>();

        if (LanguageManager.Instance != null && !string.IsNullOrEmpty(chave))
        {
            textoTMP.text = LanguageManager.Instance.Traduzir(chave);
        }
    }
}
