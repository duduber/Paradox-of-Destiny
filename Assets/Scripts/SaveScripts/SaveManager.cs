using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

//estrutura de dados para salvar o jogo
//O SaveData está imbutido no SaveManager, e é usado para salvar e carregar o jogo.
[System.Serializable]
public class SaveData
{
    public string cenaAtual = "";
    public List<string> objetosInativos = new();
    public List<string> objetosAtivos = new();
    public List<string> inventario = new();
    public string ultimoImageDisplayAtivo = "";

    public List<SaveableEntry> estados = new(); // lista de objetos com ID e estado


    public List<ItemEstadoEntry> estadosDosItensSerializados = new();
    [System.NonSerialized] public Dictionary<string, string> estadosDosItens = new();
    // lista de estados dos itens

}

[System.Serializable]
public class SaveableEntry
{
    public string id;
    public string json;
    public string tipo;
}

[System.Serializable]
public class ItemEstadoEntry
{
    public string itemName;
    public string estado;
}


//classe para gerenciar o salvamento e carregamento do jogo, e manter os dados salvos, como o inventário, objetos ativos e cena atual, entre outras coisas, como o último ImageDisplay ativo.
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    public SaveData currentSave = new SaveData();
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
        else
        {
            Destroy(gameObject);
        }
    }

    public static bool SaveExists()
    {
        string path = Application.persistentDataPath + "/save.json";
        return File.Exists(path);
    }

    public void SaveGame()
    {
        currentSave.cenaAtual = SceneManager.GetActiveScene().name;

        // Guardar objetos ativos e inativos
        currentSave.objetosAtivos.Clear();
        currentSave.objetosInativos.Clear();

        foreach (var obj in FindObjectsOfType<SaveableObject>(true))
        {
            if (obj.gameObject.activeSelf)
                currentSave.objetosAtivos.Add(obj.objectID);
            else
                currentSave.objetosInativos.Add(obj.objectID);
        }

        // Guardar inventário
        if (InventoryController.Instance != null)
            currentSave.inventario = InventoryController.Instance.GetItemNames();

        // Garantir que todos os itens possíveis estão no save com estado
        if (InventoryController.Instance != null)
        {
            foreach (var item in InventoryController.Instance.itemDataList)
            {
                string nome = item.itemName;

                if (!currentSave.estadosDosItens.ContainsKey(nome))
                    currentSave.estadosDosItens[nome] = "null";

                if (currentSave.inventario.Contains(nome) && currentSave.estadosDosItens[nome] == "null")
                    currentSave.estadosDosItens[nome] = "false";
            }
        }

        // Guardar ImageDisplay ativo
        var displays = GameObject.FindGameObjectsWithTag("ImageDisplay");
        foreach (var display in displays)
        {
            if (display.activeSelf)
            {
                currentSave.ultimoImageDisplayAtivo = display.name;
                break;
            }
        }

        // Guardar estados dos ISaveable
        currentSave.estados.Clear();
        foreach (var saveable in FindObjectsOfType<MonoBehaviour>(true))
        {
            if (saveable is ISaveable isaveable)
            {
                Component idComponent = saveable.GetComponent<SaveableID>() ?? (Component)saveable.GetComponent<SaveableObject>();
                if (idComponent == null) continue;

                string id = idComponent is SaveableID sID ? sID.id : ((SaveableObject)idComponent).objectID;

                object state = isaveable.CaptureState();
                if (state != null)
                {
                    var entry = new SaveableEntry
                    {
                        id = id,
                        json = JsonUtility.ToJson(state),
                        tipo = saveable.GetType().ToString()
                    };

                    currentSave.estados.Add(entry);
                }
            }
        }
        // Serializar o dicionário para lista
        currentSave.estadosDosItensSerializados.Clear();
        foreach (var par in currentSave.estadosDosItens)
        {
            currentSave.estadosDosItensSerializados.Add(new ItemEstadoEntry
            {
                itemName = par.Key,
                estado = par.Value
            });
        }


        // Guardar estados dos itens
        string json = JsonUtility.ToJson(currentSave, true);
        File.WriteAllText(savePath, json);
    }




    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            currentSave = new SaveData();
            return;
        }

        string json = File.ReadAllText(savePath);
        currentSave = JsonUtility.FromJson<SaveData>(json);
        hasLoaded = true;

        // Reconstruir o dicionário com base na lista
        currentSave.estadosDosItens = new Dictionary<string, string>();
        foreach (var entry in currentSave.estadosDosItensSerializados)
        {
            if (!currentSave.estadosDosItens.ContainsKey(entry.itemName))
                currentSave.estadosDosItens[entry.itemName] = entry.estado;
        }

    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        currentSave = new SaveData();
    }
}

