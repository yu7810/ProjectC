using System.Collections.Generic;

/// <summary>
/// Interface for UR-exclusive special abilities.
/// Implement Apply() to mutate BattleContext before combat resolution.
/// </summary>
public interface IUrAbility
{
    void Apply(List<EmployeeModel> team, BattleContext ctx);
}
