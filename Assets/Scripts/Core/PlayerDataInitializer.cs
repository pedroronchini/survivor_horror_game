using UnityEngine;

public class PlayerDataInitializer : MonoBehaviour
{
    [Header("Dados do jogador")]
    [Tooltip("Mochila (asset PlayerInventory).")]
    [SerializeField] private InventoryData inventory;
    [Tooltip("Documentos lidos (asset PlayerDocuments).")]
    [SerializeField] private DocumentLog documentLog;

    private void Awake()
    {
        if (inventory != null) inventory.Initialize();

        if (documentLog != null) documentLog.Clear();
    }
}
