using System.Collections;
using UnityEngine;

public class SequenceController : MonoBehaviour
{
    public string requiredItem;
    public GameObject imageBlink;
    public GameObject[] objectsToDeactivate;
    public GameObject[] objectsToActivateTemporario;
    public GameObject[] objectsToActivateDefeitivo;
    public AudioClip sequenceSound;

    private AudioSource audioSource;
    private bool sequenceStarted = false;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void OnMouseDown()
    {
        if (sequenceStarted) return;

        string selectedItem = InventoryController.Instance.GetSelectedItem();
        if (selectedItem == requiredItem)
        {
            MessageUntrigger messageUntrigger = GetComponent<MessageUntrigger>();
            if (messageUntrigger != null)
            {
                messageUntrigger.OnMouseDown(); // Agora pode ser chamado!
            }

            InventoryController.Instance.RemoveSelectedItem();
            StartCoroutine(ExecuteSequence());
        }
    }

    private IEnumerator ExecuteSequence()
    {
        sequenceStarted = true;

        // 1. Ativar imagem piscante
        if (imageBlink != null)
        {
            imageBlink.SetActive(true);
            yield return new WaitForSeconds(0.15f);
            imageBlink.SetActive(false);
        }

        // 2. Desativar objetos em vez de destruí-los
        foreach (GameObject obj in objectsToDeactivate)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }


        // 3. Tocar som
        if (sequenceSound != null)
        {
            audioSource.PlayOneShot(sequenceSound);
        }

        // 4. Ativar objetos temporariamente
        foreach (GameObject obj in objectsToActivateTemporario)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                yield return new WaitForSeconds(1.7f);
                obj.SetActive(false);
            }
        }

        // 5. Ativar objetos definitivamente
        foreach (GameObject obj in objectsToActivateDefeitivo)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

    }
}
