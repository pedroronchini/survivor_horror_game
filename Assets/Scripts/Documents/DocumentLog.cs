using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DocumentLog", menuName = "Game/Document Log")]
public class DocumentLog : ScriptableObject
{
    // Estado de runtime: não é serializado, então jogar no Editor não altera o asset
    [NonSerialized] private readonly List<DocumentData> documents = new List<DocumentData>();

    public IReadOnlyList<DocumentData> Documents => documents;
    public event Action Changed;

    public void Clear()
    {
        documents.Clear();
        Changed?.Invoke();
    }

    public void Register(DocumentData document)
    {
        if (document == null) return;

        if (documents.Contains(document)) return;

        documents.Add(document);
        Changed?.Invoke();
    }

    public int IndexOf(DocumentData document) => documents.IndexOf(document);
}
