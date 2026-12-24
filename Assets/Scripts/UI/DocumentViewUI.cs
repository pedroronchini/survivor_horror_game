using TMPro;
using UnityEngine;

public class DocumentViewUI : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Título do documento no papel.")]
    [SerializeField] private TextMeshProUGUI titleText;
    [Tooltip("Texto do documento no papel.")]
    [SerializeField] private TextMeshProUGUI bodyText;
    [Tooltip("Se vazio, é buscado na cena.")]
    [SerializeField] private DocumentListUI list;

    [Header("Textos")]
    [Tooltip("Mostrado quando nenhum documento foi lido ainda.")]
    [SerializeField] private string emptyMessage = "Nenhum documento encontrado.";

    private void Awake()
    {
        if (list == null)
            list = FindAnyObjectByType<DocumentListUI>();
    }

    private void OnEnable()
    {
        if (list == null) return;

        list.SelectionChanged += HandleSelectionChanged;
    }

    private void OnDisable()
    {
        if (list == null) return;

        list.SelectionChanged -= HandleSelectionChanged;
    }

    private void HandleSelectionChanged(DocumentData document)
    {
        if (document == null)
        {
            titleText.text = "";
            bodyText.text = emptyMessage;
            return;
        }

        titleText.text = document.Title;
        bodyText.text = document.Body;
    }
}
