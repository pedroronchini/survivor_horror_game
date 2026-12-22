using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InventoryMenu : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Raiz da tela da mochila (MenuMochila)")]
    [SerializeField] private GameObject menuRoot;
    [Tooltip("Se vazio, é buscado na cena (inclusive desativado)")]
    [SerializeField] private InventoryGridUI grid;
    [Tooltip("Se vazio, é buscado na cena")]
    [SerializeField] private GameplayLock gameplayLock;

    private InputAction inventoryAction;
    private bool isOpen;

    private void Awake()
    {
        inventoryAction = InputSystem.actions.FindAction("System/Inventory", throwIfNotFound: true);

        if (gameplayLock == null)
            gameplayLock = FindAnyObjectByType<GameplayLock>();

        if (grid == null)
            grid = FindAnyObjectByType<InventoryGridUI>(FindObjectsInactive.Include);

        SetMenuVisible(false);
    }

    private void Update()
    {
        if (!inventoryAction.WasPressedThisFrame()) return;

        if (isOpen)
        {
            Close();
            return;
        }

        Open();
    }

    private void Open()
    {
        if (gameplayLock != null && gameplayLock.IsLocked) return;

        isOpen = true;
        SetMenuVisible(true);
        if (gameplayLock != null) gameplayLock.Lock(this);
        if (grid != null) grid.SelectFirst();
    }

    private void Close()
    {
        isOpen = false;
        SetMenuVisible(false);
        if (gameplayLock != null) gameplayLock.Unlock(this);
        EventSystem.current.SetSelectedGameObject(null);
    }

    private void SetMenuVisible(bool isVisible)
    {
        if (menuRoot == null) return;

        menuRoot.SetActive(isVisible);
    }
}
