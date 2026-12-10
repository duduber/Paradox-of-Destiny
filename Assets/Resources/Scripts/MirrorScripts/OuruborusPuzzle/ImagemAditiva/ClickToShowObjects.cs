using UnityEngine;

//Este é utilizado no espelho2 3 e no puzzle do ouruborus
public class ClickToShowObjects : MonoBehaviour
{
    public GameObject[] objectsToShow; // Array de objetos a ativar
    public GameObject[] Butoes;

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

        //desativar os butoes
        foreach (GameObject butao in Butoes)
        {
            if (butao != null)
                butao.SetActive(false);
        }
    }


}
