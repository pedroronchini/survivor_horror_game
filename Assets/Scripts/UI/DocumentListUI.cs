using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DocumentListUI : MonoBehaviour, IMenuPage
{
    [Header("Dados")]
    [Tooltip("Documentos lidos (asset PlayerDocuments).")]
    [SerializeField] private DocumentLog documentLog;

    [Header("Linhas")]
    [Tooltip("Prefab de uma linha da lista (EntradaDocumento).")]
    [SerializeField] private DocumentEntryUI entryPrefab;
    [Tooltip("Onde as linhas são criadas (objeto com Vertical Layout Group).")]
    [SerializeField] private Transform container;

    private readonly List<DocumentEntryUI> entries = new List<DocumentEntryUI>();

    public event Action<DocumentData> SelectionChanged;

    private void OnEnable()
    {
        if (documentLog == null) return;

        documentLog.Changed += Rebuild;

        Rebuild();
    }

    private void OnDisable()
    {
        if (documentLog == null) return;

        documentLog.Changed -= Rebuild;
    }

    public void Focus()
    {
        if (entries.Count == 0)
        {
            SelectionChanged?.Invoke(null);
            return;
        }

        EventSystem.current.SetSelectedGameObject(entries[0].gameObject);
    }

    private void Rebuild()
    {
        if (entryPrefab == null || container == null) return;

        ClearEntries();

        foreach (DocumentData document in documentLog.Documents)
        {
            CreateEntry(document);
        }
    }

    private void CreateEntry(DocumentData document)
    {
        DocumentEntryUI entry = Instantiate(entryPrefab, container);
        entry.Show(document);
        entry.Selected += HandleEntrySelected;
        entries.Add(entry);
    }

    private void ClearEntries()
    {
        foreach (DocumentEntryUI entry in entries)
        {
            entry.Selected -= HandleEntrySelected;
            Destroy(entry.gameObject);
        }

        entries.Clear();
    }

    private void HandleEntrySelected(DocumentEntryUI entry) => SelectionChanged?.Invoke(entry.Document);
}
