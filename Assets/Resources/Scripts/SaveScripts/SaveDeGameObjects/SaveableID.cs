using UnityEngine;
using System;

// Este script atribui um ID único a um objeto da cena,
// usado especificamente por sistemas que implementam a interface ISaveable.
// Serve para guardar e restaurar estados personalizados (ex: puzzles, variáveis internas, etc.).

// A diferença entre este script e o SaveableObject é que este é usado para scripts
// que guardam dados mais complexos (via ISaveable), enquanto o outro é para objetos ativar/desativar.
public class SaveableID : MonoBehaviour
{
    // Campo público que guarda o ID único deste objeto
    // É visível no Inspector para que possas verificar ou copiar, mas não deve ser alterado manualmente
    public string id;

    // Este método é chamado automaticamente quando o objeto é instanciado ou ativado
    void Awake()
    {
        // Se o ID estiver vazio ou não definido, gera um novo ID único
        // Garante que cada objeto tem sempre um identificador válido e permanente
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString();
    }

#if UNITY_EDITOR
    // Este método só corre dentro do Unity Editor (não no jogo final)
    // É chamado sempre que algo no Inspector muda, ou quando duplicas/copias um objeto
    void OnValidate()
    {
        // Garante que mesmo durante a edição, o ID nunca fica vazio
        // Evita que dois objetos fiquem com o mesmo ID por acidente ao duplicar
        if (string.IsNullOrEmpty(id))
            id = Guid.NewGuid().ToString();
    }
#endif
}
