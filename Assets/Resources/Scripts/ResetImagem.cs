using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class ResetImagem : MonoBehaviour
{
    private string caminhoDoSave;

    void Start()
    {
        caminhoDoSave = Path.Combine(Application.persistentDataPath, "save.json");
    }

    void OnMouseDown()
    {
        // Apaga o ficheiro save.json
        if (File.Exists(caminhoDoSave))
        {
            File.Delete(caminhoDoSave);
            Debug.Log("Ficheiro save.json apagado.");
        }

        // Garante que objetos como PreferencesManager e SaveBootstrap são destruídos
        DestruirSingletons();

        // Recarrega a cena "Jogo" limpa
        SceneManager.LoadScene("Jogo");
    }

    void DestruirSingletons()
    {
        // Destroi o PreferencesManager se estiver presente
        if (PreferencesManager.Instance != null)
        {
            Destroy(PreferencesManager.Instance.gameObject);
            PreferencesManager.Instance = null;
        }

        // Faz o mesmo para outros singletons se necessário
        var bootstrap = FindAnyObjectByType<SaveBootstrap>();
        if (bootstrap != null)
        {
            Destroy(bootstrap.gameObject);
        }

        var saveManager = FindAnyObjectByType<SaveManager>();
        if (saveManager != null)
        {
            Destroy(saveManager.gameObject);
        }
    }
}
