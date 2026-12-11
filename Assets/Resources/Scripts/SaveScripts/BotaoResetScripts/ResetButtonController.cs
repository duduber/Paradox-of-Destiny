using UnityEngine;

public class ResetButtonController : MonoBehaviour
{
    public void ExecutarReset()
    {
        var resetador = FindAnyObjectByType<ResetJogoHandler>(); // ✅ versão moderna
        if (resetador != null)
        {
            resetador.ResetarJogoParaEstadoInicial();
        }
        else
        {
            Debug.LogWarning("ResetJogoHandler não encontrado no GameManager.");
        }
    }
}
