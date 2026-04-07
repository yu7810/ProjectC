using System.Collections.Generic;

/// <summary>
/// Maps staffId → IUrAbility.  Populated in GameManager.Awake.
/// </summary>
public static class UrAbilityRegistry
{
    private static readonly Dictionary<int, IUrAbility> _registry = new Dictionary<int, IUrAbility>();

    public static void Register(int staffId, IUrAbility ability) =>
        _registry[staffId] = ability;

    public static IUrAbility Get(int staffId) =>
        _registry.TryGetValue(staffId, out var a) ? a : null;

    public static void Initialize()
    {
        _registry.Clear();
        Register(5,  new UrSparrowAbility());
        Register(10, new UrSnakeAbility());
    }
}
