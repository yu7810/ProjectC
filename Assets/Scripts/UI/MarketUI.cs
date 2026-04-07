using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MarketUI : MonoBehaviour
{
    public static MarketUI Instance { get; private set; }

    [SerializeField] private Button           _refreshButton;
    [SerializeField] private TextMeshProUGUI  _refreshCostText;
    [SerializeField] private TextMeshProUGUI  _buildLevelText;
    [SerializeField] private TextMeshProUGUI  _buildLevelUpPriceText;
    [SerializeField] private Button           _buildLevelUpButton;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (RecruitmentSystem.Instance == null) return;
        EventBus.OnGoldChanged    += OnGoldChanged;
        EventBus.OnOrderCompleted += OnOrderCompleted;
        Refresh();
    }

    private void OnDisable()
    {
        EventBus.OnGoldChanged    -= OnGoldChanged;
        EventBus.OnOrderCompleted -= OnOrderCompleted;
    }

    private void OnOrderCompleted(OrderModel order, BattleResult result)
    {
        UpdateRefreshButton();
    }

    private void OnGoldChanged(int gold)
    {
        UpdateRefreshButton();
        UpdateBuildLevelUI();
    }

    /// <summary>Delegates market token spawning to BoardManager; updates button states.</summary>
    public void Refresh()
    {
        BoardManager.Instance?.RefreshMarket();
        UpdateRefreshButton();
        UpdateBuildLevelUI();
    }

    private void UpdateRefreshButton()
    {
        int cost = RecruitmentSystem.Instance.GetRefreshCost();
        if (_refreshCostText) _refreshCostText.text = cost == 0 ? "免費" : $"{cost}";
        if (_refreshButton)
            _refreshButton.interactable = cost == 0 || CompanySystem.Instance.Gold >= cost;
    }

    public void OnRefreshClicked()
    {
        int level = FacilitySystem.Instance.GetMarketLevel();
        RecruitmentSystem.Instance.RefreshMarket(level);
        Refresh();
    }

    private void UpdateBuildLevelUI()
    {
        int level = FacilitySystem.Instance.GetFacilityLevel(FacilityType.RecruitmentOffice);
        int cost  = FacilitySystem.Instance.GetUpgradeCost(FacilityType.RecruitmentOffice);

        if (_buildLevelText)         _buildLevelText.text = level.ToString();
        if (_buildLevelUpPriceText)  _buildLevelUpPriceText.text = cost >= 0 ? cost.ToString() : "MAX";
        if (_buildLevelUpButton)     _buildLevelUpButton.interactable = cost >= 0 && CompanySystem.Instance.Gold >= cost;
    }

    public void OnBuildLevelUpClicked()
    {
        if (FacilitySystem.Instance.UpgradeFacility(FacilityType.RecruitmentOffice))
            UpdateBuildLevelUI();
    }

    public void OnCloseClicked() => UIManager.Instance.HidePanel("Market");
}

