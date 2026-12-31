using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameplayLock : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Controle da câmera pelo mouse/controle. Se vazio, é buscado na cena.")]
    [SerializeField] private CinemachineInputAxisController cameraInput;

    private const float LockedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    private readonly HashSet<object> owners = new HashSet<object>();
    private InputActionMap playerMap;

    public bool IsLocked => owners.Count > 0;

    private void Awake()
    {
        playerMap = InputSystem.actions.FindActionMap("Player", throwIfNotFound: true);

        if (cameraInput == null)
            cameraInput = FindAnyObjectByType<CinemachineInputAxisController>();
    }

    private void OnDestroy()
    {
        if (!IsLocked) return;

        owners.Clear();
        ApplyLock(false);
    }

    public void Lock(object owner)
    {
        if (!owners.Add(owner)) return;
        ApplyLock(IsLocked);
    }

    public void Unlock(object owner)
    {
        if (!owners.Remove(owner)) return;
        ApplyLock(IsLocked);
    }

    private void ApplyLock(bool isLocked)
    {
        Time.timeScale = isLocked ? LockedTimeScale : NormalTimeScale;

        if (isLocked)
        {
            playerMap.Disable();
        }
        else
        {
            playerMap.Enable();
        }

        if (cameraInput != null)
            cameraInput.enabled = !isLocked;

        ApplyCursor(isLocked);
    }

    private void ApplyCursor(bool isFree)
    {
        Cursor.lockState = isFree ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isFree;
    }
}
