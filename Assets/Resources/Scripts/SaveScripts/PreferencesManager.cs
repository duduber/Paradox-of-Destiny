using System.IO;
using UnityEngine;
using System;

[System.Serializable]
public class PreferencesData
{
    public string idioma = "PORTUGUESPT";
    public bool musicaLigada = true;
}

public class PreferencesManager : MonoBehaviour
{
    public static PreferencesManager Instance;
    public PreferencesData preferences = new();

    private string path;

    void Awake()
    {
        // Verifica se já existe uma instância do PreferencesManager
        if (Instance == null)
        {
            // Se não existir, cria uma nova instância
            Instance = this;
            //DontDestroyOnLoad(gameObject); // ⬅️ Mantém entre cenas
            path = Application.persistentDataPath + "/preferences.json";
            LoadPreferences();
        }
        else
        {
            // Se já existir, destrói a nova instância
            Destroy(gameObject);
        }
    }



    public void SavePreferences()
    {
        try
        {
            string json = JsonUtility.ToJson(preferences, true);
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            Debug.LogError("Erro ao salvar as preferências: " + ex.Message);
        }
    }

    public void LoadPreferences()
    {
        if (File.Exists(path))
        {
            try
            {
                preferences = JsonUtility.FromJson<PreferencesData>(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                Debug.LogError("Erro ao carregar as preferências: " + ex.Message);
                // Se ocorrer um erro ao carregar, use as preferências padrão
                preferences = new PreferencesData();
                SavePreferences();
            }
        }
        else
        {
            preferences = new PreferencesData();  // Se o arquivo não existir, inicialize com valores padrão
            SavePreferences();
        }
    }
}
