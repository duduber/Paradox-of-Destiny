using UnityEngine;

// Este script é ligado a um botão da interface (UI) que serve para fazer reset total ao jogo.
// Ele procura um objeto na cena que tenha o script ResetJogoHandler e chama o método de reset.

public class ResetButtonController : MonoBehaviour
{
    // Este método deve ser chamado pelo botão (via OnClick no Inspector)
    public void ExecutarReset()
    {
        // Procura um objeto na cena com o script ResetJogoHandler (versão moderna do Unity 2023+)
        var resetador = FindAnyObjectByType<ResetJogoHandler>();

        // Se encontrar o script, executa o reset
        if (resetador != null)
        {
            resetador.ResetarJogoParaEstadoInicial();
        }
        else
        {
            // Se não encontrar, mostra um aviso (útil para debug)
            Debug.LogWarning("ResetJogoHandler não encontrado no GameManager.");
        }
    }
}
