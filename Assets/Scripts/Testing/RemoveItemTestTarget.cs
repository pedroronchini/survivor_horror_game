using UnityEngine;

public class RemoveItemTestTarget : MonoBehaviour, IInteractable
{
    [Header("Referências")]
    [Tooltip("Item a ser removido.")]
    [SerializeField] private ItemData item;
    [Tooltip("Inventário de onde o item é removido.")]
    [SerializeField] private InventoryData inventory;

    public void Interact()
    {
        if (item == null || inventory == null) return;

        inventory.TryRemove(item);
    }
}
