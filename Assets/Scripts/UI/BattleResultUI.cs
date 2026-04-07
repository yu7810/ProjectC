using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleResultUI : MonoBehaviour
{
    public static BattleResultUI Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _survivedText;
    [SerializeField] private TextMeshProUGUI _killedText;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private TextMeshProUGUI _logText;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Populate(BattleResult result)
    {
        if (_titleText)   _titleText.text   = result.victory ? "任務成功！" : "任務失敗";
        if (_survivedText)_survivedText.text = BuildNameList(result.survivedIds, "存活");
        if (_killedText)  _killedText.text   = BuildNameList(result.killedIds,   "陣亡");
        if (_rewardText)  _rewardText.text   = result.victory
            ? $"獲得: {result.goldEarned} 金 / {result.scoreEarned} 積分"
            : "無報酬";
        if (_logText) _logText.text = result.combatLog;
    }

    private static string BuildNameList(List<string> ids, string label)
    {
        if (ids == null || ids.Count == 0) return $"{label}: 無";
        var names = new List<string>();
        foreach (var id in ids)
            foreach (var e in EmployeeSystem.Instance.Roster)
                if (e.id == id) { names.Add(e.staffName); break; }
        return $"{label}: {string.Join(", ", names)}";
    }

    public void OnConfirmClicked()
    {
        UIManager.Instance.HidePanel("BattleResult");
        // Check game over first
        if (GameManager.Instance.CurrentState == GameState.GameOver) return;
        GameManager.Instance.OnResolutionConfirmed();
    }
}
