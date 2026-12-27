public class InventorySlot
{
    public ItemData Item { get; private set; }
    public int Quantity { get; private set; }

    public bool IsEmpty => Item == null;

    public bool CanStack(ItemData item) => !IsEmpty && Item == item && item.IsStackable && Quantity < item.MaxStackSize;

    public void Fill(ItemData item, int quantity)
    {
        Item = item;
        Quantity = quantity;
    }

    public void AddOne() => Quantity++;

    public void RemoveOne()
    {
        Quantity--;

        if (Quantity > 0) return;

        Clear();
    }

    public void Clear()
    {
        Item = null;
        Quantity = 0;
    }
}
