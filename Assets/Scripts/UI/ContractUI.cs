using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ContractUI : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown        _employeeDropdown;
    [SerializeField] private TMP_Dropdown        _contractDropdown;
    [SerializeField] private TextMeshProUGUI     _previewText;
    [SerializeField] private TextMeshProUGUI     _costText;
    [SerializeField] private Button              _confirmButton;

    [SerializeField] private ContractSO[]        _allContracts;

    private List<EmployeeModel> _employees = new List<EmployeeModel>();

    private void OnEnable() => Refresh();

    public void Refresh()
    {
        _employees = EmployeeSystem.Instance.GetAvailableEmployees();

        _employeeDropdown.ClearOptions();
        var empOptions = new List<string>();
        foreach (var e in _employees) empOptions.Add($"{e.staffName} ({e.rarity})");
        _employeeDropdown.AddOptions(empOptions);

        _contractDropdown.ClearOptions();
        var cOptions = new List<string>();
        foreach (var c in _allContracts) cOptions.Add($"{c.contractName} - {c.cost}金");
        _contractDropdown.AddOptions(cOptions);

        UpdatePreview();
    }

    public void OnSelectionChanged() => UpdatePreview();

    private void UpdatePreview()
    {
        bool valid = _employees.Count > 0 && _allContracts != null && _allContracts.Length > 0;
        if (!valid) { if (_previewText) _previewText.text = "無可用員工或合約"; return; }

        var contract = _allContracts[_contractDropdown.value];
        if (_costText)    _costText.text    = $"費用: {contract.cost} 金";
        if (_previewText) _previewText.text = contract.description;
        if (_confirmButton)
            _confirmButton.interactable = CompanySystem.Instance.Gold >= contract.cost;
    }

    public void OnConfirmClicked()
    {
        if (_employees.Count == 0) return;
        var employee = _employees[_employeeDropdown.value];
        var contract = _allContracts[_contractDropdown.value];
        ContractSystem.Instance.ApplyContract(employee, contract);
        Refresh();
    }

    public void OnCloseClicked() => UIManager.Instance.HidePanel("Contract");
}
