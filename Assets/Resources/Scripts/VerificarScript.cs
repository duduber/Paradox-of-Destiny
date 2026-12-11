using UnityEngine;

public class VerificarScript : MonoBehaviour
{
    void Start()
    {
        if (FindObjectOfType<ItemPicker>() != null)
        {
            Debug.Log("Encontrado um GameObject com o script!");
        }
        else
        {
            Debug.Log("Nenhum GameObject com o script.");
        }
    }
}
