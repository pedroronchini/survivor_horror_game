using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MenuTabs : MonoBehaviour
{
    [Serializable]
    private class MenuTab
    {
        public Image tab;
        public TextMeshProUGUI label;
        public GameObject page;
    }

    [Header("Abas")]
    [Tooltip("Abas na ordem do cabeçalho: botão, texto e página.")]
    [SerializeField] private MenuTab[] tabs;

    [Header("Cores")]
    [Tooltip("Fundo da aba selecionada.")]
    [SerializeField] private Color activeTabColor = new Color32(230, 223, 207, 255);
    [Tooltip("Fundo das abas não selecionadas.")]
    [SerializeField] private Color inactiveTabColor = new Color32(26, 24, 21, 255);
    [Tooltip("Texto da aba selecionada.")]
    [SerializeField] private Color activeLabelColor = new Color32(8, 8, 7, 255);
    [Tooltip("Texto das abas não selecionadas.")]
    [SerializeField] private Color inactiveLabelColor = new Color32(150, 142, 126, 255);

    private InputAction previousTabAction;
    private InputAction nextTabAction;
    private int currentIndex;

    private void Awake()
    {
        previousTabAction = InputSystem.actions.FindAction("System/PreviousTab", throwIfNotFound: true);
        nextTabAction = InputSystem.actions.FindAction("System/NextTab", throwIfNotFound: true);
    }

    private void Update()
    {
        if (previousTabAction.WasPressedThisFrame())
        {
            ShowTab(currentIndex - 1);
            return;
        }

        if (nextTabAction.WasPressedThisFrame())
        {
            ShowTab(currentIndex + 1);
        }
    }

    public void ShowFirstTab() => ShowTab(0);

    private void ShowTab(int index)
    {
        if (tabs.Length == 0) return;

        currentIndex = (index + tabs.Length) % tabs.Length;

        for (int i = 0; i < tabs.Length; i++)
        {
            ApplyTab(tabs[i], i == currentIndex);
        }

        IMenuPage page = tabs[currentIndex].page.GetComponentInChildren<IMenuPage>();

        if (page != null) page.Focus();
    }

    private void ApplyTab(MenuTab menuTab, bool isActive)
    {
        menuTab.page.SetActive(isActive);
        menuTab.tab.color = isActive ? activeTabColor : inactiveTabColor;
        menuTab.label.color = isActive ? activeLabelColor : inactiveLabelColor;
    }
}
