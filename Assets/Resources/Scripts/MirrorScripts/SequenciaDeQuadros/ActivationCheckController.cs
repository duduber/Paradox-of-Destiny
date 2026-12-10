using System.Collections;
using UnityEngine;

//Faz aparecer a coroa no final da sequência de ativação de quadros 
public class ActivationCheckController : MonoBehaviour
{
    public GameObject[] objectsToCheck; // Lista dos 4 objetos que devem estar ativados
    public GameObject imageBlink;
    public GameObject[] objectsToDeactivate;
    public GameObject ObjectToActivateDeactivate1;
    public GameObject ObjectToActivateDeactivate2;
    public GameObject ObjectToActivateDeactivate3;
    public GameObject ObjectToActivateDeactivate4;
    public GameObject[] objectsToActivateDafenitivo;
    public AudioClip sequenceSound;

    public GameObject[] buttonsToDisable;

    private AudioSource audioSource;
    private bool sequenceTriggered = false;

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
            if (obj == null || !obj.activeInHierarchy)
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
        // desativar os botões
        foreach (GameObject btn in buttonsToDisable)
            btn.SetActive(false);

        yield return new WaitForSeconds(0.5f);

        // ativar o objeto de piscar durante 0.05 segundos
        imageBlink.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        imageBlink.SetActive(false);

        // desativar os objetos to deactivate
        foreach (GameObject obj in objectsToDeactivate)
            obj.SetActive(false);

        // tocar a música
        if (sequenceSound != null)
        {
            audioSource.clip = sequenceSound;
            audioSource.Play();
        }

        // ativar objetos temporários 1 a 4 por 1 segundo cada e desativar
        ObjectToActivateDeactivate1.SetActive(true);
        yield return new WaitForSeconds(1f);
        ObjectToActivateDeactivate1.SetActive(false);

        ObjectToActivateDeactivate2.SetActive(true);
        yield return new WaitForSeconds(1f);
        ObjectToActivateDeactivate2.SetActive(false);

        ObjectToActivateDeactivate3.SetActive(true);
        yield return new WaitForSeconds(1f);
        ObjectToActivateDeactivate3.SetActive(false);

        ObjectToActivateDeactivate4.SetActive(true);
        yield return new WaitForSeconds(1f);
        ObjectToActivateDeactivate4.SetActive(false);

        // desativar o objeto de piscar
        imageBlink.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        imageBlink.SetActive(false);

        // ativar os objects to activate definitivos
        foreach (GameObject defObj in objectsToActivateDafenitivo)
            defObj.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        // ativar os botões
        foreach (GameObject btn in buttonsToDisable)
            btn.SetActive(true);
    }

}
