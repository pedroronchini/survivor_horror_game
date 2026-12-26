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

    [Header("Digitalização")]
    [Tooltip("Feixe que desce pelo papel ao abrir.")]
    [SerializeField] private RectTransform scanBeam;
    [Tooltip("Folha por onde o feixe desce.")]
    [SerializeField] private RectTransform paper;
    [Tooltip("Linha mostrada quando a digitalização termina.")]
    [SerializeField] private GameObject savedLine;
    [Tooltip("Tempo, em segundos, para o feixe descer o papel.")]
    [SerializeField, Min(0.1f)] private float scanDuration = 1.2f;

    private InputAction closeAction;
    private bool isOpen;
    private int openedFrame;
    private float scanProgress; // De 0 (topo) a 1 (fim);
    private bool isScanning;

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

        UpdateScan();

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

        StartScan();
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

    private void StartScan()
    {
        if (scanBeam == null || paper == null || savedLine == null) return;

        scanProgress = 0f;
        isScanning = true;

        scanBeam.gameObject.SetActive(true);
        savedLine.SetActive(false);

        MoveBeam(0f);
    }

    private void UpdateScan()
    {
        if (!isScanning) return;

        scanProgress += Time.unscaledDeltaTime / scanDuration;
        MoveBeam(scanProgress);

        if (scanProgress < 1f) return;

        FinishScan();
    }

    private void FinishScan()
    {
        isScanning = false;
        scanBeam.gameObject.SetActive(false);
        savedLine.SetActive(true);
    }

    private void MoveBeam(float progress)
    {
        float endY = -(paper.rect.height - scanBeam.rect.height);
        float y = Mathf.Lerp(0, endY, progress);
        scanBeam.anchoredPosition = new Vector2(scanBeam.anchoredPosition.x, y);
    }
}
