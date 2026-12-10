using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Este script controla uma sequência de eventos visuais, sonoros e lógicos
// que ocorre quando o jogador clica num espelho com o item correto selecionado.
public class SequenceController : MonoBehaviour
{
    public string requiredItem; // Nome do item necessário para ativar a sequência
    public GameObject objetoParaClicar; // Objeto que o jogador precisa de clicar (ex: espelho)
    public GameObject objetoPiscar; // Objeto que pisca entre transições
    public GameObject Mirror; // Objeto que aparece brevemente durante a sequência

    public List<GameObject> buttonsToDisable; // Botões a desativar durante a sequência

    public GameObject imageDisplay2, imageDisplay3, imageDisplay4; // Outros ImageDisplays envolvidos

    public List<GameObject> objectsToDeactivate; // Objetos que são escondidos temporariamente

    public GameObject objectToActivateTemporario1, objectToActivateTemporario2;
    public GameObject objectToActivateTemporario3, objectToActivateTemporario4;

    public List<GameObject> objectsToActivateDefinitivo; // Objetos que ficam ativados no final da sequência

    private AudioSource audioSource; // Fonte de áudio para tocar som da sequência
    public AudioClip sequenceMusic; // Música ou som a tocar durante a sequência

    private bool sequenceStarted = false; // Evita que a sequência seja ativada mais do que uma vez
    private GameObject espelhoClicado; // Referência ao objeto clicado

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        Debug.Log("[SequenceController] Iniciado.");
    }

    private void Update()
    {
        if (sequenceStarted) return; // Ignora interações se já estiver a decorrer

        // Detecta clique do rato
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("[SequenceController] Clique detetado.");

            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Debug.Log("[SequenceController] Raycast 2D atingiu: " + hit.collider.gameObject.name);

                // Verifica se clicou no objeto correto
                if (hit.collider.gameObject == objetoParaClicar)
                {
                    Debug.Log("[SequenceController] Clicou no objeto correto!");

                    // Obtém o item atualmente selecionado no inventário
                    string selectedItem = InventoryController.Instance.GetSelectedItem();
                    Debug.Log("[SequenceController] Item selecionado: " + selectedItem);

                    if (selectedItem == requiredItem)
                    {
                        Debug.Log("[SequenceController] Item correto! A iniciar sequência...");

                        espelhoClicado = hit.collider.gameObject;

                        // Aciona MessageUntrigger se existir (pode mostrar mensagens ou aplicar efeitos)
                        MessageUntrigger msg = espelhoClicado.GetComponent<MessageUntrigger>();
                        if (msg != null)
                        {
                            Debug.Log("[SequenceController] Ativou MessageUntrigger.");
                            msg.OnMouseDown();
                        }

                        // Remove o item do inventário e inicia a sequência
                        InventoryController.Instance.RemoveSelectedItem();
                        StartCoroutine(ExecuteSequence());
                    }
                    else
                    {
                        Debug.LogWarning("[SequenceController] Item errado.");
                    }
                }
                else
                {
                    Debug.Log("[SequenceController] Clicou num objeto diferente: " + hit.collider.gameObject.name);
                }
            }
            else
            {
                Debug.Log("[SequenceController] Raycast 2D não atingiu nada.");
            }
        }
    }

    // Corrotina principal que executa toda a sequência de forma ordenada
    private IEnumerator ExecuteSequence()
    {
        Debug.Log("[SequenceController] Sequência iniciada.");
        sequenceStarted = true;

        yield return StartCoroutine(PiscarObjeto()); // Efeito inicial de piscar

        // Desativa os botões temporariamente
        foreach (GameObject btn in buttonsToDisable)
            btn.SetActive(false);

        // Mostra o espelho brevemente
        Mirror.SetActive(true);
        yield return new WaitForSeconds(1f);
        Mirror.SetActive(false);
        yield return StartCoroutine(PiscarObjeto());

        // Ativa displays 2 e 3
        imageDisplay2.SetActive(true);
        imageDisplay3.SetActive(true);
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PiscarObjeto());

        // Desativa display 4
        imageDisplay4.SetActive(false);
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PiscarObjeto());

        // Desativa display 3
        imageDisplay3.SetActive(false);
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PiscarObjeto());

        // Desativa objetos temporários
        foreach (GameObject obj in objectsToDeactivate)
            obj.SetActive(false);

        // Toca música da sequência, se definida
        if (sequenceMusic != null)
        {
            audioSource.clip = sequenceMusic;
            audioSource.Play();
            Debug.Log("[SequenceController] Música tocada.");
        }

        // Ativa objetos temporariamente, um de cada vez
        yield return StartCoroutine(AtivarTemporario(objectToActivateTemporario1));
        yield return StartCoroutine(AtivarTemporario(objectToActivateTemporario2));
        yield return StartCoroutine(AtivarTemporario(objectToActivateTemporario3));
        yield return StartCoroutine(AtivarTemporario(objectToActivateTemporario4));

        // Reativa os objetos que estavam escondidos
        foreach (GameObject obj in objectsToDeactivate)
            obj.SetActive(true);

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PiscarObjeto());

        // Reativa display 3
        imageDisplay3.SetActive(true);

        // Esconde os objetos de novo
        foreach (GameObject obj in objectsToDeactivate)
            obj.SetActive(false);

        // Ativa objetos que ficam permanentemente visíveis no final da sequência
        foreach (GameObject obj in objectsToActivateDefinitivo)
            obj.SetActive(true);

        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(PiscarObjeto());

        // Define o estado final dos ImageDisplays
        imageDisplay4.SetActive(true);
        imageDisplay2.SetActive(false);
        imageDisplay3.SetActive(false);

        yield return new WaitForSeconds(1f);

        // Restaura os botões desativados
        foreach (GameObject btn in buttonsToDisable)
            btn.SetActive(true);

        sequenceStarted = false;
        Debug.Log("[SequenceController] Sequência terminada.");
    }

    // Pisca o objeto ligado ao feedback visual (ex: tela branca rápida ou flash)
    private IEnumerator PiscarObjeto()
    {
        objetoPiscar.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        objetoPiscar.SetActive(false);
    }

    // Ativa um objeto por 1 segundo, depois desativa
    private IEnumerator AtivarTemporario(GameObject obj)
    {
        obj.SetActive(true);
        yield return new WaitForSeconds(1f);
        obj.SetActive(false);
    }
}
