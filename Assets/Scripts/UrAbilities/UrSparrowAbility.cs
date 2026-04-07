using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UR Sparrow (id=5): Converts all team Intelligence into Dexterity.
/// teamDex += teamInt; teamInt = 0
/// </summary>
public class UrSparrowAbility : IUrAbility
{
    public void Apply(List<EmployeeModel> team, BattleContext ctx)
    {
        ctx.teamDex += ctx.teamInt;
        ctx.teamInt  = 0f;
        Debug.Log($"[UrSparrow] Converted teamInt to teamDex. New teamDex={ctx.teamDex}");
    }
}
