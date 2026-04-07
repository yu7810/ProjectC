using System.Collections.Generic;
using UnityEngine;

public class EmployeeSystem : MonoBehaviour
{
    public static EmployeeSystem Instance { get; private set; }

    private readonly List<EmployeeModel> _roster = new List<EmployeeModel>();
    public IReadOnlyList<EmployeeModel> Roster => _roster;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void HireEmployee(EmployeeModel model)
    {
        if (model == null || model.isDead) return;
        _roster.Add(model);
        EventBus.RaiseEmployeeHired(model);
    }

    /// <summary>
    /// Deploys an employee and deducts their salary.
    /// Returns false if employee is already deployed, dead, or gold is insufficient.
    /// </summary>
    public bool DeployEmployee(string id)
    {
        var e = Find(id);
        if (e == null || e.isDeployed || e.isDead) return false;
        if (!CompanySystem.Instance.SpendGold(e.salary))  return false;
        e.isDeployed = true;
        return true;
    }

    public void RecallEmployee(string id)
    {
        var e = Find(id);
        if (e != null) e.isDeployed = false;
    }

    public void KillEmployee(string id)
    {
        var e = Find(id);
        if (e == null || e.isDead) return;
        e.isDead       = true;
        e.isDeployed   = false;
        _roster.Remove(e);
        EventBus.RaiseEmployeeDied(e);
    }

    public List<EmployeeModel> GetAvailableEmployees()
    {
        var list = new List<EmployeeModel>();
        foreach (var e in _roster)
            if (!e.isDeployed && !e.isDead) list.Add(e);
        return list;
    }

    /// <summary>Marks employee as deployed without deducting gold (staging for deployment panel).</summary>
    public void StageEmployee(string id)
    {
        var e = Find(id);
        if (e != null && !e.isDead) e.isDeployed = true;
    }

    public List<EmployeeModel> GetDeployedEmployees()
    {
        var list = new List<EmployeeModel>();
        foreach (var e in _roster)
            if (e.isDeployed && !e.isDead) list.Add(e);
        return list;
    }

    private EmployeeModel Find(string id)
    {
        foreach (var e in _roster)
            if (e.id == id) return e;
        return null;
    }
}
