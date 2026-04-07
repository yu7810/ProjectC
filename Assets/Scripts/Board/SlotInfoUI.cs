using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Canvas UI panel paired 1-to-1 with a BoardSlot.
/// Shows the occupying employee's information.
/// Hidden when the slot is empty or when the token is being dragged.
///
/// Prefab structure:
///   SlotInfoUI  [RectTransform + SlotInfoUI]
///     ├─ Background   [Image]
///     ├─ NameText     [TextMeshProUGUI]
///     ├─ SalaryText   [TextMeshProUGUI]
///     ├─ StatsText    [TextMeshProUGUI]
///     └─ AffixText    [TextMeshProUGUI]
///
/// Three zones (Deployment / Bench / Market) all use this same prefab.
/// </summary>
public class SlotInfoUI : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────────────────────────

    [SerializeField] private CanvasGroup      _canvasGroup;   // controls visibility without touching SetActive
    [SerializeField] private TextMeshProUGUI  _nameText;
    [SerializeField] private TextMeshProUGUI  _salaryText;
    [SerializeField] private TextMeshProUGUI  _statsText;
    [SerializeField] private TextMeshProUGUI  _affixText;

    // ── Global registry for Tab-toggle ────────────────────────────────────────

    private static readonly List<SlotInfoUI> AllInstances = new List<SlotInfoUI>();

    /// <summary>
    /// Tab key: show all occupied panels (show=true) or hide all (show=false).
    /// Called by TokenInfoToggle.
    /// </summary>
    public static void SetGlobalShowAll(bool show)
    {
        for (int i = AllInstances.Count - 1; i >= 0; i--)
        {
            if (AllInstances[i] == null) { AllInstances.RemoveAt(i); continue; }
            var panel = AllInstances[i];
            if (!panel._hasContent) continue;

            if (show)
                panel.SetVisible(true);
            else
                // Tab 關閉時，若滑鼠正在指著該格就保留顯示
                panel.SetVisible(panel._hoverVisible);
        }
    }

    // ── State ──────────────────────────────────────────────────────────────────

    private bool _hasContent;   // true when Populate() has been called and not yet cleared
    private bool _hoverVisible; // true while mouse is over the paired token (hover mode)

    // ──────────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        AllInstances.Add(this);
        // Start hidden (alpha only — never touches SetActive)
        SetVisible(false);
    }

    private void OnDestroy()
    {
        AllInstances.Remove(this);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>Fill the panel with employee data and show it.</summary>
    public void Populate(EmployeeModel e)
    {
        _hasContent = true;

        if (_nameText != null)
        {
            _nameText.text  = e.staffName;
            _nameText.color = RarityColor(e.rarity);
        }

        if (_salaryText != null)
            _salaryText.text = $"薪資 {e.salary}";

        if (_statsText != null)
        {
            var parts = new List<string>();
            foreach (var m in e.fixedModifiers)
                parts.Add($"{StatLabel(m.stat)} {(m.value >= 0 ? "+" : "")}{m.value}");
            _statsText.text = parts.Count > 0 ? string.Join("  ", parts) : string.Empty;
        }

        if (_affixText != null)
        {
            var texts = e.GetAffixDisplayTexts();
            _affixText.text = texts.Count > 0 ? string.Join("\n", texts) : string.Empty;
        }

        // Respect current global state
        if (CharacterToken.GlobalShowAll)
            SetVisible(true);
    }

    /// <summary>Clear content and hide the panel.</summary>
    public void Clear()
    {
        _hasContent   = false;
        _hoverVisible = false;
        SetVisible(false);

        if (_nameText   != null) _nameText.text   = string.Empty;
        if (_salaryText != null) _salaryText.text  = string.Empty;
        if (_statsText  != null) _statsText.text   = string.Empty;
        if (_affixText  != null) _affixText.text   = string.Empty;
    }

    /// <summary>Called when hover begins on the paired token (Tab-all OFF only).</summary>
    public void OnHoverEnter()
    {
        _hoverVisible = true;
        if (!_hasContent || CharacterToken.GlobalShowAll) return;
        SetVisible(true);
    }

    /// <summary>Called when hover ends on the paired token.</summary>
    public void OnHoverExit()
    {
        _hoverVisible = false;
        if (CharacterToken.GlobalShowAll) return;
        SetVisible(false);
    }

    // ── Internal ───────────────────────────────────────────────────────────────

    private void SetVisible(bool visible)
    {
        if (_canvasGroup == null) return;
        _canvasGroup.alpha          = visible ? 0.9f : 0f;
        _canvasGroup.blocksRaycasts = visible;
    }

    // ── Rarity / stat helpers (same as RosterRowWidget) ───────────────────────

    private static readonly Color ColN   = Color.white;
    private static readonly Color ColR   = new Color(0.4f, 0.7f, 1.0f);
    private static readonly Color ColSR  = new Color(0.8f, 0.8f, 0.2f);
    private static readonly Color ColSSR = new Color(1.0f, 0.5f, 0.1f);
    private static readonly Color ColUR  = new Color(1.0f, 0.2f, 0.8f);

    private static Color RarityColor(Rarity r)
    {
        switch (r)
        {
            case Rarity.R:   return ColR;
            case Rarity.SR:  return ColSR;
            case Rarity.SSR: return ColSSR;
            case Rarity.UR:  return ColUR;
            default:         return ColN;
        }
    }

    private static string StatLabel(EmployeeStatType s)
    {
        switch (s)
        {
            case EmployeeStatType.Strength:     return "力量";
            case EmployeeStatType.Intelligence: return "智慧";
            case EmployeeStatType.Dexterity:    return "敏捷";
            case EmployeeStatType.All:          return "全能力";
            case EmployeeStatType.SuccessRate:  return "成功率";
            case EmployeeStatType.DeathRate:    return "死亡率";
            default:                            return s.ToString();
        }
    }
}
