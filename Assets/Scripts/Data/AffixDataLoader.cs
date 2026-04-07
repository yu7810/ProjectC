using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Parses affix_base.csv at runtime from Resources/data/affix_base.
/// CSV columns: 編號, 權重, 效果, A(min), A(max), B(min), B(max)
/// Row effectType is inferred from row index (1-based id maps to AffixEffectType ordinal).
/// </summary>
public static class AffixDataLoader
{
    private static List<AffixRecord> _cache;

    public static List<AffixRecord> AllRecords
    {
        get
        {
            if (_cache == null) Load();
            return _cache;
        }
    }

    private static void Load()
    {
        _cache = new List<AffixRecord>();
        TextAsset csv = Resources.Load<TextAsset>("data/affix_base");
        if (csv == null)
        {
            Debug.LogError("[AffixDataLoader] Could not load Resources/data/affix_base.csv");
            return;
        }

        // effectType order matches id 1-12 in the CSV
        AffixEffectType[] typeByIndex = (AffixEffectType[])Enum.GetValues(typeof(AffixEffectType));

        string[] lines = csv.text.Split('\n');
        for (int i = 1; i < lines.Length; i++) // skip header
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            string[] cols = line.Split(',');
            if (cols.Length < 3) continue;

            if (!int.TryParse(cols[0].Trim(), out int id) || id <= 0) continue;
            if (!int.TryParse(cols[1].Trim(), out int weight))        continue;

            var rec = new AffixRecord
            {
                id         = id,
                weight     = weight,
                effectText = cols[2].Trim(),
                aMin       = cols.Length > 3 && float.TryParse(cols[3].Trim(), out float aMin) ? aMin : 0f,
                aMax       = cols.Length > 4 && float.TryParse(cols[4].Trim(), out float aMax) ? aMax : 0f,
                bMin       = cols.Length > 5 && float.TryParse(cols[5].Trim(), out float bMin) ? bMin : 0f,
                bMax       = cols.Length > 6 && float.TryParse(cols[6].Trim(), out float bMax) ? bMax : 0f,
                effectType = (id - 1) < typeByIndex.Length ? typeByIndex[id - 1] : AffixEffectType.StrengthA
            };
            _cache.Add(rec);
        }
        Debug.Log($"[AffixDataLoader] Loaded {_cache.Count} affix records.");
    }

    /// <summary>
    /// Weighted-random draw of <paramref name="count"/> affixes (with replacement).
    /// Each drawn affix gets its A and B values rolled within [min, max].
    /// </summary>
    public static List<AffixInstance> RollAffixes(int count)
    {
        var result = new List<AffixInstance>(count);
        var pool   = AllRecords;
        if (pool.Count == 0 || count <= 0) return result;

        int totalWeight = 0;
        foreach (var r in pool) totalWeight += r.weight;

        for (int i = 0; i < count; i++)
        {
            int roll = UnityEngine.Random.Range(0, totalWeight);
            int acc  = 0;
            foreach (var r in pool)
            {
                acc += r.weight;
                if (roll < acc)
                {
                    float a = UnityEngine.Random.Range(r.aMin, r.aMax);
                    float b = UnityEngine.Random.Range(r.bMin, r.bMax);
                    // Round to integer if range is integer-only
                    a = Mathf.Round(a);
                    b = Mathf.Round(b);
                    result.Add(new AffixInstance(r, a, b));
                    break;
                }
            }
        }
        return result;
    }
}
