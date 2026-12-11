using System.Collections;
using UnityEngine;

public class AppearCheckController : MonoBehaviour, ISaveable
{
    public GameObject[] objectsToCheck;
    public GameObject imageBlink;
    public GameObject[] objectsToAppearPermanent;
    public GameObject[] objectsToAppearTemporary;
    public AudioClip sequenceSound;

    private AudioSource audioSource;
    private bool sequenceTriggered = false;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        // Se a sequência já foi feita, não faz nada
        if (sequenceTriggered)
        {
            // Ativa os objetos permanentes caso o jogo esteja a continuar do ponto depois da sequência
            foreach (GameObject obj in objectsToAppearPermanent)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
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
        yield return new WaitForSeconds(1f);

        if (imageBlink != null)
        {
            imageBlink.SetActive(true);
            yield return new WaitForSeconds(0.15f);
            imageBlink.SetActive(false);
        }

        if (sequenceSound != null)
        {
            audioSource.clip = sequenceSound;
            audioSource.Play();
        }

        foreach (GameObject obj in objectsToAppearPermanent)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        foreach (GameObject obj in objectsToAppearTemporary)
        {
            if (obj != null)
            {
                obj.SetActive(true);
                yield return new WaitForSeconds(1.7f);
                obj.SetActive(false);
            }
        }
    }

    // === SISTEMA DE SAVE ===

    public object CaptureState()
    {
        return new BoolWrapper { value = sequenceTriggered };
    }


    public void RestoreState(object state)
    {
        sequenceTriggered = JsonUtility.FromJson<BoolWrapper>(state.ToString()).value;

    }

    [System.Serializable]
    public class BoolWrapper
    {
        public bool value;
    }
    

}
