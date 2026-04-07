using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels (assign in Inspector)")]
    [SerializeField] private GameObject _preparationPanel;
    [SerializeField] private GameObject _orderSelectionPanel;
    [SerializeField] private GameObject _deploymentPanel;
    [SerializeField] private GameObject _battleResultPanel;
    [SerializeField] private GameObject _bossWarningPanel;
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _marketPanel;
    [SerializeField] private GameObject _rosterPanel;
    [SerializeField] private GameObject _facilityPanel;
    [SerializeField] private GameObject _contractPanel;

    private Dictionary<string, GameObject> _registry;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        _registry = new Dictionary<string, GameObject>
        {
            { "Preparation",   _preparationPanel   },
            { "OrderSelection",_orderSelectionPanel },
            { "Deployment",    _deploymentPanel     },
            { "BattleResult",  _battleResultPanel   },
            { "BossWarning",   _bossWarningPanel    },
            { "GameOver",      _gameOverPanel       },
            { "Market",        _marketPanel         },
            { "Roster",        _rosterPanel         },
            { "Facility",      _facilityPanel       },
            { "Contract",      _contractPanel       }
        };
    }

    public void ShowPanel(string name)
    {
        if (_registry.TryGetValue(name, out var panel) && panel != null)
            panel.SetActive(true);
    }

    public void HidePanel(string name)
    {
        if (_registry.TryGetValue(name, out var panel) && panel != null)
            panel.SetActive(false);
    }

    public void HideAll()
    {
        foreach (var kv in _registry)
            if (kv.Value != null) kv.Value.SetActive(false);
    }

    /// <summary>Shows the appropriate panels for the given game state.</summary>
    public void SyncToState(GameState state)
    {
        // Hide overlay-only panels
        HidePanel("BattleResult");
        HidePanel("BossWarning");
        HidePanel("GameOver");

        switch (state)
        {
            case GameState.Preparation:
            case GameState.OrderSelection:
            case GameState.Deployment:
            case GameState.Resolution:
            case GameState.BossWarning:
                ShowPanel("Preparation");
                ShowPanel("OrderSelection");
                ShowPanel("Deployment");
                if (state == GameState.Resolution) ShowPanel("BattleResult");
                if (state == GameState.BossWarning) ShowPanel("BossWarning");
                break;
            case GameState.GameOver:
                HidePanel("Preparation");
                HidePanel("OrderSelection");
                HidePanel("Deployment");
                HidePanel("Market");
                HidePanel("Roster");
                ShowPanel("GameOver");
                break;
        }
    }
}
