using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Referências")]
    [FormerlySerializedAs("painel")]
    [Tooltip("Painel do menu de pausa.")]
    [SerializeField] private GameObject pausePanel;
    [Tooltip("Se vazio, é buscado na cena.")]
    [SerializeField] private GameplayLock gameplayLock;

    private InputAction pauseAction;
    private bool isPaused;

    private void Awake()
    {
        pauseAction = InputSystem.actions.FindAction("System/Pause", throwIfNotFound: true);

        if (gameplayLock == null)
            gameplayLock = FindAnyObjectByType<GameplayLock>();
    }

    private void Update()
    {
        if (!pauseAction.WasPressedThisFrame()) return;

        if (!isPaused && gameplayLock != null && gameplayLock.IsLocked) return;

        SetPaused(!isPaused);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;

        if (pausePanel != null)
            pausePanel.SetActive(paused);

        if (gameplayLock != null)
        {
            if (paused)
            {
                gameplayLock.Lock(this);
            }
            else
            {
                gameplayLock.Unlock(this);
            }
        }

        // Libera o cursor para poder clicar no painel enquanto pausado
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
    }
}