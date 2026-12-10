using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Classe que guarda todos os dados do jogo que precisam de ser salvos
[System.Serializable]
public class SaveData
{
    public string cenaAtual = "Jogo"; // Nome da cena atual
    public string ultimoImageDisplayAtivo = "ImageDisplay1"; // Nome do último ImageDisplay visível

    public List<string> inventario = new(); // Lista com os nomes dos itens no inventário

    public List<SaveableEntry> estados = new(); // Estados serializados dos objetos que implementam ISaveable

    public List<ItemEstadoEntry> estadosDosItensSerializado = new(); // Versão serializada do estado dos itens
    [System.NonSerialized] public Dictionary<string, string> estadosDosItens = new(); // Estado de cada item (null, false, true)

    public List<ObjectoEstadoEntry> estadoObjetosSerializado = new(); // Versão serializada do estado de objetos ativados/desativados
    [System.NonSerialized] public Dictionary<string, bool> estadoObjetos = new(); // Dicionário real com estado de cada objeto
}

// Classes auxiliares usadas no sistema de serialização
[System.Serializable] public class SaveableEntry { public string id, json, tipo; }
[System.Serializable] public class ItemEstadoEntry { public string itemName, estado; }
[System.Serializable] public class ObjectoEstadoEntry { public string id; public bool ativo; }

// Controlador principal do sistema de save/load do jogo
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public SaveData currentSave = new(); // Dados atuais do jogo
    private string savePath; // Caminho para o ficheiro save.json

    public bool hasLoaded = false; // Se os dados foram carregados com sucesso
    public bool isFirstSave => !File.Exists(savePath); // Verifica se é o primeiro save

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Garante que não é destruído entre cenas

            savePath = Application.persistentDataPath + "/save.json"; // Caminho do ficheiro de save

            LoadGame(); // Tenta carregar o jogo
        }
        else Destroy(gameObject); // Evita duplicados
    }

    // Guarda o estado atual do jogo no ficheiro JSON
    public void SaveGame()
    {
        // Guarda o nome da cena atual
        currentSave.cenaAtual = SceneManager.GetActiveScene().name;

        // Guarda o estado (ativo/inativo) de todos os objetos com SaveableObject
        currentSave.estadoObjetos.Clear();
        currentSave.estadoObjetosSerializado.Clear();
        foreach (var obj in Resources.FindObjectsOfTypeAll<SaveableObject>())
        {
            if (obj.gameObject.scene.name == null || obj.hideFlags == HideFlags.NotEditable || obj.hideFlags == HideFlags.HideAndDontSave)
                continue;

            bool ativo = obj.gameObject.activeSelf;
            currentSave.estadoObjetos[obj.objectID] = ativo;
            currentSave.estadoObjetosSerializado.Add(new ObjectoEstadoEntry { id = obj.objectID, ativo = ativo });
        }

        // Guarda o inventário do jogador e atualiza os estados dos itens
        if (InventoryController.Instance != null)
        {
            currentSave.inventario = InventoryController.Instance.GetItemNames();

            foreach (var item in InventoryController.Instance.itemDataList)
            {
                string nome = item.itemName;

                // Se o item ainda não tiver estado guardado, marca como "null"
                if (!currentSave.estadosDosItens.ContainsKey(nome))
                    currentSave.estadosDosItens[nome] = "null";

                // Se o item foi apanhado agora, marca como "false" (apanhado mas não usado)
                if (currentSave.inventario.Contains(nome) && currentSave.estadosDosItens[nome] == "null")
                    currentSave.estadosDosItens[nome] = "false";
            }
        }

        // Guarda o último ImageDisplay ativo
        foreach (var display in GameObject.FindGameObjectsWithTag("ImageDisplay"))
        {
            if (display.activeSelf)
            {
                currentSave.ultimoImageDisplayAtivo = display.name;
                break;
            }
        }

        // Guarda o estado de todos os scripts que implementam ISaveable
        currentSave.estados.Clear();
        foreach (var saveable in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (saveable is ISaveable isaveable)
            {
                var comp = saveable.GetComponent<SaveableID>() ?? (Component)saveable.GetComponent<SaveableObject>();
                string id = comp is SaveableID sid ? sid.id : ((SaveableObject)comp).objectID;

                object state = isaveable.CaptureState();
                if (state != null)
                    currentSave.estados.Add(new SaveableEntry
                    {
                        id = id,
                        json = JsonUtility.ToJson(state),
                        tipo = saveable.GetType().ToString()
                    });
            }
        }

        // Converte os estados dos itens para formato serializável
        currentSave.estadosDosItensSerializado.Clear();
        foreach (var par in currentSave.estadosDosItens)
            currentSave.estadosDosItensSerializado.Add(new ItemEstadoEntry { itemName = par.Key, estado = par.Value });

        // Guarda os dados no ficheiro JSON
        File.WriteAllText(savePath, JsonUtility.ToJson(currentSave, true));

        // Guarda também as preferências
        PreferencesManager.Instance?.SavePreferences();
    }

    // Carrega os dados do jogo a partir do ficheiro JSON
    public void LoadGame()
    {
        if (File.Exists(savePath))
            currentSave = JsonUtility.FromJson<SaveData>(File.ReadAllText(savePath));
        else
            currentSave = new SaveData(); // Se não houver ficheiro, cria um novo

        hasLoaded = true;

        // Reconstrói o dicionário de estados dos itens a partir da lista serializada
        currentSave.estadosDosItens = new();
        foreach (var entry in currentSave.estadosDosItensSerializado)
            currentSave.estadosDosItens[entry.itemName] = entry.estado;

        // Reconstrói o dicionário de estados dos objetos a partir da lista serializada
        currentSave.estadoObjetos = new();
        foreach (var entry in currentSave.estadoObjetosSerializado)
            currentSave.estadoObjetos[entry.id] = entry.ativo;
    }

    // Apaga o ficheiro de save e cria um novo save vazio
    public void DeleteSave()
    {
        if (File.Exists(savePath))
            File.Delete(savePath);

        currentSave = new SaveData();
    }
}
