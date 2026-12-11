using UnityEngine;
using TMPro;  // Necessário para TextMeshPro

public class SoundController : MonoBehaviour
{
    public AudioSource musicSource;  // Ligado ao MusicManager
    public TMP_Text buttonText;      // Referência ao texto do botão
    private bool isMuted;            // Estado do som

    void Start()
    {
        // Carregar o estado do som guardado (0 = som ligado, 1 = som desligado)
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        UpdateSoundState();
    }

    public void ToggleSound()
    {
        // Alternar estado do som
        isMuted = !isMuted;

        // Guardar o estado atual
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();

        // Atualizar som e texto
        UpdateSoundState();
    }

    private void UpdateSoundState()
    {
        // Aplicar o estado do som
        AudioListener.pause = isMuted;

        if (musicSource != null)
        {
            if (isMuted)
            {
                musicSource.Pause();  // Pausar a música quando está mudo
            }
            else
            {
                if (!musicSource.isPlaying)  // Garantir que a música retoma se não estiver a tocar
                {
                    musicSource.Play();
                }
            }
        }
        else
        {
            Debug.LogWarning("musicSource não está atribuído.");
        }

        if (buttonText != null)
        {
            // Atualizar o texto do botão
            buttonText.text = isMuted ? "Som: OFF" : "Som: ON";
        }
        else
        {
            Debug.LogWarning("buttonText não está atribuído.");
        }
    }
}
