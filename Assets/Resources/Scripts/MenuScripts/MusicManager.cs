using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;
    public AudioSource musicSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Restaura o estado da música ao iniciar
        if (PreferencesManager.Instance != null)
            RestaurarEstadoDaMusica();
        else
            Debug.LogWarning("PreferencesManager não está carregado antes do MusicManager.");
    }

    public void ToggleMusic()
    {
        bool novaState = !IsMusicOn();
        musicSource.mute = !novaState;

        // Grava no PreferencesManager
        if (PreferencesManager.Instance != null)
        {
            PreferencesManager.Instance.preferences.musicaLigada = novaState;
            PreferencesManager.Instance.SavePreferences();
        }
        else
        {
            Debug.LogWarning("PreferencesManager não encontrado ao tentar salvar o estado da música.");
        }
    }

    public bool IsMusicOn()
    {
        return !musicSource.mute;
    }

    public void RestaurarEstadoDaMusica()
    {
        if (PreferencesManager.Instance != null)
        {
            bool ligada = PreferencesManager.Instance.preferences.musicaLigada;
            musicSource.mute = !ligada;
        }
        else
        {
            Debug.LogWarning("PreferencesManager.Instance está null ao tentar restaurar música.");
        }
    }
}
