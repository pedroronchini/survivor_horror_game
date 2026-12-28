using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [Header("Item")]
    [Tooltip("Item que vai para a mochila.")]
    [SerializeField] private ItemData item;
    [Tooltip("Mochila do jogador (asset PlayerInventory).")]
    [SerializeField] private InventoryData inventory;
    [Tooltip("Canal das mensagens na tela (asset MessageChannel).")]
    [SerializeField] private MessageChannel messages;
    [Tooltip("Mensagem mostrada quando não há espaço no inventário.")]
    [SerializeField] private string inventoryFullMessage = "O inventário está cheio.";

    [Header("Dificuldade")]
    [Tooltip("Item extra: só aparece no Fácil.")]
    [SerializeField] private bool easyOnly;

    private void Awake()
    {
        if (!easyOnly) return;

        GameDifficulty difficulty = FindAnyObjectByType<GameDifficulty>();

        if (difficulty == null) return;

        if (difficulty.IncludesExtraItems) return;

        Destroy(gameObject);
    }

    public void Interact()
    {
        if (item == null || inventory == null) return;

        if (!inventory.TryAdd(item))
        {
            if (messages != null) messages.Raise(inventoryFullMessage);
            return;
        }

        Destroy(gameObject);
    }
}
