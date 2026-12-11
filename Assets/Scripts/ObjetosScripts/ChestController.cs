using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ChestController : MonoBehaviour
{
    public GameObject lock1, lock2, tool, openChest, paper;
    public AudioClip openSound;
    private AudioSource audioSource;
    private bool isOpening = false;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        if (tool != null) tool.SetActive(false);
        if (openChest != null) openChest.SetActive(false);
    }

    private void OnMouseDown()
    {
        if (isOpening || (lock1.activeSelf || lock2.activeSelf)) return;
        isOpening = true;
        StartCoroutine(OpenChest());
    }

    public IEnumerator OpenChest()
    {
        if (openSound != null) audioSource.PlayOneShot(openSound);

        // Tornar imagem invisível
        Image img = GetComponent<Image>();
        if (img != null)
        {
            Color c = img.color;
            c.a = 0f;
            img.color = c;
        }

        if (openChest != null) openChest.SetActive(true);
        if (tool != null) tool.SetActive(true);
        if (paper != null) paper.SetActive(true);

        yield return new WaitForSeconds(openSound.length);

        // Desativar este objeto após tudo estar feito
        gameObject.SetActive(false);
    }
}
