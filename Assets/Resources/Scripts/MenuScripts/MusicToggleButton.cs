using UnityEngine;
using TMPro;



public class MusicToggleButton : MonoBehaviour
{
    public TMP_Text buttonText; // arrasta o Text do botão aqui no Inspector

    private void Start()
    {
        // Esperar 1 frame para garantir que o estado foi restaurado antes de ler
        StartCoroutine(AtualizarDepoisDeUmFrame());
    }

    private System.Collections.IEnumerator AtualizarDepoisDeUmFrame()
    {
        yield return null;
        Debug.Log("Estado da música no botão: " + MusicManager.Instance.IsMusicOn());
        UpdateText();
    }



    public void ToggleMusic()
    {
        MusicManager.Instance.ToggleMusic();
        UpdateText();
    }

    private void UpdateText()
    {
        bool ligada = MusicManager.Instance.IsMusicOn();
        string chave = ligada ? "MUSICA_LIGADA" : "MUSICA_DESLIGADA";
        buttonText.text = LanguageManager.Instance.Traduzir(chave);
    }


}
