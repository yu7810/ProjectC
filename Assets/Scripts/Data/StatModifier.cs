using System;

public enum EmployeeStatType
{
    Strength,
    Intelligence,
    Dexterity,
    All,          // applies equally to Strength + Intelligence + Dexterity
    Salary,       // percentage modifier on salary
    SuccessRate,
    DeathRate,
    GoldReward,
    ScoreReward
}

[Serializable]
public struct StatModifier
{
    public EmployeeStatType stat;
    public float value;

    public StatModifier(EmployeeStatType stat, float value)
    {
        this.stat  = stat;
        this.value = value;
    }
}
