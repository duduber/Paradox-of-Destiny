using UnityEngine;

public class SaveOnQuit : MonoBehaviour
{
    private void OnApplicationQuit()
    {
        if (SaveManager.Instance != null)
        {
            foreach (var display in GameObject.FindGameObjectsWithTag("ImageDisplay"))
            {
                if (display != null && display.activeSelf)
                {
                    SaveManager.Instance.currentSave.ultimoImageDisplayAtivo = display.name;
                    break;
                }
            }

            if (PreferencesManager.Instance != null)
            {
                if (LanguageManager.Instance != null)
                    PreferencesManager.Instance.preferences.idioma = LanguageManager.Instance.ObterSiglaIdioma();

                if (MusicManager.Instance != null)
                    PreferencesManager.Instance.preferences.musicaLigada = MusicManager.Instance.IsMusicOn();

                PreferencesManager.Instance.SavePreferences();
            }

            SaveManager.Instance.SaveGame();
        }
    }
}
