using System;

public enum Rarity { N, R, SR, SSR, UR }

[Serializable]
public class StaffRecord
{
    public int    id;
    public string staffName;
    public Rarity rarity;
    public int    salaryMin;
    public int    salaryMax;
    public string fixedTraitText;                 // e.g. "敏捷 + 5"
    public string[] specialTraitTexts = new string[3]; // UR special ability text (columns 7-9)
}
