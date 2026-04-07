using System;
using System.Collections.Generic;

[Serializable]
public class BattleResult
{
    public bool         victory;
    public List<string> survivedIds = new List<string>();
    public List<string> killedIds   = new List<string>();
    public int          goldEarned;
    public int          scoreEarned;
    public string       combatLog;
}
