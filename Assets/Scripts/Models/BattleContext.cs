using System.Collections.Generic;

/// <summary>
/// Mutable context passed to IUrAbility.Apply() before combat resolution.
/// Systems modify these floats to affect the final outcome.
/// </summary>
public class BattleContext
{
    public float teamStr;
    public float teamInt;
    public float teamDex;

    public float finalSuccessRate;  // 0-100
    public float deathRate;         // 0-100, computed after success/fail is known

    public List<EmployeeModel> team;

    public BattleContext(float str, float intel, float dex, float successRate, List<EmployeeModel> team)
    {
        this.teamStr          = str;
        this.teamInt          = intel;
        this.teamDex          = dex;
        this.finalSuccessRate = successRate;
        this.team             = team;
    }
}
