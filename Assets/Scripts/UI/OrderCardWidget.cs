using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OrderCardWidget : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private TextMeshProUGUI _thresholdText;
    [SerializeField] private Button          _selectButton;
    [SerializeField] private GameObject      _selectionFrame;

    public string OrderId { get; private set; }

    public void Populate(OrderModel order)
    {
        OrderId  = order.id;
        var t    = order.record;
        if (_nameText    != null) _nameText.text    = t.isBossOrder ? $"★ {t.orderName}" : t.orderName;
        if (_rewardText  != null) _rewardText.text  = $"報酬: {t.rewardGold}金 / {t.rewardScore}分";
        if (_thresholdText != null)
            _thresholdText.text = $"力量:{t.strThreshold} 智慧:{t.intThreshold} 敏捷:{t.dexThreshold}";

        SetSelected(false);

        _selectButton?.onClick.RemoveAllListeners();
        _selectButton?.onClick.AddListener(() =>
            Object.FindFirstObjectByType<OrderSelectionUI>()?.OnOrderCardClicked(OrderId));
    }

    public void SetSelected(bool selected)
    {
        if (_selectionFrame) _selectionFrame.SetActive(selected);
    }
}
