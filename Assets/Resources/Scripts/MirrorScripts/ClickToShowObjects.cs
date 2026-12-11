using UnityEngine;

public class ClickToShowObjects : MonoBehaviour
{
    public GameObject[] objectsToShow; // Array de objetos a ativar

    void Start()
    {
        // Certifica-te de que os objetos começam desativados
        foreach (GameObject obj in objectsToShow)
        {
            if (obj != null)
                obj.SetActive(false);
        }
    }

    void OnMouseDown()
    {
        foreach (GameObject obj in objectsToShow)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

}
