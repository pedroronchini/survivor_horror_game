using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textName;
    [SerializeField] private TextMeshProUGUI textQuantity;
    [SerializeField] private Image icon;

    public void UpdateUI(InventorySlot slot)
    {
        if (slot != null && slot.item != null)
        {
            textName.text = slot.item.ItemName;
            textQuantity.text = slot.item.IsStackable ? slot.quantity.ToString() : "";
            icon.sprite = slot.item.Icon;
            icon.enabled = true;
        }
        else
        {
            textName.text = "";
            textQuantity.text = "";
            icon.sprite = null;
            icon.enabled = false;
        }


    }
}
