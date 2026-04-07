using UnityEngine;

[CreateAssetMenu(fileName = "NewOrder", menuName = "RoguePOE/Order Template")]
public class OrderTemplateSO : ScriptableObject
{
    [Header("Info")]
    public string orderName;
    [TextArea] public string description;
    public bool isBossOrder;

    [Header("Thresholds")]
    public int strThreshold;
    public int intThreshold;
    public int dexThreshold;
    public int minEmployees = 1;

    [Header("Base Rates (0-100)")]
    [Range(0, 100)] public float baseSuccessRate = 60f;
    [Range(0, 100)] public float baseDeathRate   = 10f;

    [Header("Rewards")]
    public int rewardGold;
    public int rewardScore;
}
