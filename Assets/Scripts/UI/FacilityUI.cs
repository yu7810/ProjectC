using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FacilityUI : MonoBehaviour
{
    [SerializeField] private FacilityCardWidget _trainingCard;
    [SerializeField] private FacilityCardWidget _recruitCard;
    [SerializeField] private FacilityCardWidget _restCard;

    private void OnEnable() => Refresh();

    public void Refresh()
    {
        var fs = FacilitySystem.Instance;
        _trainingCard?.Populate(FacilityType.TrainingRoom,      fs);
        _recruitCard?.Populate (FacilityType.RecruitmentOffice, fs);
        _restCard?.Populate    (FacilityType.RestRoom,          fs);
    }

    public void OnCloseClicked() => UIManager.Instance.HidePanel("Facility");
}

