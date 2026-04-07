using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Instant combat resolution. Pure math — no coroutines, no MonoBehaviour.
/// </summary>
public static class CombatSimulator
{
    /// <summary>
    /// Resolves a battle and returns the result.
    /// <paramref name="deathReduction"/> is a flat percentage-point reduction applied to each
    /// employee's final death chance (provided by RestRoom facility level).
    /// </summary>
    public static BattleResult Simulate(
        List<EmployeeModel> employees,
        OrderRecord         order,
        float               deathReduction = 0f)
    {
        var result = new BattleResult();
        var log    = new StringBuilder();

        if (employees == null || employees.Count == 0 || order == null)
        {
            result.victory   = false;
            result.combatLog = "No employees deployed or no order.";
            return result;
        }

        // 1. Aggregate team stats (baseStats + fixedModifiers + affixes)
        float teamStr = 0f, teamInt = 0f, teamDex = 0f;
        float successRateMod = 0f, deathRateMod = 0f;
        float goldRewardPct = 0f, scoreRewardPct = 0f;

        foreach (var e in employees)
        {
            teamStr += e.stats.strength;
            teamInt += e.stats.intelligence;
            teamDex += e.stats.dexterity;

            foreach (var affix in e.affixes)
            {
                foreach (var mod in affix.ToModifiers())
                {
                    switch (mod.stat)
                    {
                        case EmployeeStatType.Strength:     teamStr        += mod.value; break;
                        case EmployeeStatType.Intelligence: teamInt        += mod.value; break;
                        case EmployeeStatType.Dexterity:    teamDex        += mod.value; break;
                        case EmployeeStatType.All:
                            teamStr += mod.value; teamInt += mod.value; teamDex += mod.value; break;
                        case EmployeeStatType.SuccessRate:  successRateMod += mod.value; break;
                        case EmployeeStatType.DeathRate:    deathRateMod   += mod.value; break;
                        case EmployeeStatType.GoldReward:   goldRewardPct  += mod.value; break;
                        case EmployeeStatType.ScoreReward:  scoreRewardPct += mod.value; break;
                    }
                }
            }
        }

        log.AppendLine($"Team: STR={teamStr} INT={teamInt} DEX={teamDex}");

        // 2. Build context and trigger UR abilities
        var ctx = new BattleContext(teamStr, teamInt, teamDex, 100f, employees);

        foreach (var e in employees)
        {
            if (e.rarity == Rarity.UR)
            {
                var ability = UrAbilityRegistry.Get(e.staffId);
                ability?.Apply(employees, ctx);
            }
        }

        // Read back potentially mutated values
        teamStr = ctx.teamStr;
        teamInt = ctx.teamInt;
        teamDex = ctx.teamDex;

        // 3. Success rate: shortfall ratio against total threshold
        float totalThreshold = order.strThreshold + order.intThreshold + order.dexThreshold;
        float shortfall      = Mathf.Max(0f, order.strThreshold - teamStr)
                             + Mathf.Max(0f, order.intThreshold - teamInt)
                             + Mathf.Max(0f, order.dexThreshold - teamDex);

        float finalSuccessRate = totalThreshold <= 0f
            ? 100f
            : Mathf.Clamp(100f - (shortfall / totalThreshold) * 100f + successRateMod, 0f, 100f);

        float deathGap = shortfall;

        log.AppendLine($"Shortfall={shortfall}/{totalThreshold} FinalSuccess={finalSuccessRate}%");

        // 4. Roll for victory
        result.victory = Random.value < finalSuccessRate * 0.01f;
        log.AppendLine(result.victory ? "VICTORY" : "FAILURE");

        // 5. Compute death rate
        float baseDeathForThisBattle = result.victory
            ? order.baseDeathRate + deathRateMod + deathGap
            : order.baseDeathRate + deathRateMod + deathGap + 50f;

        float effectiveDeathRate = Mathf.Clamp(baseDeathForThisBattle - deathReduction, 0f, 100f);
        log.AppendLine($"DeathRate={effectiveDeathRate}%");

        // 6. Individual death rolls (skip employees already killed by UR ability)
        foreach (var e in employees)
        {
            if (e.isDead)
            {
                result.killedIds.Add(e.id);
                log.AppendLine($"  {e.staffName} — devoured by UR ability");
                continue;
            }

            if (Random.value < effectiveDeathRate * 0.01f)
            {
                result.killedIds.Add(e.id);
                log.AppendLine($"  {e.staffName} — DIED");
            }
            else
            {
                result.survivedIds.Add(e.id);
                log.AppendLine($"  {e.staffName} — survived");
            }
        }

        // 7. Compute rewards (only on victory)
        if (result.victory)
        {
            result.goldEarned  = Mathf.RoundToInt(order.rewardGold  * (1f + goldRewardPct  * 0.01f));
            result.scoreEarned = Mathf.RoundToInt(order.rewardScore * (1f + scoreRewardPct * 0.01f));
        }

        result.combatLog = log.ToString();
        return result;
    }
}
