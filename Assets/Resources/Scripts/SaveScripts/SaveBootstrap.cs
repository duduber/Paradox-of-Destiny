using UnityEngine;
using System.Collections.Generic;

public class SaveBootstrap : MonoBehaviour
{
    public GameObject[] imageDisplays;

    private void Start()
    {
        // Proteções contra nulls em objetos estáticos
        if (PreferencesManager.Instance != null && LanguageManager.Instance != null)
            LanguageManager.Instance.CarregarIdiomaDoSave(PreferencesManager.Instance.preferences.idioma);

        if (PreferencesManager.Instance != null && PreferencesManager.Instance.preferences != null && MusicManager.Instance != null)
        {
            PreferencesManager.Instance.preferences.musicaLigada = MusicManager.Instance.IsMusicOn();
            MusicManager.Instance.RestaurarEstadoDaMusica();
        }
        else
        {
            Debug.LogWarning("PreferencesManager ou MusicManager não encontrado.");
        }

        // Garantir que o SaveManager foi carregado
        if (SaveManager.Instance != null && SaveManager.Instance.hasLoaded)
        {
            var save = SaveManager.Instance.currentSave;

            if (!SaveManager.Instance.isFirstSave)
            {
                foreach (var obj in Object.FindObjectsByType<SaveableObject>(FindObjectsSortMode.None))
                {
                    if (save.estadoObjetos.TryGetValue(obj.objectID, out bool ativo))
                        obj.gameObject.SetActive(ativo);
                }

                if (InventoryController.Instance != null)
                    InventoryController.Instance.RestoreFromSave(save.inventario);
            }

            foreach (GameObject go in imageDisplays)
                go.SetActive(true);

            // Ativa o ImageDisplay correto
            foreach (GameObject go in imageDisplays)
                go.SetActive(go.name == save.ultimoImageDisplayAtivo);

            // Restaura o estado dos objetos salvos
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
