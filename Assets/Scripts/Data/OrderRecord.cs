using System;

[Serializable]
public class OrderRecord
{
    public int    id;
    public string orderName;
    public string description;
    public bool   isBossOrder;
    public int    difficulty;
    public int    weight;
    public int    strThreshold;
    public int    intThreshold;
    public int    dexThreshold;
    public int    minEmployees;
    public int    maxEmployees;

    // Derived from difficulty at load time
    public float  baseSuccessRate;
    public float  baseDeathRate;
    public int    rewardGold;
    public int    rewardScore;
}
