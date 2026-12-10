using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Este script gere a exibição de legendas temporárias na UI quando o jogador clica em certos objetos.
// Também pode ser chamado externamente por outros scripts para mostrar mensagens personalizadas.
public class MessageTriggerController : MonoBehaviour
{
    // Instância única para acesso global
    public static MessageTriggerController Instance;

    // Lista de objetos que vão ativar mensagens ao serem clicados
    public List<GameObject> triggerObjects;

    // Referência ao componente de texto (TextMeshProUGUI) onde a legenda será mostrada
    public TextMeshProUGUI legendaTMP;

    // Texto exibido ao iniciar o jogo (opcional)
    [TextArea]
    public string textoInicial = "Use as setas para mover a sua visão.";

    // Se verdadeiro, mostra a legenda inicial ao iniciar o jogo
    public bool mostrarLegendaInicial = true;

    // Internos
    private GameObject legendaObj;         // GameObject onde o TMP está (útil para ativar/desativar)
    private CanvasGroup canvasGroup;       // Para fazer fade in/out da legenda
    private Coroutine messageCoroutine;    // Para controlar se já está a correr uma animação de legenda

    private void Awake()
    {
        // Garante que só existe uma instância (singleton)
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Garante que o componente de texto foi atribuído no Inspector
        if (legendaTMP == null)
        {
            Debug.LogWarning("LegendaTMP não está atribuída!");
            return;
        }

        legendaObj = legendaTMP.gameObject;

        // Tenta obter o CanvasGroup (usado para o fade)
        canvasGroup = legendaObj.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = legendaObj.AddComponent<CanvasGroup>();

        // Começa com a legenda escondida
        canvasGroup.alpha = 0;
        legendaObj.SetActive(false);

        // Se estiver ativado no Inspector, mostra a legenda inicial ao arrancar
        if (mostrarLegendaInicial)
            MostrarLegenda(textoInicial);
    }

    private void Update()
    {
        // Verifica se o jogador clicou com o botão esquerdo do rato
        if (Input.GetMouseButtonDown(0))
        {
            // Converte a posição do rato para coordenadas do mundo 2D
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // Verifica se clicou nalgum objeto com colisor 2D
            Collider2D hit = Physics2D.OverlapPoint(mousePos);

            // Se o objeto clicado estiver na lista de objetos com mensagem
            if (hit != null && triggerObjects.Contains(hit.gameObject))
            {
                // Tenta obter o script MessageTrigger no objeto clicado
                MessageTrigger trigger = hit.GetComponent<MessageTrigger>();

                // Se existir, obtém o texto traduzido e mostra-o
                if (trigger != null)
                {
                    MostrarLegenda(trigger.GetTextoTraduzido());
                }
            }
        }
    }

    // Inicia a exibição da legenda com o texto recebido
    private void MostrarLegenda(string text)
    {
        // Se já houver uma animação de legenda a correr, interrompe-a
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        // Inicia nova animação com o novo texto
        messageCoroutine = StartCoroutine(MostrarLegendaCoroutine(text));
    }

    // Corrotina que faz fade in, espera e depois fade out da legenda
    private IEnumerator MostrarLegendaCoroutine(string text)
    {
        if (canvasGroup == null || legendaTMP == null || legendaObj == null)
            yield break;

        // Aplica o texto e ativa a legenda
        legendaTMP.text = text;
        legendaObj.SetActive(true);
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        // Fade in
        float duration = 0.5f;
        float elapsed = 0;
        while (elapsed < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(0, 1, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1;

        // Espera 2 segundos com o texto visível
        yield return new WaitForSeconds(2f);

        // Fade out
        elapsed = 0;
        while (elapsed < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(1, 0, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Desativa visualmente a legenda
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        legendaObj.SetActive(false);
        legendaTMP.text = "";
    }

    // Método público para mostrar mensagens a partir de outros scripts
    // Ex: InventoryController mostra "Obtido: ChaveMisteriosa"
    public void TriggerMensagemExterna(string texto)
    {
        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);

        messageCoroutine = StartCoroutine(MostrarLegendaCoroutine(texto));
    }
}
