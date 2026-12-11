using UnityEngine;

//Este código é responsável por manter os dados do item, como o nome e o ícone do item, para serem usados no inventário.
[System.Serializable]
public class ItemData // Classe que contém os dados do item
{
    public string itemName;     // Nome do item
    public Sprite itemSprite;   // Ícone do item
}
