using UnityEngine;
using System.Collections;

// Classe que define os dados a guardar sobre o puzzle
[System.Serializable]
public class PuzzleSaveData
{
    public bool puzzleCompleto;   // Indica se o puzzle foi completado
    public bool chaveApanhada;    // Indica se a chave foi apanhada (nova funcionalidade)
}

// Este script permite guardar e restaurar o estado de um puzzle específico
// Deve estar no mesmo GameObject que representa o puzzle
public class PuzzleSave : MonoBehaviour, ISaveable
{
    // Referência ao controlador do puzzle (associado no Inspector)
    public PuzzleCompletationController controller;

    // Captura o estado atual do puzzle (completo ou não, chave apanhada ou não)
    public object CaptureState()
    {
        return new PuzzleSaveData
        {
            puzzleCompleto = controller.PuzzleFoiCompletado(),
            chaveApanhada = controller.ChaveFoiApanhada()
        };
    }

    // Restaura o estado do puzzle a partir dos dados guardados
    public void RestoreState(object state)
    {
        var data = JsonUtility.FromJson<PuzzleSaveData>(state.ToString());

        // Aguarda um frame para garantir que tudo na cena já foi inicializado
        StartCoroutine(RestoreComDelay(data));
    }

    // Aplica o estado restaurado após um pequeno atraso
    private IEnumerator RestoreComDelay(PuzzleSaveData data)
    {
        yield return null;

        // Se o puzzle já estava completo, aplica o estado visual/físico correspondente
        if (data.puzzleCompleto)
            controller.AplicarEstadoPuzzleCompleto();

        // Se a chave já tinha sido apanhada, certifica-se que ela está escondida
        if (data.chaveApanhada)
            controller.EsconderChave();
    }
}
