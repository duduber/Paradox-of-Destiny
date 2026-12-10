using TMPro;
using UnityEngine;
using System.Collections;

public class LegendaAoIniciar : MonoBehaviour
{
    public TextMeshProUGUI legendaTMP; // O componente TMP
    [TextArea]
    public string chaveTextoInicial = "MENSAGEM_ERRO_DEBUG"; // Chave da legenda

    private CanvasGroup canvasGroup;

    private IEnumerator Start()
    {
        yield return new WaitUntil(() =>
            LanguageManager.Instance != null &&
            SaveManager.Instance != null &&
            SaveManager.Instance.hasLoaded
        );

        float tempoMaximo = 1f;
        float tempo = 0f;

        while (LanguageManager.Instance.idiomaAtual == LanguageManager.Idioma.PortuguesPT && tempo < tempoMaximo)
        {
            tempo += Time.deltaTime;
            yield return null;
        }

        if (legendaTMP == null)
        {
            Debug.LogWarning("Legenda TMP não atribuída.");
            yield break;
        }

        canvasGroup = legendaTMP.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = legendaTMP.gameObject.AddComponent<CanvasGroup>();

        string textoTraduzido = LanguageManager.Instance.Traduzir(chaveTextoInicial);
        yield return MostrarLegendaCoroutine(textoTraduzido);
    }

    private IEnumerator MostrarLegendaCoroutine(string texto)
    {
        if (legendaTMP == null || canvasGroup == null || canvasGroup.gameObject == null) yield break;

        legendaTMP.text = texto;
        canvasGroup.alpha = 0;
        canvasGroup.gameObject.SetActive(true);

        float duracao = 0.5f;
        float tempo = 0;

        // Fade-in
        while (tempo < duracao)
        {
            if (canvasGroup == null) yield break;
            canvasGroup.alpha = Mathf.Lerp(0, 1, tempo / duracao);
            tempo += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1;
        yield return new WaitForSeconds(2f);

        // Fade-out
        tempo = 0;
        while (tempo < duracao)
        {
            if (canvasGroup == null) yield break;
            canvasGroup.alpha = Mathf.Lerp(1, 0, tempo / duracao);
            tempo += Time.deltaTime;
            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.gameObject.SetActive(false);
        }

        legendaTMP.text = "";
    }
}
