using UnityEngine;

[CreateAssetMenu(fileName = "Document", menuName = "Game/Document")]
public class DocumentData : ScriptableObject
{
    [Header("Documento")]
    [Tooltip("Título mostrado no topo da tela de leitura.")]
    [SerializeField] private string title;
    [Tooltip("Texto completo do documento.")]
    [SerializeField, TextArea(8, 20)] private string body;

    public string Title => title;
    public string Body => body;
}
