using UnityEngine;

// Este script guarda o progresso e preferências automaticamente quando o jogador sai do jogo
public class SaveOnQuit : MonoBehaviour
{
    // Este método é chamado automaticamente quando o jogo é encerrado (fechado)
    private void OnApplicationQuit()
    {
        // Verifica se o sistema de save está disponível
        if (SaveManager.Instance != null)
        {
            // Procura todos os objetos com a tag "ImageDisplay" (usado para saber qual display estava visível)
            foreach (var display in GameObject.FindGameObjectsWithTag("ImageDisplay"))
            {
                // Se o display estiver ativo, guarda o nome dele como o último ativo no save
                if (display != null && display.activeSelf)
                {
                    SaveManager.Instance.currentSave.ultimoImageDisplayAtivo = display.name;
                    break; // Para depois de encontrar o primeiro ativo
                }
            }

            // Se o sistema de preferências estiver disponível
            if (PreferencesManager.Instance != null)
            {
                // Atualiza o idioma guardado com o idioma atualmente selecionado
                if (LanguageManager.Instance != null)
                    PreferencesManager.Instance.preferences.idioma = LanguageManager.Instance.ObterSiglaIdioma();

                // Atualiza o estado da música (ligada ou não)
                if (MusicManager.Instance != null)
                    PreferencesManager.Instance.preferences.musicaLigada = MusicManager.Instance.IsMusicOn();

                // Guarda as preferências no ficheiro
                PreferencesManager.Instance.SavePreferences();
            }

            // Por fim, guarda o progresso do jogo (estado dos objetos, itens, etc.)
            SaveManager.Instance.SaveGame();
        }
    }
}
