using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DocumentReaderUI : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Painel da tela de leitura (fica escondido quando fechado).")]
    [SerializeField] private GameObject panel;
    [Tooltip("Texto do título do documento.")]
    [SerializeField] private TextMeshProUGUI titleText;
    [Tooltip("Texto do corpo do documento.")]
    [SerializeField] private TextMeshProUGUI bodyText;
    [Tooltip("Se vazio, é buscado na cena.")]
    [SerializeField] private GameplayLock gameplayLock;

    private InputAction closeAction;
    private bool isOpen;
    private int openedFrame;

    private void Awake()
    {
        closeAction = InputSystem.actions.FindAction("System/Close", throwIfNotFound: true);

        if (gameplayLock == null)
            gameplayLock = FindAnyObjectByType<GameplayLock>();

        SetPanelVisible(false);
    }

    private void Update()
    {
        if (!isOpen) return;

        if (Time.frameCount == openedFrame) return;

        if (!closeAction.WasPressedThisFrame()) return;

        Close();
    }

    public void Open(DocumentData document)
    {
        if (document == null) return;

        if (titleText != null) titleText.text = document.Title;

        if (bodyText != null) bodyText.text = document.Body;

        isOpen = true;
        openedFrame = Time.frameCount;

        SetPanelVisible(true);

        if (gameplayLock != null) gameplayLock.Lock(this);
    }

    private void Close()
    {
        isOpen = false;

        SetPanelVisible(false);

        if (gameplayLock != null) gameplayLock.Unlock(this);
    }

    private void SetPanelVisible(bool isVisible)
    {
        if (panel == null) return;

        panel.SetActive(isVisible);
    }
}
