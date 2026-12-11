using UnityEngine;
using System.Collections;

public class LockController : MonoBehaviour
{
    public string requiredKey;
    public GameObject fallingObject;
    public AudioClip unlockSound;
    public float fallSpeed = 3f;

    private bool isUnlocked = false;
    private AudioSource audioSource;
    private Collider2D lockCollider2D;
    private Collider lockCollider3D;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        lockCollider2D = GetComponent<Collider2D>();
        lockCollider3D = GetComponent<Collider>();
    }

    private void OnMouseDown()
    {
        if (isUnlocked) return;

        string selectedItem = InventoryController.Instance.GetSelectedItem();
        if (string.IsNullOrEmpty(selectedItem)) return;

        if (selectedItem == requiredKey)
        {
            MessageUntrigger messageUntrigger = GetComponent<MessageUntrigger>();
            if (messageUntrigger != null) messageUntrigger.OnMouseDown();

            InventoryController.Instance.RemoveSelectedItem();
            StartCoroutine(UnlockLock());
        }
    }

    private IEnumerator UnlockLock()
    {
        isUnlocked = true;

        // Desativa colisores
        if (lockCollider2D != null) lockCollider2D.enabled = false;
        if (lockCollider3D != null) lockCollider3D.enabled = false;

        // Torna o objeto invisível (alfa 0)
        SetAlpha(0f);

        // Toca som (se existir)
        if (unlockSound != null)
        {
            audioSource.PlayOneShot(unlockSound);
            yield return new WaitForSeconds(unlockSound.length);
        }

        // Ativa e faz cair o fallingObject
        if (fallingObject != null)
        {
            fallingObject.SetActive(true);

            Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();
            if (rb == null) rb = fallingObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = fallSpeed;

            yield return new WaitForSeconds(1.5f);

            fallingObject.SetActive(false);
        }

        // Desativa o cadeado (este objeto)
        gameObject.SetActive(false);
    }

    private void SetAlpha(float alpha)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color color = sr.color;
            color.a = alpha;
            sr.color = color;
        }
    }
}
