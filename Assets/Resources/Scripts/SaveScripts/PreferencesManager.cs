using UnityEngine;
using System;
using System.IO;

// Esta classe guarda os dados das preferências (idioma e música)
[System.Serializable]
public class PreferencesData
{
    public string idioma = "PORTUGUESPT";   // Idioma padrão do jogo
    public bool musicaLigada = true;        // Se a música está ligada ou não
}

// Este script gere o sistema de preferências do jogador (como idioma e música)
public class PreferencesManager : MonoBehaviour
{
    public static PreferencesManager Instance;  // Acesso global ao manager
    public PreferencesData preferences = new(); // Instância atual com os dados carregados

    private string path; // Caminho onde o ficheiro será guardado

    // Chamado quando o objeto é criado (antes do Start)
    void Awake()
    {
        // Garante que só existe um PreferencesManager no jogo
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // ✅ Mantém este objeto ao mudar de cena

            // Define o caminho onde o ficheiro será guardado (pasta segura para escrita)
            path = Application.persistentDataPath + "/preferences.json";

            // Tenta carregar as preferências guardadas
            LoadPreferences();
        }
        else
        {
            // Se já houver outro, destrói este para evitar duplicados
            Destroy(gameObject);
        }
    }

    // Guarda as preferências no ficheiro JSON
    public void SavePreferences()
    {
        try
        {
            // Converte os dados para JSON (com formatação bonita)
            string json = JsonUtility.ToJson(preferences, true);

            // Escreve o conteúdo no ficheiro
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            // Mostra o erro na consola se algo correr mal
            Debug.LogError("Erro ao salvar as preferências: " + ex.Message);
        }
    }

    // Carrega as preferências do ficheiro JSON
    public void LoadPreferences()
    {
        // Verifica se o ficheiro existe
        if (File.Exists(path))
        {
            try
            {
                // Lê o conteúdo e converte de JSON para objeto
                preferences = JsonUtility.FromJson<PreferencesData>(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                // Se o ficheiro estiver corrompido, mostra erro e cria novo por segurança
                Debug.LogError("Erro ao carregar as preferências: " + ex.Message);
                preferences = new PreferencesData(); // valores padrão
                SavePreferences(); // cria novo ficheiro com valores padrão
            }
        }
        else
        {
            // Se o ficheiro não existir, cria com os valores padrão
            preferences = new PreferencesData();
            SavePreferences();
        }
    }
}
