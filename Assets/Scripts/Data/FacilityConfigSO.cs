using UnityEngine;

public enum FacilityType
{
    TrainingRoom,       // Bonus: stats multiplier (e.g. 1.0 = no bonus, 1.1 = +10%)
    RecruitmentOffice,  // Bonus: market level (int cast of GetBonus)
    RestRoom            // Bonus: death rate reduction percentage points (e.g. 5 = -5%)
}

[CreateAssetMenu(fileName = "NewFacilityConfig", menuName = "RoguePOE/Facility Config")]
public class FacilityConfigSO : ScriptableObject
{
    public FacilityType facilityType;
    public int          maxLevel = 3;
    public int[]        upgradeCosts;   // length = maxLevel, index 0 = cost to reach level 1
    public float[]      bonusValues;    // length = maxLevel+1, index 0 = level 0 (no bonus)
}
