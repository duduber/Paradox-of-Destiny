using UnityEngine;

// Este script é responsável por garantir que, quando o jogo arranca,
// apenas o último ImageDisplay ativo antes de sair do jogo seja reativado.
// Os restantes são desativados.

// Deve ser colocado num GameObject que tenha referências aos 4 ImageDisplays.

public class ImageDisplayStateController : MonoBehaviour
{
    // Lista dos 4 ImageDisplays (definida no Inspector)
    public GameObject[] imageDisplays;

    void Start()
    {
        // Lê do save o nome do último ImageDisplay que estava ativo antes de sair do jogo
        string activeName = SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;

        // Percorre todos os ImageDisplays da lista
        foreach (GameObject go in imageDisplays)
        {
            // Compara o nome do ImageDisplay com o nome guardado no save
            bool isActive = go.name == activeName;

            // Só ativa o que tem o nome correspondente, os outros são desativados
            go.SetActive(isActive);
        }
    }
}
