using UnityEngine;

public class ReadableDocument : MonoBehaviour, IInteractable
{
    [Header("Documento")]
    [Tooltip("Documento mostrado ao interagir.")]
    [SerializeField] private DocumentData document;

    [Header("Registro")]
    [Tooltip("Documentos lidos (asset PlayerDocuments).")]
    [SerializeField] private DocumentLog documentLog;

    private DocumentReaderUI reader;

    private void Awake()
    {
        reader = FindAnyObjectByType<DocumentReaderUI>();
    }

    public void Interact()
    {
        if (reader == null) return;

        if (documentLog != null) documentLog.Register(document);

        reader.Open(document);
    }
}
