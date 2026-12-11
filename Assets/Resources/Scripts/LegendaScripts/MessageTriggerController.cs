using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MessageTriggerController : MonoBehaviour
{
    public static MessageTriggerController Instance;

    public List<GameObject> triggerObjects; // Objetos com MessageTrigger
    public TextMeshProUGUI legendaTMP; // Só o componente TMP (no objeto Legenda)

    [TextArea]
    public string textoInicial = "Use as setas para mover a sua visão."; // Legenda que aparece ao iniciar
    public bool mostrarLegendaInicial = true;

    private GameObject legendaObj;
    private CanvasGroup canvasGroup;
    private Coroutine messageCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (legendaTMP == null)
        {
            Debug.LogWarning("LegendaTMP não está atribuída!");
            return;
        }

        legendaObj = legendaTMP.gameObject;
        canvasGroup = legendaObj.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = legendaObj.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 0;
        legendaObj.SetActive(false);

        if (mostrarLegendaInicial)
            MostrarLegenda(textoInicial);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(mousePos);

            if (hit != null && triggerObjects.Contains(hit.gameObject))
            {
                MessageTrigger trigger = hit.GetComponent<MessageTrigger>();
                if (trigger != null)
                {
                    MostrarLegenda(trigger.GetTextoTraduzido());
                }
            }
        }
    }

    private void MostrarLegenda(string text)
    {
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(MostrarLegendaCoroutine(text));
    }

    private IEnumerator MostrarLegendaCoroutine(string text)
    {
        if (canvasGroup == null || legendaTMP == null || legendaObj == null)
            yield break;

        legendaTMP.text = text;
        legendaObj.SetActive(true);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        float duration = 0.5f;
        float elapsed = 0;
        while (elapsed < duration)
        {
            if (canvasGroup == null) yield break;
            canvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (canvasGroup != null) canvasGroup.alpha = 1;

        yield return new WaitForSeconds(2f);

        elapsed = 0;
        while (elapsed < duration)
        {
            if (canvasGroup == null) yield break;
            canvasGroup.alpha = Mathf.Lerp(1, 0, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (legendaObj != null) legendaObj.SetActive(false);
        if (legendaTMP != null) legendaTMP.text = "";
    }

    public void TriggerMensagemExterna(string texto)
    {
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(MostrarLegendaCoroutine(texto));
    }
}
