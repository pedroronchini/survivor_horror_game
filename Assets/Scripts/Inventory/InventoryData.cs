using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Inventory", menuName = "Game/Inventory")]
public class InventoryData : ScriptableObject
{
    [Header("Capacidade")]
    [Tooltip("Quantidade de espaços da mochila.")]
    [SerializeField, FormerlySerializedAs("currentMaxSlots"), Min(1)] private int capacity;

    // Estado de runtime: não é serializado, então jogar no Editor não altera o asset
    [NonSerialized] private readonly List<InventorySlot> slots = new List<InventorySlot>();

    public IReadOnlyList<InventorySlot> Slots => slots;

    public event Action Changed;

    public void Initialize()
    {
        slots.Clear();

        for (int i = 0; i < capacity; i++)
        {
            slots.Add(new InventorySlot());
        }

        Changed?.Invoke();
    }

    public bool TryAdd(ItemData item)
    {
        if (item == null) return false;

        InventorySlot slot = FindStackSlot(item) ?? FindEmptySlot();

        if (slot == null) return false;

        if (slot.IsEmpty)
        {
            slot.Fill(item, 1);
        }
        else
        {
            slot.AddOne();
        }

        Changed?.Invoke();

        return true;
    }

    public bool Contains(ItemData item) => item != null && FindSlotWith(item) != null;

    public bool TryRemove(ItemData item)
    {
        if (item == null) return false;

        InventorySlot slot = FindSlotWith(item);

        if (slot == null) return false;

        slot.RemoveOne();
        Changed?.Invoke();

        return true;
    }

    private InventorySlot FindStackSlot(ItemData item)
    {
        foreach (var slot in slots)
        {
            if (slot.CanStack(item))
                return slot;
        }

        return null;
    }

    private InventorySlot FindEmptySlot()
    {
        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
                return slot;
        }

        return null;
    }

    private InventorySlot FindSlotWith(ItemData item)
    {
        foreach (var slot in slots)
        {
            if (slot.Item == item)
                return slot;
        }

        return null;
    }
}
