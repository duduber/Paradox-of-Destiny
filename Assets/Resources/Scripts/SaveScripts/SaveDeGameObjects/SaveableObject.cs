using UnityEngine;
using System;

// Este script serve para dar a cada GameObject um ID único e permanente.
// Esse ID é usado pelo sistema de save/load para identificar objetos, mesmo quando estão desativados.
// Sem esse ID, o jogo não conseguiria saber que objeto restaurar após carregar um save.

public class SaveableObject : MonoBehaviour
{
    // Este campo guarda o ID único do objeto. Deve ser único entre todos os objetos da cena.
    // É preenchido automaticamente, mas pode ser visível no Inspector para controlo.
    public string objectID;

    // Este método é chamado assim que o objeto é criado, antes do jogo começar
    void Awake()
    {
        // Se o objectID ainda estiver vazio, cria-se um novo automaticamente
        // Isto garante que o objeto fica com um identificador único que nunca se repete
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = Guid.NewGuid().ToString();
        }
    }

    // Esta parte só é usada no Editor da Unity (não é incluída no jogo final)
    // OnValidate é chamado sempre que o objeto sofre alguma alteração no Inspector
#if UNITY_EDITOR
    void OnValidate()
    {
        // Garante que mesmo durante a edição no Unity (por exemplo ao duplicar um objeto),
        // o campo objectID nunca fique vazio
        if (string.IsNullOrEmpty(objectID))
        {
            objectID = Guid.NewGuid().ToString();
        }
    }
#endif
}
