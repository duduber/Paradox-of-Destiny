using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ResetJogoHandler : MonoBehaviour
{
    public void ResetarJogoParaEstadoInicial()
    {
        var save = SaveManager.Instance.currentSave;

        // ✅ Salvar antes de apagar
        SaveManager.Instance.SaveGame();

        // ✅ Apagar ficheiro de save
        SaveManager.Instance.DeleteSave();

        // ✅ Recarregar a cena "Jogo" (o SaveBootstrap vai detetar ausência e criar default)
        SceneManager.UnloadSceneAsync("Jogo").completed += _ =>
        {
            SceneManager.LoadSceneAsync("Jogo", LoadSceneMode.Additive).completed += _ =>
            {
                SceneManager.UnloadSceneAsync("Menu");
                SceneManager.SetActiveScene(SceneManager.GetSceneByName("Jogo"));
            };
        };
    }
}
