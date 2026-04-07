using System;
using System.Collections.Generic;
using UnityEngine;

public static class OrderDataLoader
{
    private static List<OrderRecord> _allRecords;

    public static List<OrderRecord> AllRecords
    {
        get { if (_allRecords == null) Load(); return _allRecords; }
    }

    private static void Load()
    {
        _allRecords = new List<OrderRecord>();
        var asset = Resources.Load<TextAsset>("data/order_base");
        if (asset == null)
        {
            Debug.LogError("[OrderDataLoader] order_base.csv not found in Resources/data/");
            return;
        }

        var lines = asset.text.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrEmpty(line)) continue;
            var cols = line.Split(',');
            if (!int.TryParse(Col(cols, 0), out int id)) continue;
            string name = Col(cols, 1);
            if (string.IsNullOrEmpty(name)) continue;

            var rec = new OrderRecord
            {
                id          = id,
                orderName   = name,
                description = Col(cols, 2),
                isBossOrder = Col(cols, 3) == "魔王"
            };

            int.TryParse(Col(cols, 4),  out rec.difficulty);
            int.TryParse(Col(cols, 5),  out rec.weight);
            float.TryParse(Col(cols, 6), out rec.baseDeathRate);
            int.TryParse(Col(cols, 7),  out rec.strThreshold);
            int.TryParse(Col(cols, 8),  out rec.intThreshold);
            int.TryParse(Col(cols, 9),  out rec.dexThreshold);
            int.TryParse(Col(cols, 10), out rec.minEmployees);
            if (rec.minEmployees < 1) rec.minEmployees = 1;
            int.TryParse(Col(cols, 11), out rec.maxEmployees);
            if (rec.maxEmployees < rec.minEmployees) rec.maxEmployees = rec.minEmployees;
            int.TryParse(Col(cols, 12), out rec.rewardGold);
            int.TryParse(Col(cols, 13), out rec.rewardScore);

            // Derive success rate from difficulty
            rec.baseSuccessRate = Math.Max(20f, 80f - (rec.difficulty - 1) * 10f);

            _allRecords.Add(rec);
        }
    }

    /// <summary>Returns all orders with difficulty == currentDifficulty, filtered by type.</summary>
    public static List<OrderRecord> GetAvailable(int currentDifficulty, bool bossOnly)
    {
        var result = new List<OrderRecord>();
        foreach (var rec in AllRecords)
        {
            if (rec.isBossOrder != bossOnly) continue;
            if (rec.difficulty == currentDifficulty) result.Add(rec);
        }
        return result;
    }

    private static string Col(string[] cols, int idx) =>
        idx < cols.Length ? cols[idx].Trim() : string.Empty;
}
