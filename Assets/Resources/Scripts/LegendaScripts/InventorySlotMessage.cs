using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlotMessage : MonoBehaviour, IPointerClickHandler
{
    public int slotIndex; // Define no Inspector para cada slot (0, 1, 2...)

    public void OnPointerClick(PointerEventData eventData)
    {
        // Verifica se o slot tem item válido
        if (InventoryController.Instance == null) return;

        if (slotIndex < 0 || slotIndex >= InventoryController.Instance.GetInventoryCount())
            return;

        ItemData item = InventoryController.Instance.GetItemByIndex(slotIndex);
        if (item != null)
        {
            MessageTriggerController.Instance.TriggerMensagemExterna(item.displayName);
        }
    }
}
