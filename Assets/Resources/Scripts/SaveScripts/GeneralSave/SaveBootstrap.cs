using UnityEngine;
using System.Collections.Generic;

// Este script restaura o estado do jogo assim que a cena começa.
// É usado para carregar as preferências, o idioma, a música, os objetos da cena, o inventário e o ImageDisplay ativo.
public class SaveBootstrap : MonoBehaviour
{
    // Referência a todos os ImageDisplays existentes na cena (associados no Inspector)
    public GameObject[] imageDisplays;

    private void Start()
    {
        // Verifica se as preferências foram carregadas corretamente
        if (PreferencesManager.Instance != null)
        {
            Debug.Log("Idioma carregado do preferences.json: " + PreferencesManager.Instance.preferences.idioma);
            Debug.Log("Música ligada carregada do preferences.json: " + PreferencesManager.Instance.preferences.musicaLigada);
        }
        else
        {
            Debug.LogError("PreferencesManager.Instance é null no início do SaveBootstrap.");
        }

        // Define o idioma atual com base no ficheiro de preferências
        if (PreferencesManager.Instance != null && LanguageManager.Instance != null)
        {
            LanguageManager.Instance.CarregarIdiomaDoSave(PreferencesManager.Instance.preferences.idioma);
        }

        // Ativa ou desativa a música com base no valor guardado nas preferências
        if (PreferencesManager.Instance != null && MusicManager.Instance != null)
        {
            MusicManager.Instance.RestaurarEstadoDaMusica();
        }
        else
        {
            Debug.LogWarning("PreferencesManager ou MusicManager não encontrado.");
        }

        // Verifica se o SaveManager foi carregado com sucesso
        if (SaveManager.Instance != null && SaveManager.Instance.hasLoaded)
        {
            var save = SaveManager.Instance.currentSave;

            if (!SaveManager.Instance.isFirstSave)
            {
                // Percorre todos os objetos que podem ser ativados/desativados com base no save
                foreach (var obj in Resources.FindObjectsOfTypeAll<SaveableObject>())
                {
                    if (obj.gameObject.scene.name == null || obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave)
                        continue;

                    // Ativa ou desativa o objeto com base no valor guardado
                    if (save.estadoObjetos.TryGetValue(obj.objectID, out bool ativo))
                        obj.gameObject.SetActive(ativo);
                }

                // Restaura os itens no inventário
                if (InventoryController.Instance != null)
                    InventoryController.Instance.RestoreFromSave(save.inventario);
            }

            // Ativa todos os ImageDisplays temporariamente
            foreach (GameObject go in imageDisplays)
                go.SetActive(true);

            // Mantém ativo apenas o ImageDisplay que estava ativo na última sessão
            foreach (GameObject go in imageDisplays)
                go.SetActive(go.name == save.ultimoImageDisplayAtivo);

            // Restaura o estado de todos os componentes que implementam ISaveable
            foreach (var saveable in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
            {
                if (saveable is ISaveable isaveable)
                {
                    var comp = saveable.GetComponent<SaveableID>() ?? (Component)saveable.GetComponent<SaveableObject>();
                    if (comp == null) continue;

                    string id = comp is SaveableID sid ? sid.id : ((SaveableObject)comp).objectID;
                    var entry = save.estados.Find(e => e.id == id);
                    if (entry != null)
                        isaveable.RestoreState(entry.json);
                }
            }
        }
        else
        {
            Debug.LogWarning("SaveManager não carregado ou não foi inicializado corretamente.");
        }
    }
}
