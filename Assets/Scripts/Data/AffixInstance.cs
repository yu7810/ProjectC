using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AffixInstance
{
    public AffixRecord record;
    public float       rolledA;
    public float       rolledB;

    public AffixInstance(AffixRecord record, float rolledA, float rolledB)
    {
        this.record  = record;
        this.rolledA = rolledA;
        this.rolledB = rolledB;
    }

    /// <summary>Expands this affix into concrete StatModifiers for combat resolution.</summary>
    public List<StatModifier> ToModifiers()
    {
        var mods = new List<StatModifier>();
        switch (record.effectType)
        {
            case AffixEffectType.StrengthA:
                mods.Add(new StatModifier(EmployeeStatType.Strength, rolledA));
                break;
            case AffixEffectType.IntelligenceA:
                mods.Add(new StatModifier(EmployeeStatType.Intelligence, rolledA));
                break;
            case AffixEffectType.DexterityA:
                mods.Add(new StatModifier(EmployeeStatType.Dexterity, rolledA));
                break;
            case AffixEffectType.StrIntAB:
                mods.Add(new StatModifier(EmployeeStatType.Strength,     rolledA));
                mods.Add(new StatModifier(EmployeeStatType.Intelligence,  rolledB));
                break;
            case AffixEffectType.StrDexAB:
                mods.Add(new StatModifier(EmployeeStatType.Strength,  rolledA));
                mods.Add(new StatModifier(EmployeeStatType.Dexterity, rolledB));
                break;
            case AffixEffectType.IntDexAB:
                mods.Add(new StatModifier(EmployeeStatType.Intelligence, rolledA));
                mods.Add(new StatModifier(EmployeeStatType.Dexterity,    rolledB));
                break;
            case AffixEffectType.AllStatsA:
                mods.Add(new StatModifier(EmployeeStatType.All, rolledA));
                break;
            case AffixEffectType.SalaryPctA:
                mods.Add(new StatModifier(EmployeeStatType.Salary, rolledA));
                break;
            case AffixEffectType.SuccessRateA:
                mods.Add(new StatModifier(EmployeeStatType.SuccessRate, rolledA));
                break;
            case AffixEffectType.DeathRateA:
                mods.Add(new StatModifier(EmployeeStatType.DeathRate, rolledA));
                break;
            case AffixEffectType.GoldRewardPctA:
                mods.Add(new StatModifier(EmployeeStatType.GoldReward, rolledA));
                break;
            case AffixEffectType.ScoreRewardPctA:
                mods.Add(new StatModifier(EmployeeStatType.ScoreReward, rolledA));
                break;
        }
        return mods;
    }

    public string GetDisplayText()
    {
        if (record == null) return string.Empty;
        string text = record.effectText;
        // Replace A / B placeholders with rolled values for display
        // FormatValue returns " + 50" / " - 5" (with leading space), so:
        //   "力量 A" → replace " A" → "力量 + 50"  (correct spacing)
        //   bare "A" fallback for CSVs without leading space
        text = text.Replace(" A", FormatValue(rolledA))
                   .Replace(" B", FormatValue(rolledB))
                   .Replace("A", FormatValue(rolledA))
                   .Replace("B", FormatValue(rolledB));
        return text;
    }

    private static string FormatValue(float v) =>
        v >= 0 ? $" + {v:0.##}" : $" - {System.Math.Abs(v):0.##}";
}
