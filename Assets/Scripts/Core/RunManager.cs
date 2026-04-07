using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public int CurrentRound     { get; private set; }
    public int TotalScore       { get; private set; }
    public int PlayerDifficulty { get; private set; }

    /// <summary>Number of normal orders before boss per difficulty level. Index = difficulty.</summary>
    [SerializeField] private int[] _bossIntervalPerDifficulty = { 3, 4, 5, 5, 5 };

    private int  _ordersThisDifficulty;  // normal orders completed since last boss
    private bool _pendingBoss;           // boss round is due
    private bool _freeRefreshUsedThisRound;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Initialize()
    {
        CurrentRound           = 0;
        TotalScore             = 0;
        PlayerDifficulty       = 0;
        _ordersThisDifficulty  = 0;
        _pendingBoss           = false;
        EventBus.RaiseScoreChanged(TotalScore);
    }

    public void IncreaseDifficulty()
    {
        PlayerDifficulty++;
        _ordersThisDifficulty = 0;
        _pendingBoss          = false;
    }

    /// <summary>Called after a normal order is completed to advance the boss counter.</summary>
    public void OnNormalOrderCompleted()
    {
        _ordersThisDifficulty++;
        int interval = GetBossInterval(PlayerDifficulty);
        if (_ordersThisDifficulty >= interval)
            _pendingBoss = true;
    }

    /// <summary>Called after boss order is resolved (win or lose) to reset the counter.</summary>
    public void OnBossOrderCompleted()
    {
        _ordersThisDifficulty = 0;
        _pendingBoss          = false;
    }

    public bool IsBossRound() => _pendingBoss;

    public int OrdersThisDifficulty  => _ordersThisDifficulty;
    public int CurrentBossInterval   => GetBossInterval(PlayerDifficulty);

    private int GetBossInterval(int difficulty)
    {
        if (_bossIntervalPerDifficulty == null || _bossIntervalPerDifficulty.Length == 0) return 5;
        int idx = Mathf.Clamp(difficulty, 0, _bossIntervalPerDifficulty.Length - 1);
        return Mathf.Max(1, _bossIntervalPerDifficulty[idx]);
    }

    public void StartNextRound()
    {
        CurrentRound++;
        _freeRefreshUsedThisRound = false;
        RecruitmentSystem.Instance.OnNewRound();
        EventBus.RaiseRoundStarted(CurrentRound);
    }

    public void AddScore(int amount)
    {
        if (amount <= 0) return;
        TotalScore += amount;
        EventBus.RaiseScoreChanged(TotalScore);
    }
}
