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
        if (slot != null && !slot.IsEmpty)
        {
            textName.text = slot.Item.ItemName;
            textQuantity.text = slot.Item.IsStackable ? slot.Quantity.ToString() : "";
            icon.sprite = slot.Item.Icon;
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
