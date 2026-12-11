using TMPro;
using UnityEngine;
using System.Collections;

public class LegendaAoIniciar : MonoBehaviour
{
    public TextMeshProUGUI legendaTMP; // O componente TMP
    [TextArea]
    public string textoInicial = "Bem-vindo."; // Texto que aparece ao iniciar

    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = legendaTMP.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = legendaTMP.gameObject.AddComponent<CanvasGroup>();

        StartCoroutine(MostrarLegendaCoroutine(textoInicial));
    }

    private IEnumerator MostrarLegendaCoroutine(string texto)
    {
        legendaTMP.text = texto;
        canvasGroup.alpha = 0;
        canvasGroup.gameObject.SetActive(true);

        float duracao = 0.5f;
        float tempo = 0;

        // Fade-in
        while (tempo < duracao)
        {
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
            canvasGroup.alpha = Mathf.Lerp(1, 0, tempo / duracao);
            tempo += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0;
        canvasGroup.gameObject.SetActive(false);
        legendaTMP.text = "";
    }
}
