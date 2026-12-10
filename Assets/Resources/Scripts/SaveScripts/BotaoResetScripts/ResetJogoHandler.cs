using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

// Este script trata do botão ou comando que faz um "reset total" ao jogo.
// Ou seja, apaga o ficheiro de save atual e reinicia a cena principal ("Jogo") do zero.
public class ResetJogoHandler : MonoBehaviour
{
    // Este método é chamado quando o jogador clica no botão de "Resetar Jogo"
    public void ResetarJogoParaEstadoInicial()
    {
        // Guarda o save atual numa variável para referência (opcional)
        var save = SaveManager.Instance.currentSave;

        // Primeiro, guarda o estado atual antes de apagar, como medida de segurança
        SaveManager.Instance.SaveGame();

        // Em seguida, apaga o ficheiro de save (apaga apenas o save.json, não o preferences.json)
        SaveManager.Instance.DeleteSave();

        // Depois, descarrega a cena "Jogo" (que está carregada em paralelo com o Menu)
        SceneManager.UnloadSceneAsync("Jogo").completed += _ =>
        {
            // Assim que a cena "Jogo" terminar de descarregar, volta a carregá-la do zero
            SceneManager.LoadSceneAsync("Jogo", LoadSceneMode.Additive).completed += _ =>
            {
                // Quando a nova cena "Jogo" estiver carregada, descarrega a cena "Menu"
                SceneManager.UnloadSceneAsync("Menu");

                // Define a cena "Jogo" como a cena ativa, para que o jogador volte ao jogo
                SceneManager.SetActiveScene(SceneManager.GetSceneByName("Jogo"));
            };
        };
    }
}
