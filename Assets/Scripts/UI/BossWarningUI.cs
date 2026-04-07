using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossWarningUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _orderNameText;
    [SerializeField] private TextMeshProUGUI _detailText;

    private void OnEnable()
    {
        var pool = OrderSystem.Instance.CurrentPool;
        if (pool.Count > 0)
        {
            var t = pool[0].record;
            if (_orderNameText) _orderNameText.text = $"★ BOSS 訂單：{t.orderName}";
            if (_detailText)    _detailText.text    =
                $"{t.description}\n\n基礎成功率: {t.baseSuccessRate}%  死亡率: {t.baseDeathRate}%\n" +
                $"門檻 力量:{t.strThreshold} 智慧:{t.intThreshold} 敏捷:{t.dexThreshold}\n" +
                $"報酬: {t.rewardGold} 金 / {t.rewardScore} 積分";
        }
    }

    public void OnConfirmClicked()
    {
        OrderSystem.Instance.SelectOrder(OrderSystem.Instance.CurrentPool[0].id);
        UIManager.Instance.HidePanel("BossWarning");
        GameManager.Instance.OnBossWarningConfirmed();
        DeploymentUI.Instance?.Refresh();
    }
}
