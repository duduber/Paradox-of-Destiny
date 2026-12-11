using UnityEngine;
using System.Collections;

[System.Serializable]
public class PuzzleSaveData
{
    public bool puzzleCompleto;
    public bool chaveApanhada; // NOVO
}


public class PuzzleSave : MonoBehaviour, ISaveable
{
    public PuzzleCompletationController controller;

    public object CaptureState()
    {
        return new PuzzleSaveData
        {
            puzzleCompleto = controller.PuzzleFoiCompletado(),
            chaveApanhada = controller.ChaveFoiApanhada() // NOVO
        };
    }

    public void RestoreState(object state)
    {
        var data = JsonUtility.FromJson<PuzzleSaveData>(state.ToString());

        StartCoroutine(RestoreComDelay(data));
    }

    private IEnumerator RestoreComDelay(PuzzleSaveData data)
    {
        yield return null;

        if (data.puzzleCompleto)
            controller.AplicarEstadoPuzzleCompleto();

        if (data.chaveApanhada)
            controller.EsconderChave(); // NOVO
    }
}
