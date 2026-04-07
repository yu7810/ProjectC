using System;
using System.Collections.Generic;

[Serializable]
public class AffixRecord
{
    public int           id;
    public int           weight;
    public string        effectText;
    public float         aMin;
    public float         aMax;
    public float         bMin;
    public float         bMax;
    public AffixEffectType effectType;
}
