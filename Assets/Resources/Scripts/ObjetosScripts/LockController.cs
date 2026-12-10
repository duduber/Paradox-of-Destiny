using UnityEngine;
using System.Collections;

// Este script representa um cadeado interativo que só pode ser desbloqueado com um item específico (uma chave).
// Ao ser desbloqueado, pode ativar um objeto (como uma porta ou armadilha) que "cai" ou desaparece da cena.
public class LockController : MonoBehaviour
{
    public string requiredKey;               // Nome do item necessário para desbloquear o cadeado
    public GameObject fallingObject;         // Objeto que será ativado e deixado cair após desbloqueio
    public AudioClip unlockSound;            // Som a tocar ao desbloquear
    public float fallSpeed = 3f;             // Velocidade da queda do objeto

    private bool isUnlocked = false;         // Garante que o cadeado só pode ser desbloqueado uma vez
    private AudioSource audioSource;         // Componente para tocar som
    private Collider2D lockCollider2D;       // Colisor 2D do cadeado (se existir)
    private Collider lockCollider3D;         // Colisor 3D do cadeado (se for usado)
    private SpriteRenderer spriteRenderer;   // Componente visual (imagem do cadeado)

    // Inicializa os componentes necessários
    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        lockCollider2D = GetComponent<Collider2D>();
        lockCollider3D = GetComponent<Collider>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Método chamado quando o jogador clica no cadeado
    private void OnMouseDown()
    {
        if (isUnlocked) return; // Ignora se já estiver desbloqueado

        string selectedItem = InventoryController.Instance.GetSelectedItem();
        if (string.IsNullOrEmpty(selectedItem)) return; // Nenhum item selecionado

        // Se o item selecionado for a chave correta
        if (selectedItem == requiredKey)
        {
            // Aciona o MessageUntrigger, se existir (opcional, para mostrar mensagens)
            MessageUntrigger messageUntrigger = GetComponent<MessageUntrigger>();
            if (messageUntrigger != null)
                messageUntrigger.OnMouseDown();

            // Remove a chave do inventário
            InventoryController.Instance.RemoveSelectedItem();

            // Inicia a sequência de desbloqueio
            StartCoroutine(UnlockLock());
        }
    }

    // Sequência de desbloqueio (efeitos visuais, som, queda de objeto, etc.)
    private IEnumerator UnlockLock()
    {
        isUnlocked = true;

        // Desativa os colisores para que o cadeado não interfira mais
        if (lockCollider2D != null) lockCollider2D.enabled = false;
        if (lockCollider3D != null) lockCollider3D.enabled = false;

        // Esconde o sprite do cadeado
        if (spriteRenderer != null) spriteRenderer.enabled = false;

        // Toca som de desbloqueio, se definido
        if (unlockSound != null)
        {
            audioSource.PlayOneShot(unlockSound);
            yield return new WaitForSeconds(unlockSound.length);
        }

        // Se houver um objeto para cair (por exemplo uma chave, alçapão, ou parede)
        if (fallingObject != null)
        {
            fallingObject.SetActive(true);

            // Garante que o objeto tem Rigidbody2D para cair com gravidade
            Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();
            if (rb == null)
                rb = fallingObject.AddComponent<Rigidbody2D>();

            rb.gravityScale = fallSpeed; // Define a velocidade da queda

            yield return new WaitForSeconds(3f); // Espera tempo suficiente para ele "cair"

            // Desativa o objeto após a queda (opcional)
            fallingObject.SetActive(false);
        }

        // Desativa o GameObject do cadeado após tudo terminar
        gameObject.SetActive(false);
    }
}
