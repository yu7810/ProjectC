using System.Collections.Generic;
using UnityEngine;

public class RecruitmentSystem : MonoBehaviour
{
    public static RecruitmentSystem Instance { get; private set; }

    private const int PoolSize       = 3;
    private const int BaseRefreshCost = 50;
    private const int RefreshCostStep = 50;

    public List<EmployeeModel> MarketPool { get; private set; } = new List<EmployeeModel>();

    private bool _freeRefreshUsed;
    private int  _refreshCount;       // extra refreshes this round (after free)

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    /// <summary>Called at the start of each Preparation phase to reset refresh cost.</summary>
    public void OnNewRound()
    {
        _freeRefreshUsed = false;
        _refreshCount    = 0;
    }

    public int GetRefreshCost() =>
        _freeRefreshUsed ? BaseRefreshCost + _refreshCount * RefreshCostStep : 0;

    /// <summary>
    /// Regenerates the market pool. Free on first call per round, costs gold afterwards.
    /// Returns false if player can't afford it.
    /// </summary>
    public bool RefreshMarket(int marketLevel)
    {
        int cost = GetRefreshCost();
        if (cost > 0 && !CompanySystem.Instance.SpendGold(cost))
            return false;

        if (!_freeRefreshUsed)
            _freeRefreshUsed = true;
        else
            _refreshCount++;

        GenerateMarket(marketLevel);
        return true;
    }

    public void GenerateStartingMarket()
    {
        MarketPool.Clear();
        var records = StaffDataLoader.GetByRarity(Rarity.R);
        for (int i = 0; i < PoolSize; i++)
        {
            if (records == null || records.Count == 0) break;
            var record = records[Random.Range(0, records.Count)];
            int salary = Random.Range(record.salaryMin, record.salaryMax + 1);
            int affixCount = EmployeeModel.AffixCountForRarity(Rarity.R);
            var affixes = AffixDataLoader.RollAffixes(affixCount);
            MarketPool.Add(EmployeeModel.FromRecord(record, salary, affixes));
        }
    }

    public void GenerateMarket(int marketLevel)
    {
        MarketPool.Clear();

        for (int i = 0; i < PoolSize; i++)
        {
            Rarity rarity = RollRarity(marketLevel);
            var records = StaffDataLoader.GetByRarity(rarity);
            if (records == null || records.Count == 0) { i--; continue; }

            var record = records[Random.Range(0, records.Count)];
            int salary = Random.Range(record.salaryMin, record.salaryMax + 1);
            int affixCount = EmployeeModel.AffixCountForRarity(rarity);
            var affixes = AffixDataLoader.RollAffixes(affixCount);

            MarketPool.Add(EmployeeModel.FromRecord(record, salary, affixes));
        }
    }

    private static Rarity RollRarity(int marketLevel)
    {
        float[] probs = MarketProbabilityLoader.GetProbabilities(marketLevel);
        float roll = Random.Range(0f, 100f);
        float acc  = 0f;
        Rarity[] rarities = { Rarity.N, Rarity.R, Rarity.SR, Rarity.SSR, Rarity.UR };
        for (int i = 0; i < rarities.Length; i++)
        {
            acc += probs[i];
            if (roll < acc) return rarities[i];
        }
        return Rarity.N;
    }

    /// <summary>Returns true if the player has enough gold to buy the employee.</summary>
    public bool CanAfford(string id)
    {
        foreach (var e in MarketPool)
            if (e.id == id) return CompanySystem.Instance.Gold >= e.salary * 3;
        return false;
    }

    /// <summary>
    /// Purchases the employee with the given id from the market pool.
    /// Deducts hireCost (salary for one "sign-on" payment).
    /// </summary>
    public bool PurchaseEmployee(string id)
    {
        EmployeeModel target = null;
        foreach (var e in MarketPool)
            if (e.id == id) { target = e; break; }

        if (target == null) return false;

        // hireCost = 3x salary
        if (!CompanySystem.Instance.SpendGold(target.salary * 3)) return false;

        MarketPool.Remove(target);
        EmployeeSystem.Instance.HireEmployee(target);
        return true;
    }
}
