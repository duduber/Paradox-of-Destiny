using UnityEngine;
using UnityEngine.UI;

public class WardrobeController : MonoBehaviour
{
    public string requiredItem;
    public GameObject closedWardrobe, openWardrobe, clothing;
    public AudioClip openSound;
    private bool isOpened = false;
    private AudioSource audioSource;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (openWardrobe != null) openWardrobe.SetActive(false);
        if (clothing != null) clothing.SetActive(false);
    }

    private void OnMouseDown()
    {
        if (isOpened) return;
        string selectedItem = InventoryController.Instance.GetSelectedItem();

        if (selectedItem == requiredItem)
        {
            // Primeiro, força o MessageUntrigger a rodar!
            MessageUntrigger messageUntrigger = GetComponent<MessageUntrigger>();
            if (messageUntrigger != null)
            {
                messageUntrigger.OnMouseDown(); // Agora pode ser chamado!
            }

            // Agora sim, remove o item e abre o armário
            InventoryController.Instance.RemoveSelectedItem();
            OpenWardrobe();
        }
    }

    private void OpenWardrobe()
    {
        isOpened = true;

        if (openSound != null) audioSource.PlayOneShot(openSound);

        if (openWardrobe != null) openWardrobe.SetActive(true);
        if (clothing != null) clothing.SetActive(true);

        if (closedWardrobe != null) closedWardrobe.SetActive(false); // ← MELHOR para o sistema de save
    }


}
