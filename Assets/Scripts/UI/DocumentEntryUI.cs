using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DocumentEntryUI : MonoBehaviour, ISelectHandler
{
    [Header("Referências")]
    [Tooltip("Nome do documento.")]
    [SerializeField] private TextMeshProUGUI label;

    public DocumentData Document { get; private set; }

    public event Action<DocumentEntryUI> Selected;

    public void Show(DocumentData document)
    {
        Document = document;

        label.text = document.Title;
    }

    public void OnSelect(BaseEventData eventData) => Selected?.Invoke(this);
}
