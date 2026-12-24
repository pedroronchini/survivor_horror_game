using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryGridUI : MonoBehaviour, IMenuPage
{
    [Header("Dados")]
    [Tooltip("Mochila do jogador (asset PlayerInventory).")]
    [SerializeField] private InventoryData inventory;

    private InventorySlotUI[] slotViews;

    public event Action<InventorySlot> SelectionChanged;

    private void Awake()
    {
        slotViews = GetComponentsInChildren<InventorySlotUI>();
    }

    private void OnEnable()
    {
        if (inventory == null) return;

        inventory.Changed += Refresh;

        foreach (InventorySlotUI view in slotViews)
        {
            view.Selected += HandleSlotSelected;
        }

        Refresh();
    }

    private void OnDisable()
    {
        if (inventory == null) return;

        inventory.Changed -= Refresh;

        foreach (InventorySlotUI view in slotViews)
        {
            view.Selected -= HandleSlotSelected;
        }
    }

    public void Focus()
    {
        if (slotViews.Length == 0) return;

        EventSystem.current.SetSelectedGameObject(slotViews[0].gameObject);
    }

    private void Refresh()
    {
        for (int i = 0; i < slotViews.Length; i++)
        {
            // A UI pode ter mais slots que o inventário atual (ex.: após upgrade de capacidade)
            InventorySlot slot = i < inventory.Slots.Count ? inventory.Slots[i] : null;
            slotViews[i].Show(slot);
        }
    }

    private void HandleSlotSelected(InventorySlotUI view) => SelectionChanged?.Invoke(view.Slot);
}
