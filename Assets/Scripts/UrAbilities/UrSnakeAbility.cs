using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// UR Snake (id=10): If a Sparrow employee is in the team, devour the first one
/// (mark as killed) and boost success rate by (teamInt * 0.5).
/// The teamInt used is the value BEFORE removal, matching the design spec.
/// </summary>
public class UrSnakeAbility : IUrAbility
{
    private const string SparrowName = "麻雀";

    public void Apply(List<EmployeeModel> team, BattleContext ctx)
    {
        EmployeeModel target = null;
        foreach (var e in team)
        {
            if (e.staffName == SparrowName && !e.isDead)
            {
                target = e;
                break;
            }
        }

        if (target == null) return;

        float boost = ctx.teamInt * 0.5f;
        ctx.finalSuccessRate += boost;
        target.isDead = true;   // devoured — will be included in killedIds by CombatSimulator
        Debug.Log($"[UrSnake] Devoured '{target.staffName}'. SuccessRate +{boost}. New rate={ctx.finalSuccessRate}");
    }
}
