using TMPro;
using UnityEngine;

public class MenuLabel : MonoBehaviour
{
    public string chaveDeTexto; // Ex: "MENU_CONTINUAR"
    public TextMeshProUGUI texto; // O TextMeshProUGUI que vai ser atualizado

    void Start()
    {
        AtualizarTexto();
    }

    public void AtualizarTexto()
    {
        if (texto != null)
        {
            texto.text = LanguageManager.Instance.Traduzir(chaveDeTexto);
        }
    }
}
