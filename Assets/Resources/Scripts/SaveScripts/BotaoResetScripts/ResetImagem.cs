using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

// Este script serve para reiniciar o jogo quando o jogador clica numa imagem interativa (por exemplo, um botão visual na cena).
// Apaga o save.json, destrói os singletons (como SaveManager e PreferencesManager) e recarrega a cena "Jogo".
public class ResetImagem : MonoBehaviour
{
    // Caminho completo para o ficheiro de save
    private string caminhoDoSave;

    // Quando o objeto é ativado, define o caminho do save.json
    void Start()
    {
        caminhoDoSave = Path.Combine(Application.persistentDataPath, "save.json");
    }

    // Este método é chamado automaticamente quando o jogador clica com o rato neste objeto (OnMouseDown)
    void OnMouseDown()
    {
        // Apaga o ficheiro save.json, se existir
        if (File.Exists(caminhoDoSave))
        {
            File.Delete(caminhoDoSave);
            Debug.Log("Ficheiro save.json apagado.");
        }

        // Garante que os objetos que são singleton e persistem entre cenas são destruídos,
        // para não carregarem dados antigos depois do reset
        DestruirSingletons();

        // Recarrega a cena "Jogo" do zero (modo single, limpa tudo)
        SceneManager.LoadScene("Jogo");
    }

    // Método auxiliar que destrói manualmente os singletons que foram marcados como DontDestroyOnLoad
    void DestruirSingletons()
    {
        // Destroi o PreferencesManager se estiver presente na cena
        if (PreferencesManager.Instance != null)
        {
            Destroy(PreferencesManager.Instance.gameObject);
            PreferencesManager.Instance = null;
        }

        // Destroi o SaveBootstrap, se estiver presente (responsável por restaurar o estado após o load)
        var bootstrap = FindAnyObjectByType<SaveBootstrap>();
        if (bootstrap != null)
        {
            Destroy(bootstrap.gameObject);
        }

        // Destroi o SaveManager, se estiver presente (responsável por gerir o sistema de save/load)
        var saveManager = FindAnyObjectByType<SaveManager>();
        if (saveManager != null)
        {
            Destroy(saveManager.gameObject);
        }

        // Podes adicionar aqui outros singletons, se o teu jogo tiver mais objetos que persistem entre cenas
    }
}
