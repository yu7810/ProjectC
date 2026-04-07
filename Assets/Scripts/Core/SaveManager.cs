using UnityEngine;

/// <summary>Stub save/load system. Structure is JsonUtility-compatible.</summary>
public static class SaveManager
{
    private const string SaveKey = "RoguePOE_Save";

    [System.Serializable]
    public class SaveData
    {
        public int    gold;
        public int    score;
        public int    currentRound;
        // Extend with EmployeeModel[], FacilityModel[] etc. when ready
    }

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static SaveData Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, null);
        if (string.IsNullOrEmpty(json)) return null;
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static void DeleteSave() => PlayerPrefs.DeleteKey(SaveKey);
}
