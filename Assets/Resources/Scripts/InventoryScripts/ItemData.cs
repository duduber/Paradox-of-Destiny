/*
    Utilização:
    Este código define a estrutura básica de um item no jogo. 
    Vai ser integrado com outros scripts como:
    - InventoryController.cs
    - InventoryUIController.cs
    - ItemData.cs (este ficheiro)

    Em conjunto, estes scripts vão formar um sistema de inventário funcional,
    onde o jogador pode apanhar, ver e usar itens.
*/

using UnityEngine; 

[System.Serializable]
public class ItemData
{
    public string itemName;
    public string displayName;
    public Sprite itemSprite;
}
