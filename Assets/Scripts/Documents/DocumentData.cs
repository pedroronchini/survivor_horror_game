using UnityEngine;

[CreateAssetMenu(fileName = "Document", menuName = "Game/Document")]
public class DocumentData : ScriptableObject
{
    [Header("Documento")]
    [Tooltip("Título mostrado no topo da tela de leitura.")]
    [SerializeField] private string title;
    [Tooltip("Texto completo do documento.")]
    [SerializeField, TextArea(8, 20)] private string body;

    [Header("Digitalização")]
    [Tooltip("Onde o documento foi encontrado. Ex: Pensão · Quarto 2.")]
    [SerializeField] private string location;
    [Tooltip("Tipo do documento. Ex: Carta, Bilhete, Relatório.")]
    [SerializeField] private string category;

    public string Title => title;
    public string Body => body;
    public string Location => location;
    public string Category => category;
}
