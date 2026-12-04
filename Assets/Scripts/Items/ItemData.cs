using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item")]
    [Tooltip("Nome mostrado na mochila.")]
    [SerializeField] private string itemName;
    [Tooltip("Descrição mostrada ao examinar o item.")]
    [SerializeField, TextArea(2, 5)] private string description;
    [Tooltip("Ícone do item na mochila.")]
    [SerializeField] private Sprite icon;

    [Header("Pilha")]
    [Tooltip("Vários iguais ocupam um espaço só (ex.: nanogel).")]
    [SerializeField] private bool isStackable;
    [Tooltip("Máximo por espaço da mochila, se empilhável.")]
    [SerializeField, Min(1)] private int maxStackSize;

    public string ItemName => itemName;
    public string Description => description;
    public Sprite Icon => icon;
    public bool IsStackable => isStackable;
    public int MaxStackSize => maxStackSize;
}
