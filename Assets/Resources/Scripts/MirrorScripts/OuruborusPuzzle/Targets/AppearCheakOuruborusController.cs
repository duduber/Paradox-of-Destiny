using UnityEngine;

public class AppearCheckOuruborusController : MonoBehaviour, ISaveable
{
    public GameObject[] objectsToCheck; // lista para verificar
    public GameObject objectToAppear;   // único objeto a ativar

    private AudioSource audioSource;
    private bool sequenceTriggered = false;

    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        // Se a sequência já foi feita, ativa o objeto
        if (sequenceTriggered && objectToAppear != null)
        {
            objectToAppear.SetActive(true);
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

            if (objectToAppear != null)
                objectToAppear.SetActive(true);

            foreach (GameObject obj in objectsToCheck)
            {
                if (obj != null)
                    obj.SetActive(false);
            }

            if (audioSource != null && audioSource.clip != null)
                audioSource.Play();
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
