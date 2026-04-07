using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RosterRowWidget : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _rarityText;
    [SerializeField] private TextMeshProUGUI _salaryText;
    [SerializeField] private TextMeshProUGUI _fixedText;
    [SerializeField] private TextMeshProUGUI _affixText;
    [SerializeField] private Button          _actionButton;

    [Header("Rarity Colors")]
    [SerializeField] private Color _colorN   = Color.white;
    [SerializeField] private Color _colorR   = new Color(0.4f, 0.7f, 1f);
    [SerializeField] private Color _colorSR  = new Color(0.8f, 0.8f, 0.2f);
    [SerializeField] private Color _colorSSR = new Color(1f,   0.5f, 0.1f);
    [SerializeField] private Color _colorUR  = new Color(1f,   0.2f, 0.8f);

    public string EmployeeId { get; private set; }
    public int    Salary     { get; private set; }

    private static readonly Color FixedColor = new Color(0.7f, 0.7f, 0.7f);

    public void SetInteractable(bool interactable)
    {
        if (_actionButton) _actionButton.interactable = interactable;
    }

    public void Populate(EmployeeModel e, System.Action<string> onAction, bool interactable = true)
    {
        EmployeeId = e.id;
        Salary     = e.salary;

        FillCommon(e);

        if (_actionButton)
        {
            _actionButton.interactable = interactable;
            _actionButton.onClick.RemoveAllListeners();
            _actionButton.onClick.AddListener(() => onAction?.Invoke(EmployeeId));
        }
    }

    private void FillCommon(EmployeeModel e)
    {
        if (_nameText)   _nameText.text    = e.staffName;
        if (_rarityText) { _rarityText.text = e.rarity.ToString(); _rarityText.color = RarityColor(e.rarity); }
        if (_salaryText) _salaryText.text = $"{e.salary}";

        if (_fixedText)
        {
            var parts = new List<string>();
            foreach (var m in e.fixedModifiers)
                parts.Add($"{StatName(m.stat)} {(m.value >= 0 ? "+" : "-")} {System.Math.Abs(m.value)}");
            _fixedText.text  = parts.Count > 0 ? string.Join(" ", parts) : string.Empty;
            _fixedText.color = FixedColor;
        }

        if (_affixText)
        {
            var texts = e.GetAffixDisplayTexts();
            _affixText.text = texts.Count > 0 ? string.Join(" / ", texts) : string.Empty;
        }
    }

    private Color RarityColor(Rarity r)
    {
        switch (r)
        {
            case Rarity.R:   return _colorR;
            case Rarity.SR:  return _colorSR;
            case Rarity.SSR: return _colorSSR;
            case Rarity.UR:  return _colorUR;
            default:         return _colorN;
        }
    }

    private static string StatName(EmployeeStatType t)
    {
        switch (t)
        {
            case EmployeeStatType.Strength:     return "力量";
            case EmployeeStatType.Intelligence: return "智慧";
            case EmployeeStatType.Dexterity:    return "敏捷";
            case EmployeeStatType.All:          return "全能力";
            default:                            return t.ToString();
        }
    }
}
