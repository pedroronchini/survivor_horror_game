using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Canal de onde chegam as mensagens.")]
    [SerializeField] private MessageChannel channel;
    [Tooltip("Texto onde a mensagem aparece.")]
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Exibição")]
    [Tooltip("Tempo, em segundos, que a mensagem fica na tela.")]
    [SerializeField, Min(0.5f)] private float displayDuration = 2.5f;

    private float hideTimer;

    private void Awake() => SetTextVisible(false);

    private void OnEnable()
    {
        if (channel == null) return;

        channel.MessageRaised += HandleMessageRaised;
    }

    private void OnDisable()
    {
        if (channel == null) return;

        channel.MessageRaised -= HandleMessageRaised;
    }

    private void Update()
    {
        if (hideTimer <= 0f) return;

        hideTimer -= Time.deltaTime;

        if (hideTimer > 0f) return;

        SetTextVisible(false);
    }

    private void HandleMessageRaised(string message)
    {
        if (messageText == null) return;

        messageText.text = message;
        SetTextVisible(true);
        hideTimer = displayDuration;
    }

    private void SetTextVisible(bool isVisible)
    {
        if (messageText == null) return;

        messageText.enabled = isVisible;
    }
}
