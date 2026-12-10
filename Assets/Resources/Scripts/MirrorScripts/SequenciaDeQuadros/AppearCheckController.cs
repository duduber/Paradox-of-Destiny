using System.Collections;
using UnityEngine;

//Sequencia de quadros 2 e 3
public class AppearCheckController : MonoBehaviour, ISaveable
{
    public GameObject[] objectsToCheck;
    public GameObject imageBlink;
    public GameObject[] objectsToAppearPermanent;
    public GameObject objectsToAppearTemporary;

    private bool sequenceTriggered = false;

    private void Start()
    {
        // Se a sequência já foi feita, não faz nada
        if (sequenceTriggered)
        {
            // Ativa os objetos permanentes caso o jogo esteja a continuar do ponto depois da sequência
            foreach (GameObject obj in objectsToAppearPermanent)
            {
                if (obj != null)
                    obj.SetActive(true);
            }

            if (objectsToAppearTemporary != null)
                objectsToAppearTemporary.SetActive(false); // Garante que o temporário não aparece no load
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
        // esperar 0.5s para evitar conflitos com o save
        yield return new WaitForSeconds(0.5f);

        // Ativar o objeto de piscar durante 0.05 segundos
        if (imageBlink != null)
        {
            imageBlink.SetActive(true);
            yield return new WaitForSeconds(0.05f);
            imageBlink.SetActive(false);
        }

        // Ativar o objeto temporário
        if (objectsToAppearTemporary != null)
            objectsToAppearTemporary.SetActive(true);

        // Ativar os objetos permanentes
        foreach (GameObject obj in objectsToAppearPermanent)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        // Esperar 1 segundo com o temporário ativo
        yield return new WaitForSeconds(1f);

        // Desativar o temporário novamente
        if (objectsToAppearTemporary != null)
            objectsToAppearTemporary.SetActive(false);

        // Ativar o objeto de piscar durante 0.05 segundos novamente
        if (imageBlink != null)
        {
            imageBlink.SetActive(true);
            yield return new WaitForSeconds(0.05f);
            imageBlink.SetActive(false);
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
