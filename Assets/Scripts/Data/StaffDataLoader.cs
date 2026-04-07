using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Parses staff_base.csv at runtime from Resources/data/staff_base.
/// CSV columns: 編號, 名稱, 稀有度, 薪水 min, 薪水 max, 固定詞, 特殊詞 1, 特殊詞 2, 特殊詞 3
/// </summary>
public static class StaffDataLoader
{
    private static List<StaffRecord> _cache;
    private static Dictionary<int, StaffRecord> _byId;

    public static List<StaffRecord> AllRecords
    {
        get { if (_cache == null) Load(); return _cache; }
    }

    private static void Load()
    {
        _cache = new List<StaffRecord>();
        _byId  = new Dictionary<int, StaffRecord>();

        TextAsset csv = Resources.Load<TextAsset>("data/staff_base");
        if (csv == null)
        {
            Debug.LogError("[StaffDataLoader] Could not load Resources/data/staff_base.csv");
            return;
        }

        string[] lines = csv.text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(',');
            if (cols.Length < 6)  continue;
            if (!int.TryParse(cols[0].Trim(), out int id) || id <= 0) continue;

            string rarityStr = cols[2].Trim().ToUpperInvariant();
            if (!Enum.TryParse(rarityStr, out Rarity rarity)) continue;

            int.TryParse(cols[3].Trim(), out int salMin);
            int.TryParse(cols[4].Trim(), out int salMax);

            var rec = new StaffRecord
            {
                id             = id,
                staffName      = cols[1].Trim(),
                rarity         = rarity,
                salaryMin      = salMin,
                salaryMax      = salMax,
                fixedTraitText = cols[5].Trim(),
                specialTraitTexts = new string[3]
            };
            if (cols.Length > 6) rec.specialTraitTexts[0] = cols[6].Trim();
            if (cols.Length > 7) rec.specialTraitTexts[1] = cols[7].Trim();
            if (cols.Length > 8) rec.specialTraitTexts[2] = cols[8].Trim();

            _cache.Add(rec);
            _byId[id] = rec;
        }
        Debug.Log($"[StaffDataLoader] Loaded {_cache.Count} staff records.");
    }

    public static StaffRecord GetById(int id)
    {
        if (_byId == null) Load();
        return _byId.TryGetValue(id, out var r) ? r : null;
    }

    public static List<StaffRecord> GetByRarity(Rarity rarity)
    {
        var result = new List<StaffRecord>();
        foreach (var r in AllRecords)
            if (r.rarity == rarity) result.Add(r);
        return result;
    }

    /// <summary>
    /// Parses a fixed trait text such as "敏捷 + 5" or "智慧 + 5" into a list of StatModifiers.
    /// Supports: 力量, 智慧, 敏捷, 全能力.
    /// </summary>
    public static List<StatModifier> ParseFixedTrait(string text)
    {
        var mods = new List<StatModifier>();
        if (string.IsNullOrWhiteSpace(text)) return mods;

        // Normalize: remove spaces around +/-
        string t = text.Replace(" ", "");

        // Determine stat
        EmployeeStatType? stat = null;
        string valueStr = null;

        if (t.StartsWith("力量"))       { stat = EmployeeStatType.Strength;     valueStr = t.Substring(2); }
        else if (t.StartsWith("智慧"))  { stat = EmployeeStatType.Intelligence; valueStr = t.Substring(2); }
        else if (t.StartsWith("敏捷"))  { stat = EmployeeStatType.Dexterity;    valueStr = t.Substring(2); }
        else if (t.StartsWith("全能力")) { stat = EmployeeStatType.All;          valueStr = t.Substring(3); }

        if (stat == null || valueStr == null) return mods;

        // Remove leading '+' for positive numbers
        valueStr = valueStr.TrimStart('+');
        if (float.TryParse(valueStr, out float val))
            mods.Add(new StatModifier(stat.Value, val));

        return mods;
    }
}
