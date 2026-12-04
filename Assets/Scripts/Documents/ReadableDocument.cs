using UnityEngine;

public class ReadableDocument : MonoBehaviour, IInteractable
{
    [Header("Documento")]
    [Tooltip("Documento mostrado ao interagir.")]
    [SerializeField] private DocumentData document;

    private DocumentReaderUI reader;

    private void Awake()
    {
        reader = FindAnyObjectByType<DocumentReaderUI>();
    }

    public void Interact()
    {
        if (reader == null) return;

        reader.Open(document);
    }
}
