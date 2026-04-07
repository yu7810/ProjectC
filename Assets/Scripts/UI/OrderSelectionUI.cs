using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderSelectionUI : MonoBehaviour
{
    public static OrderSelectionUI Instance { get; private set; }

    [SerializeField] private Transform          _cardContainer;
    [SerializeField] private OrderCardWidget[]  _cardSlots;   // 3 pre-made card UIs
    [SerializeField] private TextMeshProUGUI    _difficultyText;
    [SerializeField] private TextMeshProUGUI    _stepText;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (OrderSystem.Instance == null || RunManager.Instance == null) return;
        Refresh();
    }

    public void Refresh()
    {
        if (_difficultyText)
            _difficultyText.text = $"{GameManager.Instance.RunManager.PlayerDifficulty}";

        if (_stepText)
        {
            var rm = GameManager.Instance.RunManager;
            _stepText.text = $"{rm.OrdersThisDifficulty}/{rm.CurrentBossInterval}";
        }

        var pool = OrderSystem.Instance.CurrentPool;
        for (int i = 0; i < _cardSlots.Length; i++)
        {
            bool hasOrder = i < pool.Count;
            _cardSlots[i].gameObject.SetActive(hasOrder);
            if (hasOrder) _cardSlots[i].Populate(pool[i]);
        }

        // Re-apply selection highlight after populate resets it
        string selectedId = OrderSystem.Instance.SelectedOrder?.id;
        foreach (var slot in _cardSlots)
            slot.SetSelected(!string.IsNullOrEmpty(selectedId) && slot.OrderId == selectedId);
    }

    public void OnOrderCardClicked(string orderId)
    {
        if (!OrderSystem.Instance.SelectOrder(orderId)) return;

        foreach (var slot in _cardSlots)
            slot.SetSelected(slot.OrderId == orderId);

        UIManager.Instance.HidePanel("OrderSelection");
        GameManager.Instance.OnOrderSelected();
        UIManager.Instance.ShowPanel("Deployment");
        DeploymentUI.Instance?.Refresh();
    }
}

