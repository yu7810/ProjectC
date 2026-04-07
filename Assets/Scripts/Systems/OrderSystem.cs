using System.Collections.Generic;
using UnityEngine;

public class OrderSystem : MonoBehaviour
{
    public static OrderSystem Instance { get; private set; }

    private const int PoolSize = 3;

    public List<OrderModel> CurrentPool   { get; private set; } = new List<OrderModel>();
    public OrderModel       SelectedOrder { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void GeneratePool(bool isBossRound)
    {
        CurrentPool.Clear();
        SelectedOrder = null;

        int difficulty = GameManager.Instance.RunManager.PlayerDifficulty;

        if (isBossRound)
        {
            var available = OrderDataLoader.GetAvailable(difficulty, true);
            Shuffle(available);
            int count = Mathf.Min(PoolSize, available.Count);
            for (int i = 0; i < count; i++)
                CurrentPool.Add(new OrderModel(available[i]));
        }
        else
        {
            var available = OrderDataLoader.GetAvailable(difficulty, false);
            Shuffle(available);
            int count = Mathf.Min(PoolSize, available.Count);
            for (int i = 0; i < count; i++)
                CurrentPool.Add(new OrderModel(available[i]));
        }
    }

    public bool SelectOrder(string id)
    {
        foreach (var o in CurrentPool)
        {
            if (o.id == id) { SelectedOrder = o; return true; }
        }
        return false;
    }

    public void ResolveOrder(BattleResult result)
    {
        if (result == null || SelectedOrder == null) return;

        var empSys = EmployeeSystem.Instance;
        foreach (var id in result.killedIds) empSys.KillEmployee(id);

        if (result.victory)
        {
            CompanySystem.Instance.EarnGold(result.goldEarned);
            GameManager.Instance.RunManager.AddScore(result.scoreEarned);
            if (SelectedOrder.isBossOrder)
            {
                GameManager.Instance.RunManager.IncreaseDifficulty();
                GameManager.Instance.RunManager.OnBossOrderCompleted();
                GeneratePool(false);
                OrderSelectionUI.Instance?.Refresh();
            }
            else
            {
                GameManager.Instance.RunManager.OnNormalOrderCompleted();
                GeneratePool(GameManager.Instance.RunManager.IsBossRound());
                OrderSelectionUI.Instance?.Refresh();
            }
        }
        else if (SelectedOrder.isBossOrder)
        {
            GameManager.Instance.RunManager.OnBossOrderCompleted();
            // BOSS failure = game over
            EventBus.RaiseGameOver(GameManager.Instance.RunManager.TotalScore);
            return;
        }
        else
        {
            GameManager.Instance.RunManager.OnNormalOrderCompleted();
            GeneratePool(GameManager.Instance.RunManager.IsBossRound());
            OrderSelectionUI.Instance?.Refresh();
        }

        // Reset market refresh cost before raising event so UI reads correct value
        RecruitmentSystem.Instance.OnNewRound();

        EventBus.RaiseOrderCompleted(SelectedOrder, result);
        SelectedOrder = null;
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
