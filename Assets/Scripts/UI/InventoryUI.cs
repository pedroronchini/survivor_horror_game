using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private InventoryData inventory;
    private InventorySlotUI[] inventorySlots;

    private void Awake()
    {
        inventorySlots = GetComponentsInChildren<InventorySlotUI>();
    }

    private void OnEnable()
    {
        RefreshUI();
        inventory.Changed += RefreshUI;
    }

    private void OnDisable()
    {
        inventory.Changed -= RefreshUI;
    }

    private void RefreshUI()
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            // A UI pode ter mais slots que o inventário atual (ex.: após upgrade de capacidade)
            var slot = i < inventory.Slots.Count ? inventory.Slots[i] : null;
            inventorySlots[i].UpdateUI(slot);
        }
    }
}
