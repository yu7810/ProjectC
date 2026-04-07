using UnityEngine;

/// <summary>
/// Applies a contract to modify an employee's random affixes.
/// Contract design is a stub — currently only validates cost.
/// </summary>
public class ContractSystem : MonoBehaviour
{
    public static ContractSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool ApplyContract(EmployeeModel employee, ContractSO contract)
    {
        if (employee == null || contract == null) return false;
        if (!CompanySystem.Instance.SpendGold(contract.cost)) return false;

        // Contract logic stub — extend when contract design is finalised
        Debug.Log($"[ContractSystem] Applied '{contract.contractName}' to {employee.staffName}.");
        return true;
    }
}
