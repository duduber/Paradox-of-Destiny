using System.Collections;
using UnityEngine;

public class ActivationCheckController : MonoBehaviour
{
    public GameObject[] objectsToCheck; // Lista dos 4 objetos que devem estar ativados
    public GameObject imageBlink;
    public GameObject[] objectsToDeactivate;
    public GameObject[] objectsToActivateTemporario;
    public GameObject[] objectsToActivateDafenitivo;
    public AudioClip sequenceSound;

    private AudioSource audioSource;
    private bool sequenceTriggered = false;
    public GameObject[] objectsToDestroy;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        if (!sequenceTriggered)
        {
            CheckActivatedObjects();
        }
    }

    private void CheckActivatedObjects()
    {
        bool allActivated = true;

        foreach (GameObject obj in objectsToCheck)
        {
            if (obj == null || !obj.activeInHierarchy) // Se algum ainda não estiver ativo, não prossegue
            {
                allActivated = false;
                break;
            }
        }

        if (allActivated)
        {
            sequenceTriggered = true;
            StartCoroutine(ExecuteSequence());
        }
    }

    private IEnumerator ExecuteSequence()
    {
        // 1. Espera 1 segundo
        yield return new WaitForSeconds(1f);

        // 2. Ativar a imagem por 0.05s e depois desativar
        if (imageBlink != null)
        {
            imageBlink.SetActive(true);
            yield return new WaitForSeconds(0.15f);
            imageBlink.SetActive(false);
        }

        //ativar objetos definitivos
        foreach (GameObject obj in objectsToActivateDafenitivo)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        // 3. Tocar a música
        if (sequenceSound != null)
        {
            audioSource.clip = sequenceSound;
            audioSource.Play();
        }

        // 4. Ativar um objeto, esperar 1 segundo e desativar, um por um
        foreach (GameObject obj in objectsToActivateTemporario)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                yield return new WaitForSeconds(1.7f);
                obj.SetActive(false);
            }
        }

        // 5. Parar a música
        if (sequenceSound != null)
        {
            audioSource.Stop();
        }

        // 6. Desativar os objetos finais (em vez de destruir)
        foreach (GameObject obj in objectsToDestroy)
        {
            if (obj != null) obj.SetActive(false);
        }


    }
}
