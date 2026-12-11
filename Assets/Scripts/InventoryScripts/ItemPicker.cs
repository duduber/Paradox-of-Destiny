using UnityEngine;

public class ItemPicker : MonoBehaviour
{
    public string itemName; // ID do item para o Inventário
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }
    void Start()
    {
        string estado = null;

        if (SaveManager.Instance != null &&
            SaveManager.Instance.currentSave.estadosDosItens.TryGetValue(itemName, out estado))
        {
            if (estado == "false" || estado == "true")
            {
                gameObject.SetActive(false);
            }
        }
    }


    private void OnEnable()
    {
        StartCoroutine(ReactivateCollider());
    }

    private System.Collections.IEnumerator ReactivateCollider()
    {
        yield return new WaitForEndOfFrame();
        if (col != null)
        {
            col.enabled = false;
            col.enabled = true;
        }
    }

    private void OnMouseDown()
    {
        if (InventoryController.Instance == null)
        {
            Debug.LogWarning("InventoryController não encontrado!");
            return;
        }

        bool foiAdicionado = InventoryController.Instance.AddItem(itemName);

        if (foiAdicionado)
        {
            SaveManager.Instance.currentSave.estadosDosItens[itemName] = "false";
            gameObject.SetActive(false);
        }

    }

}
