using System.Collections.Generic;
using UnityEngine;

public class FacilitySystem : MonoBehaviour
{
    // Maps FacilityType to its column name in build_price.csv.
    // Facilities listed here use CSV-driven costs; others fall back to FacilityConfigSO.
    private static readonly Dictionary<FacilityType, string> _csvColumns =
        new Dictionary<FacilityType, string>
        {
            { FacilityType.RecruitmentOffice, "人力市集" },
        };

    public static FacilitySystem Instance { get; private set; }

    [SerializeField] private FacilityConfigSO _trainingRoomConfig;
    [SerializeField] private FacilityConfigSO _recruitmentOfficeConfig;
    [SerializeField] private FacilityConfigSO _restRoomConfig;

    private Dictionary<FacilityType, FacilityModel>    _facilities;
    private Dictionary<FacilityType, FacilityConfigSO> _configs;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        _facilities = new Dictionary<FacilityType, FacilityModel>
        {
            { FacilityType.TrainingRoom,      new FacilityModel(FacilityType.TrainingRoom) },
            { FacilityType.RecruitmentOffice, new FacilityModel(FacilityType.RecruitmentOffice) },
            { FacilityType.RestRoom,          new FacilityModel(FacilityType.RestRoom) }
        };

        _configs = new Dictionary<FacilityType, FacilityConfigSO>
        {
            { FacilityType.TrainingRoom,      _trainingRoomConfig },
            { FacilityType.RecruitmentOffice, _recruitmentOfficeConfig },
            { FacilityType.RestRoom,          _restRoomConfig }
        };
    }

    /// <summary>
    /// Attempts to upgrade the facility. Returns false if maxLevel or insufficient gold.
    /// </summary>
    public bool UpgradeFacility(FacilityType type)
    {
        if (!_facilities.TryGetValue(type, out var model)) return false;

        int cost = GetUpgradeCost(type);
        if (cost < 0) return false; // maxed or not found

        if (!CompanySystem.Instance.SpendGold(cost)) return false;

        model.currentLevel++;
        EventBus.RaiseFacilityUpgraded(type);
        return true;
    }

    /// <summary>
    /// Returns the bonus value for the current facility level.
    /// TrainingRoom  → stats multiplier (float, e.g. 1.1)
    /// RecruitOffice → market level (int, cast from float)
    /// RestRoom      → death rate reduction in percentage points (e.g. 5f = -5%)
    /// </summary>
    public float GetBonus(FacilityType type)
    {
        if (!_facilities.TryGetValue(type, out var model)) return 0f;
        if (!_configs.TryGetValue(type, out var config) || config == null) return 0f;
        if (config.bonusValues == null || config.bonusValues.Length == 0) return 0f;

        int idx = Mathf.Clamp(model.currentLevel, 0, config.bonusValues.Length - 1);
        return config.bonusValues[idx];
    }

    public int GetMarketLevel() => GetFacilityLevel(FacilityType.RecruitmentOffice);

    public int GetFacilityLevel(FacilityType type) =>
        _facilities.TryGetValue(type, out var m) ? m.currentLevel : 0;

    public int GetUpgradeCost(FacilityType type)
    {
        if (!_facilities.TryGetValue(type, out var model)) return -1;

        // CSV-driven cost takes priority
        if (_csvColumns.TryGetValue(type, out string col))
            return BuildPriceLoader.GetUpgradeCost(col, model.currentLevel);

        // Fallback: FacilityConfigSO
        if (!_configs.TryGetValue(type, out var config) || config == null) return -1;
        if (model.currentLevel >= config.maxLevel) return -1;
        return config.upgradeCosts[model.currentLevel];
    }
}
