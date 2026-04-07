using System;

[Serializable]
public struct EmployeeStats
{
    public float life;
    public float strength;
    public float intelligence;
    public float dexterity;
    public float range;
    public float critChance;
    public float critDamage;
    public float coolDown;
    public float defense;

    public static EmployeeStats Default => new EmployeeStats
    {
        life        = 100f,
        strength    = 0f,
        intelligence = 0f,
        dexterity   = 0f,
        range       = 1f,
        critChance  = 0f,
        critDamage  = 250f,
        coolDown    = 0f,
        defense     = 0f
    };
}
