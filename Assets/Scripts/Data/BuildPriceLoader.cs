using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Parses Resources/data/build_price.csv.
/// First column = facility level (int).
/// Remaining columns = facility names (e.g. "人力市集"), values = upgrade cost.
/// Row at level N = cost to upgrade FROM level N to N+1.
/// Returns -1 when the level is not in the table (facility is maxed).
/// </summary>
public static class BuildPriceLoader
{
    // colName → (fromLevel → cost)
    private static Dictionary<string, Dictionary<int, int>> _table;

    private static void EnsureLoaded()
    {
        if (_table != null) return;
        _table = new Dictionary<string, Dictionary<int, int>>();

        var asset = Resources.Load<TextAsset>("data/build_price");
        if (asset == null)
        {
            Debug.LogError("[BuildPriceLoader] build_price.csv not found in Resources/data/");
            return;
        }

        var lines = asset.text.Replace("\r\n", "\n").Split('\n');
        if (lines.Length < 2) return;

        // Parse header row: skip column 0 (level index), rest are facility names
        var headers = lines[0].Split(',');
        var colMap = new Dictionary<int, string>(); // column index → facility name
        for (int c = 1; c < headers.Length; c++)
        {
            string name = headers[c].Trim();
            if (string.IsNullOrEmpty(name)) continue;
            _table[name] = new Dictionary<int, int>();
            colMap[c] = name;
        }

        // Parse data rows
        for (int r = 1; r < lines.Length; r++)
        {
            string line = lines[r].Trim();
            if (string.IsNullOrEmpty(line)) continue;

            var cells = line.Split(',');
            if (!int.TryParse(cells[0].Trim(), out int level)) continue;

            foreach (var kv in colMap)
            {
                if (kv.Key >= cells.Length) continue;
                if (int.TryParse(cells[kv.Key].Trim(), out int cost))
                    _table[kv.Value][level] = cost;
            }
        }

        Debug.Log($"[BuildPriceLoader] Loaded {_table.Count} facility column(s).");
    }

    /// <summary>
    /// Returns the cost to upgrade the facility from <paramref name="currentLevel"/> to the next,
    /// or -1 if the level is not present in the table (already maxed or column not found).
    /// </summary>
    public static int GetUpgradeCost(string colName, int currentLevel)
    {
        EnsureLoaded();
        if (!_table.TryGetValue(colName, out var levels)) return -1;
        return levels.TryGetValue(currentLevel, out int cost) ? cost : -1;
    }
}
