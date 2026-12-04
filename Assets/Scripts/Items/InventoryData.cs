using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory/InventoryData")]
public class InventoryData : ScriptableObject
{
    // Estado de runtime: não é serializado, então jogar no Editor não altera o asset
    [NonSerialized] public List<InventorySlot> slots = new List<InventorySlot>();
    public int currentMaxSlots = 6;
    public int absoluteMaxSlots = 10;
    public event Action hasChanged;

    public void InicializarSlots()
    {
        slots.Clear();

        for (int i = 0; i < currentMaxSlots; i++)
        {
            slots.Add(new InventorySlot());
        }

        hasChanged?.Invoke();
    }

    public bool AdicionarItem(ItemData item)
    {
        if (item.IsStackable)
        {
            foreach (var slot in slots)
            {
                if (slot.CanStack(item))
                {
                    slot.AddOne();
                    hasChanged?.Invoke();
                    return true;
                }
            }
        }

        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
            {
                slot.Fill(item, 1);
                hasChanged?.Invoke();
                return true;
            }
        }

        return false;
    }
}
