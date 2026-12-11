using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveData
{
    public string cenaAtual = "Jogo";
    public string ultimoImageDisplayAtivo = "ImageDisplay1";
    public List<string> inventario = new();
    public List<SaveableEntry> estados = new();
    public List<ItemEstadoEntry> estadosDosItensSerializado = new();
    [System.NonSerialized] public Dictionary<string, string> estadosDosItens = new();
    public List<ObjectoEstadoEntry> estadoObjetosSerializado = new();
    [System.NonSerialized] public Dictionary<string, bool> estadoObjetos = new();
}

[System.Serializable]
public class SaveableEntry { public string id, json, tipo; }
[System.Serializable]
public class ItemEstadoEntry { public string itemName, estado; }
[System.Serializable]
public class ObjectoEstadoEntry { public string id; public bool ativo; }

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    public SaveData currentSave = new();
    private string savePath;

    public bool hasLoaded = false;
    public bool isFirstSave => !File.Exists(savePath);

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Application.persistentDataPath + "/save.json";
            LoadGame();
        }
        else Destroy(gameObject);
    }


    public void SaveGame()
    {
        currentSave.cenaAtual = SceneManager.GetActiveScene().name;

        currentSave.estadoObjetos.Clear();
        currentSave.estadoObjetosSerializado.Clear();
        foreach (var obj in Object.FindObjectsByType<SaveableObject>(FindObjectsSortMode.None))
        {
            bool ativo = obj.gameObject.activeSelf;
            currentSave.estadoObjetos[obj.objectID] = ativo;
            currentSave.estadoObjetosSerializado.Add(new ObjectoEstadoEntry { id = obj.objectID, ativo = ativo });
        }

        if (InventoryController.Instance != null)
        {
            currentSave.inventario = InventoryController.Instance.GetItemNames();
            foreach (var item in InventoryController.Instance.itemDataList)
            {
                string nome = item.itemName;
                if (!currentSave.estadosDosItens.ContainsKey(nome))
                    currentSave.estadosDosItens[nome] = "null";

                if (currentSave.inventario.Contains(nome) && currentSave.estadosDosItens[nome] == "null")
                    currentSave.estadosDosItens[nome] = "false";
            }
        }

        foreach (var display in GameObject.FindGameObjectsWithTag("ImageDisplay"))
        {
            if (display.activeSelf)
            {
                currentSave.ultimoImageDisplayAtivo = display.name;
                break;
            }
        }

        currentSave.estados.Clear();
        foreach (var saveable in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (saveable is ISaveable isaveable)
            {
                var comp = saveable.GetComponent<SaveableID>() ?? (Component)saveable.GetComponent<SaveableObject>();
                string id = comp is SaveableID sid ? sid.id : ((SaveableObject)comp).objectID;
                object state = isaveable.CaptureState();
                if (state != null)
                    currentSave.estados.Add(new SaveableEntry { id = id, json = JsonUtility.ToJson(state), tipo = saveable.GetType().ToString() });
            }
        }

        currentSave.estadosDosItensSerializado.Clear();
        foreach (var par in currentSave.estadosDosItens)
            currentSave.estadosDosItensSerializado.Add(new ItemEstadoEntry { itemName = par.Key, estado = par.Value });

        File.WriteAllText(savePath, JsonUtility.ToJson(currentSave, true));
        PreferencesManager.Instance?.SavePreferences();
    }

    public void LoadGame()
    {
        if (File.Exists(savePath))
            currentSave = JsonUtility.FromJson<SaveData>(File.ReadAllText(savePath));
        else
            currentSave = new SaveData();

        hasLoaded = true;

        currentSave.estadosDosItens = new();
        foreach (var entry in currentSave.estadosDosItensSerializado)
            currentSave.estadosDosItens[entry.itemName] = entry.estado;

        currentSave.estadoObjetos = new();
        foreach (var entry in currentSave.estadoObjetosSerializado)
            currentSave.estadoObjetos[entry.id] = entry.ativo;
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath)) File.Delete(savePath);
        currentSave = new SaveData();
    }
}
