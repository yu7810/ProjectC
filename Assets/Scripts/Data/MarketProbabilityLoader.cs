using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Parses market_probability.csv from Resources/data/market_probability.
/// CSV columns: 設施等級, N, R, SR, SSR, UR
/// </summary>
public static class MarketProbabilityLoader
{
    // key = market level, value = float[5] probabilities [N, R, SR, SSR, UR]
    private static Dictionary<int, float[]> _table;

    private static void Load()
    {
        _table = new Dictionary<int, float[]>();

        var asset = Resources.Load<TextAsset>("data/market_probability");
        if (asset == null)
        {
            Debug.LogError("[MarketProbabilityLoader] Cannot find Resources/data/market_probability.csv");
            return;
        }

        var lines = asset.text.Split('\n');
        for (int i = 1; i < lines.Length; i++) // skip header
        {
            var line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            var cols = line.Split(',');
            if (cols.Length < 6) continue;

            if (!int.TryParse(cols[0].Trim(), out int level)) continue;

            float[] probs = new float[5];
            for (int j = 0; j < 5; j++)
                float.TryParse(cols[j + 1].Trim(), out probs[j]);

            _table[level] = probs;
        }
    }

    /// <summary>
    /// Returns [N%, R%, SR%, SSR%, UR%] for the given market level.
    /// Falls back to level 0 if the level is not found.
    /// </summary>
    public static float[] GetProbabilities(int marketLevel)
    {
        if (_table == null) Load();

        if (_table.TryGetValue(marketLevel, out var probs))
            return probs;

        // Clamp to max available level
        int maxLevel = int.MinValue;
        foreach (var k in _table.Keys)
            if (k > maxLevel) maxLevel = k;

        if (marketLevel > maxLevel && _table.TryGetValue(maxLevel, out var maxProbs))
            return maxProbs;

        return new float[] { 100f, 0f, 0f, 0f, 0f };
    }
}
