using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FacilityCardWidget : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _bonusText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button          _upgradeButton;

    private FacilityType _type;

    public void Populate(FacilityType type, FacilitySystem fs)
    {
        _type = type;

        int   level = fs.GetFacilityLevel(type);
        float bonus = fs.GetBonus(type);
        int   cost  = fs.GetUpgradeCost(type);
        bool  maxed = cost < 0;

        if (_nameText)  _nameText.text  = FacilityDisplayName(type);
        if (_levelText) _levelText.text = $"等級 {level}";
        if (_bonusText) _bonusText.text = BonusDescription(type, bonus);
        if (_costText)  _costText.text  = maxed ? "已滿級" : $"升級費用: {cost} 金";

        if (_upgradeButton)
        {
            _upgradeButton.interactable = !maxed && CompanySystem.Instance.Gold >= cost;
            _upgradeButton.onClick.RemoveAllListeners();
            _upgradeButton.onClick.AddListener(OnUpgradeClicked);
        }
    }

    private void OnUpgradeClicked()
    {
        if (FacilitySystem.Instance.UpgradeFacility(_type))
            Populate(_type, FacilitySystem.Instance);
    }

    private static string FacilityDisplayName(FacilityType t)
    {
        switch (t)
        {
            case FacilityType.TrainingRoom:      return "訓練場";
            case FacilityType.RecruitmentOffice: return "招募辦公室";
            case FacilityType.RestRoom:          return "休息室";
            default: return t.ToString();
        }
    }

    private static string BonusDescription(FacilityType t, float bonus)
    {
        switch (t)
        {
            case FacilityType.TrainingRoom:      return $"數值倍率 ×{bonus:0.##}";
            case FacilityType.RecruitmentOffice: return $"市集等級 {(int)bonus}";
            case FacilityType.RestRoom:          return $"死亡率 -{bonus}%";
            default: return $"{bonus}";
        }
    }
}
