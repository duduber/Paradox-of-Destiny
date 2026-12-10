using TMPro;
using UnityEngine;

public class IdiomaLabel : MonoBehaviour
{
    public TextMeshProUGUI textoIdioma;

    private void Start()
    {
        AtualizarTexto();
    }

    public void AtualizarTexto()
    {
        if (textoIdioma == null) return;

        switch (LanguageManager.Instance.idiomaAtual)
        {
            case LanguageManager.Idioma.PortuguesPT:
                textoIdioma.text = "Idioma: PT-PT";
                break;
            case LanguageManager.Idioma.PortuguesBR:
                textoIdioma.text = "Idioma: PT-BR";
                break;
            case LanguageManager.Idioma.Ingles:
                textoIdioma.text = "Language: EN";
                break;
            case LanguageManager.Idioma.Espanhol:
                textoIdioma.text = "Idioma: ES";
                break;
            case LanguageManager.Idioma.Alemao:
                textoIdioma.text = "Sprache: DE";
                break;
            case LanguageManager.Idioma.Frances:
                textoIdioma.text = "Langue: FR";
                break;
            case LanguageManager.Idioma.Japones:
                textoIdioma.text = "言語: 日本語";
                break;
            case LanguageManager.Idioma.Chines:
                textoIdioma.text = "语言: 中文";
                break;
            case LanguageManager.Idioma.Grego:
                textoIdioma.text = "Γλώσσα: Ελληνικά";
                break;
            case LanguageManager.Idioma.Polaco:
                textoIdioma.text = "Język: PL";
                break;
            case LanguageManager.Idioma.Russo:
                textoIdioma.text = "Язык: RU";
                break;
        }
    }
}
