using UnityEngine;
using UnityEngine.SceneManagement;

public class VerificarScript : MonoBehaviour
{
    void Start()
    {
        ItemPicker[] encontrados = FindObjectsOfType<ItemPicker>();

        if (encontrados.Length > 0)
        {
            Debug.Log($"Foram encontrados {encontrados.Length} GameObjects com o script.");

            foreach (var obj in encontrados)
            {
                string cena = obj.gameObject.scene.name;
                string nome = obj.gameObject.name;
                Debug.Log($"Objeto: {nome} | Cena: {cena}");
            }
        }
        else
        {
            Debug.Log("Nenhum GameObject com o script.");
        }
    }
}
