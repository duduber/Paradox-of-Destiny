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

using UnityEngine; // Importa as funcionalidades da Unity necessárias (por exemplo, para usar Sprite).

// Esta linha indica que esta classe pode ser guardada e mostrada no Inspector da Unity.
// Permite criar e configurar objetos desta classe diretamente na Unity.
[System.Serializable]

// Esta é a definição da classe "ItemData", que representa um item do jogo.
// Cada objeto desta classe vai armazenar as informações de um item específico.
public class ItemData
{
    // Nome interno do item, usado no código para identificar este item.
    // Exemplo: "ChaveMisteriosa"
    public string itemName;

    // Nome visível ao jogador. Vai aparecer no UI (ex: quando seleciona o item).
    // Exemplo: "Chave Misteriosa"
    public string displayName;

    // Imagem (ícone) do item, que será mostrada no inventário.
    public Sprite itemSprite;
}
