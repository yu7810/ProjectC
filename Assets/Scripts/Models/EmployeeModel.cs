using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EmployeeModel
{
    public string   id;          // GUID
    public int      staffId;     // → StaffRecord.id
    public string   staffName;
    public Rarity   rarity;
    public EmployeeStats stats;
    public int      salary;

    public List<StatModifier>  fixedModifiers = new List<StatModifier>();
    public List<AffixInstance> affixes        = new List<AffixInstance>();

    public bool isDeployed;
    public bool isDead;

    // Number of random affixes by rarity.  UR = 0 (handled by IUrAbility).
    public static int AffixCountForRarity(Rarity r)
    {
        switch (r)
        {
            case Rarity.R:   return 1;
            case Rarity.SR:  return 2;
            case Rarity.SSR: return 3;
            default:         return 0; // N and UR
        }
    }

    /// <summary>
    /// Factory: builds an EmployeeModel from a StaffRecord with a pre-rolled salary and affixes.
    /// fixedModifiers are parsed from StaffRecord.fixedTraitText.
    /// </summary>
    public static EmployeeModel FromRecord(StaffRecord record, int salary, List<AffixInstance> affixes)
    {
        var em = new EmployeeModel
        {
            id             = Guid.NewGuid().ToString(),
            staffId        = record.id,
            staffName      = record.staffName,
            rarity         = record.rarity,
            stats          = EmployeeStats.Default,
            salary         = salary,
            fixedModifiers = StaffDataLoader.ParseFixedTrait(record.fixedTraitText),
            affixes        = affixes ?? new List<AffixInstance>(),
            isDeployed     = false,
            isDead         = false
        };
        ApplyFixedModifiers(em);
        return em;
    }

    private static void ApplyFixedModifiers(EmployeeModel em)
    {
        foreach (var mod in em.fixedModifiers)
            ApplySingleMod(ref em.stats, mod);
    }

    private static void ApplySingleMod(ref EmployeeStats s, StatModifier mod)
    {
        switch (mod.stat)
        {
            case EmployeeStatType.Strength:     s.strength     += mod.value; break;
            case EmployeeStatType.Intelligence: s.intelligence += mod.value; break;
            case EmployeeStatType.Dexterity:    s.dexterity    += mod.value; break;
            case EmployeeStatType.All:
                s.strength     += mod.value;
                s.intelligence += mod.value;
                s.dexterity    += mod.value;
                break;
            // Salary, SuccessRate etc. are handled at combat resolution, not baked into stats
        }
    }

    /// <summary>All affix display texts for UI.</summary>
    public List<string> GetAffixDisplayTexts()
    {
        var list = new List<string>();
        foreach (var a in affixes)
            list.Add(a.GetDisplayText());
        return list;
    }
}
