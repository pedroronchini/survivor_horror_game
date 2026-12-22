using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour, ISelectHandler
{
    [Header("Referências")]
    [Tooltip("Imagem do item")]
    [SerializeField] private Image icon;
    [Tooltip("Nome do item")]
    [SerializeField] private TextMeshProUGUI nameText;
    [Tooltip("Quantidade (só em itens empilháveis)")]
    [SerializeField] private TextMeshProUGUI quantityText;

    public InventorySlot Slot { get; private set; }

    public event Action<InventorySlotUI> Selected;

    public void Show(InventorySlot slot)
    {
        Slot = slot;

        if (slot == null || slot.IsEmpty)
        {
            Clear();
            return;
        }

        icon.sprite = slot.Item.Icon;
        icon.enabled = true;
        nameText.text = slot.Item.ItemName;
        quantityText.text = slot.Item.IsStackable ? $"x{slot.Quantity}" : "";
    }

    public void OnSelect(BaseEventData eventData)
    {
        Selected?.Invoke(this);
    }

    private void Clear()
    {
        icon.sprite = null;
        icon.enabled = false;
        nameText.text = "";
        quantityText.text = "";
    }
}
