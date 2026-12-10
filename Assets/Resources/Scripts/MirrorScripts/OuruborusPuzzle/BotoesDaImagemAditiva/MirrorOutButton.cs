using UnityEngine;
using UnityEngine.UI;

public class MirrorOutButton : MonoBehaviour
{
    public Button MirrorOut; // O botão
    public GameObject[] objectsToDisable; // Lista de objetos a desativar
    public GameObject[] objectsToEnable; // Lista de objetos a ativar

    void Start()
    {
        if (MirrorOut != null)
        {
            MirrorOut.onClick.AddListener(DisableObjects); // Adiciona o evento ao botão
            MirrorOut.onClick.AddListener(EnableObjects); // Adiciona o evento ao botão
        }
    }

    void DisableObjects()
    {
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    public void EnableObjects()
    {
        foreach (GameObject obj in objectsToEnable)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }
    }

}
