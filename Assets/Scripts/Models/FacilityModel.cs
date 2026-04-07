using System;

[Serializable]
public class FacilityModel
{
    public FacilityType facilityType;
    public int          currentLevel;

    public FacilityModel(FacilityType type)
    {
        this.facilityType = type;
        this.currentLevel = 0;
    }
}
