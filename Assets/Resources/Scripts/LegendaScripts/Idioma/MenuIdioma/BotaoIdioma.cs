using UnityEngine;

public class BotaoIdioma : MonoBehaviour
{
    public IdiomaLabel label;

    public void AoClicarNoBotao()
    {
        LanguageManager.Instance.AlternarIdioma();

        if (label != null)
            label.AtualizarTexto();

        // Atualizar todos os textos traduzíveis (legendas de objetos, etc.)
        foreach (var t in FindObjectsOfType<TextoTraduzivel>())
            t.AtualizarTexto();

        // Atualizar todos os textos dos botões de menu
        foreach (var labelMenu in FindObjectsOfType<MenuLabel>())
            labelMenu.AtualizarTexto();

        // Atualizar o botão de música (se existir na cena)
        FindObjectOfType<MusicToggleButton>()?.SendMessage("UpdateText");
    }
}
