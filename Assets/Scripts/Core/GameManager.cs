using UnityEngine;

public enum GameState
{
    Preparation,
    OrderSelection,
    Deployment,
    Resolution,
    BossWarning,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("System References")]
    public CompanySystem     CompanySystem;
    public EmployeeSystem    EmployeeSystem;
    public RecruitmentSystem RecruitmentSystem;
    public OrderSystem       OrderSystem;
    public FacilitySystem    FacilitySystem;
    public ContractSystem    ContractSystem;
    public RunManager        RunManager;

    public GameState CurrentState { get; private set; }
    private bool _skipNextMarketGenerate;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        Application.targetFrameRate = 60;

        // Initialise static registries
        StaffDataLoader.AllRecords.GetType(); // trigger load
        AffixDataLoader.AllRecords.GetType();  // trigger load
        OrderDataLoader.AllRecords.GetType();  // trigger load
        UrAbilityRegistry.Initialize();
    }

    private void Start()
    {
        StartRun();
    }

    public void StartRun()
    {
        CompanySystem.Initialize();
        RunManager.Initialize();
        RunManager.StartNextRound();
        OrderSystem.GeneratePool(RunManager.IsBossRound());
        RecruitmentSystem.GenerateStartingMarket();
        _skipNextMarketGenerate = true;
        TransitionTo(GameState.Preparation);
        MarketUI.Instance?.Refresh();
    }

    public void AdvanceRound()
    {
        RunManager.StartNextRound();
        TransitionTo(GameState.OrderSelection);
    }

    public void TransitionTo(GameState newState)
    {
        CurrentState = newState;

        switch (newState)
        {
            case GameState.OrderSelection:
                OrderSystem.GeneratePool(RunManager.IsBossRound());
                break;

            case GameState.BossWarning:
                OrderSystem.GeneratePool(true);
                break;

            case GameState.Preparation:
                if (_skipNextMarketGenerate)
                {
                    _skipNextMarketGenerate = false;
                }
                else
                {
                    int marketLevel = FacilitySystem.GetMarketLevel();
                    RecruitmentSystem.GenerateMarket(marketLevel);
                }
                break;
        }

        UIManager.Instance?.SyncToState(newState);
        OrderSelectionUI.Instance?.Refresh();
    }

    public void OnPreparationDone()        => TransitionTo(GameState.OrderSelection);
    public void OnOrderSelected()          => TransitionTo(GameState.Deployment);
    public void OnBossWarningConfirmed()   => TransitionTo(GameState.Deployment);
    public void OnDeploymentConfirmed()    => TransitionTo(GameState.Resolution);
    public void OnResolutionConfirmed()    => AdvanceRound();
    public void OnGameOverConfirmed()      => StartRun();
}
