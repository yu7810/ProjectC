using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeploymentUI : MonoBehaviour
{
    public static DeploymentUI Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI    _totalSalaryText;
    [SerializeField] private TextMeshProUGUI    _successRateText;
    [SerializeField] private TextMeshProUGUI    _deathRateText;
    [SerializeField] private Button             _confirmButton;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (_successRateText) _successRateText.gameObject.SetActive(false);
        if (_deathRateText)   _deathRateText.gameObject.SetActive(false);

        if (BoardManager.Instance != null)
            BoardManager.Instance.OnDeploymentChanged += UpdateUI;

        BoardManager.Instance?.RefreshAll();
    }

    private void OnDisable()
    {
        if (BoardManager.Instance != null)
            BoardManager.Instance.OnDeploymentChanged -= UpdateUI;
    }

    public void Refresh() => UpdateUI();

    private void UpdateUI()
    {
        var deployed = EmployeeSystem.Instance.GetDeployedEmployees();
        int total    = 0;
        foreach (var e in deployed) total += e.salary;

        int  gold         = CompanySystem.Instance.Gold;
        bool hasOrder     = OrderSystem.Instance.SelectedOrder != null;
        int  minNeeded    = hasOrder ? OrderSystem.Instance.SelectedOrder.record.minEmployees : int.MaxValue;
        int  maxAllowed   = hasOrder ? OrderSystem.Instance.SelectedOrder.record.maxEmployees : 0;
        bool canAfford    = total <= gold;
        bool countOk      = deployed.Count >= minNeeded && deployed.Count <= maxAllowed;

        if (_totalSalaryText) _totalSalaryText.text = $"{total}";
        if (_confirmButton)   _confirmButton.interactable = hasOrder && canAfford && countOk;

        // Calculate preview success rate and death rate
        if (hasOrder)
        {
            var order = OrderSystem.Instance.SelectedOrder.record;
            float teamStr = 0f, teamInt = 0f, teamDex = 0f, successRateMod = 0f, deathRateMod = 0f;
            foreach (var e in deployed)
            {
                teamStr += e.stats.strength;
                teamInt += e.stats.intelligence;
                teamDex += e.stats.dexterity;
                foreach (var affix in e.affixes)
                {
                    foreach (var mod in affix.ToModifiers())
                    {
                        switch (mod.stat)
                        {
                            case EmployeeStatType.Strength:     teamStr        += mod.value; break;
                            case EmployeeStatType.Intelligence: teamInt        += mod.value; break;
                            case EmployeeStatType.Dexterity:    teamDex        += mod.value; break;
                            case EmployeeStatType.All:
                                teamStr += mod.value; teamInt += mod.value; teamDex += mod.value; break;
                            case EmployeeStatType.SuccessRate:  successRateMod += mod.value; break;
                            case EmployeeStatType.DeathRate:    deathRateMod   += mod.value; break;
                        }
                    }
                }
            }

            float totalThreshold = order.strThreshold + order.intThreshold + order.dexThreshold;
            float shortfall      = Mathf.Max(0f, order.strThreshold - teamStr)
                                 + Mathf.Max(0f, order.intThreshold - teamInt)
                                 + Mathf.Max(0f, order.dexThreshold - teamDex);
            float successRate = totalThreshold <= 0f
                ? 100f
                : Mathf.Clamp(100f - (shortfall / totalThreshold) * 100f + successRateMod, 0f, 100f);

            float deathReduction = FacilitySystem.Instance.GetBonus(FacilityType.RestRoom);
            float deathRate = Mathf.Clamp(order.baseDeathRate + deathRateMod + shortfall - deathReduction, 0f, 100f);

            if (_successRateText) { _successRateText.gameObject.SetActive(true); _successRateText.text = $"{successRate:0}"; }
            if (_deathRateText)   { _deathRateText.gameObject.SetActive(true);   _deathRateText.text   = $"{deathRate:0}"; }
        }
        else
        {
            if (_successRateText) _successRateText.gameObject.SetActive(false);
            if (_deathRateText)   _deathRateText.gameObject.SetActive(false);
        }
    }

    public void OnConfirmClicked()
    {
        var deployed = EmployeeSystem.Instance.GetDeployedEmployees();
        foreach (var e in deployed)
            CompanySystem.Instance.SpendGold(e.salary);

        float deathReduction = FacilitySystem.Instance.GetBonus(FacilityType.RestRoom);
        var result = CombatSimulator.Simulate(deployed, OrderSystem.Instance.SelectedOrder.record, deathReduction);

        OrderSystem.Instance.ResolveOrder(result);

        Debug.Log($"[戰鬥結果] 勝敗:{(result.victory ? "勝利" : "失敗")}  " +
                  $"死亡數:{result.killedIds.Count}  " +
                  $"金幣獎勵:{result.goldEarned}  " +
                  $"分數獎勵:{result.scoreEarned}");

        Refresh();
    }
}

