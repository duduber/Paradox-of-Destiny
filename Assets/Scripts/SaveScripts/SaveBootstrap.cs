using UnityEngine;

// Este código é para salvar o estado do jogo quando o jogador fecha o jogo,
// e restaurar o estado quando o jogador abre, incluindo objetos ativos/inativos, inventário e o último ImageDisplay ativo.
public class SaveBootstrap : MonoBehaviour
{
    public GameObject[] imageDisplays;

    private void Start()
    {
        if (!SaveManager.Instance.isFirstSave)
        {
            // Restaurar objetos ativos/inativos
            foreach (var obj in FindObjectsOfType<SaveableObject>(true))
            {
                string id = obj.objectID;
                if (SaveManager.Instance.currentSave.objetosAtivos.Contains(id))
                    obj.gameObject.SetActive(true);
                else if (SaveManager.Instance.currentSave.objetosInativos.Contains(id))
                    obj.gameObject.SetActive(false);
            }

            // Restaurar inventário
            if (InventoryController.Instance != null)
            {
                InventoryController.Instance.RestoreFromSave(SaveManager.Instance.currentSave.inventario);
            }

            // Ativar todos os ImageDisplays para restaurar filhos
            foreach (GameObject go in imageDisplays)
                go.SetActive(true);

            // Deixar só o correto ativo
            foreach (GameObject go in imageDisplays)
            {
                bool ativo = go.name == SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;
                go.SetActive(ativo);
            }
        }
        else
        {
            // Primeiro arranque
            foreach (GameObject go in imageDisplays)
                go.SetActive(true);

            var allSaveables = FindObjectsOfType<SaveableObject>(true);
            SaveManager.Instance.currentSave.objetosAtivos.Clear();
            SaveManager.Instance.currentSave.objetosInativos.Clear();

            foreach (var obj in allSaveables)
            {
                if (obj.gameObject.activeSelf)
                    SaveManager.Instance.currentSave.objetosAtivos.Add(obj.objectID);
                else
                    SaveManager.Instance.currentSave.objetosInativos.Add(obj.objectID);
            }

            SaveManager.Instance.currentSave.ultimoImageDisplayAtivo = imageDisplays[0].name;
            SaveManager.Instance.SaveGame();

            foreach (GameObject go in imageDisplays)
            {
                bool ativo = go.name == SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;
                go.SetActive(ativo);
            }
        }

        // Restaurar estados ISaveable
        foreach (var saveable in FindObjectsOfType<MonoBehaviour>(true))
        {
            if (saveable is ISaveable isaveable)
            {
                Component idComponent = saveable.GetComponent<SaveableID>() ?? (Component)saveable.GetComponent<SaveableObject>();
                if (idComponent == null) continue;

                string id = idComponent is SaveableID sID ? sID.id : ((SaveableObject)idComponent).objectID;

                var entry = SaveManager.Instance.currentSave.estados.Find(e => e.id == id);
                if (entry != null)
                {
                    isaveable.RestoreState(entry.json);
                }
            }
        }
    }

}
