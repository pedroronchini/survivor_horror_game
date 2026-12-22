using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailsUI : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Nome do item selecionado.")]
    [SerializeField] private TextMeshProUGUI nameText;
    [Tooltip("Descrição do item selecionado.")]
    [SerializeField] private TextMeshProUGUI descriptionText;
    [Tooltip("Ícone grande no visor da Varredura.")]
    [SerializeField] private Image previewIcon;
    [Tooltip("Se vazio, é buscado na cena.")]
    [SerializeField] private InventoryGridUI grid;

    private void Awake()
    {
        if (grid == null)
            grid = FindAnyObjectByType<InventoryGridUI>();
    }

    private void OnEnable()
    {
        if (grid == null) return;

        grid.SelectionChanged += HandleSelectionChanged;
    }

    private void OnDisable()
    {
        if (grid == null) return;

        grid.SelectionChanged -= HandleSelectionChanged;
    }

    private void HandleSelectionChanged(InventorySlot slot)
    {
        if (slot == null || slot.IsEmpty)
        {
            Clear();
            return;
        }

        previewIcon.sprite = slot.Item.Icon;
        previewIcon.enabled = true;
        nameText.text = slot.Item.ItemName;
        descriptionText.text = slot.Item.Description;
    }

    private void Clear()
    {
        previewIcon.sprite = null;
        previewIcon.enabled = false;
        nameText.text = "";
        descriptionText.text = "";
    }
}
