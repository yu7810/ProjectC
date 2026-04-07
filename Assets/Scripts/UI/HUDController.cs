using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private Button          _marketButton;

    private void OnEnable()
    {
        EventBus.OnGoldChanged    += OnGoldChanged;
        EventBus.OnScoreChanged   += OnScoreChanged;
        EventBus.OnOrderCompleted += OnOrderCompleted;
        GameManager_OnStateChanged();
    }

    private void OnDisable()
    {
        EventBus.OnGoldChanged    -= OnGoldChanged;
        EventBus.OnScoreChanged   -= OnScoreChanged;
        EventBus.OnOrderCompleted -= OnOrderCompleted;
    }

    public void RefreshMarketButtonState()
    {
        if (_marketButton == null) return;
        bool isPrep = GameManager.Instance != null &&
                      GameManager.Instance.CurrentState == GameState.Preparation;
        _marketButton.interactable = isPrep;
    }

    private void OnGoldChanged(int gold)   => SetText(_goldText,  $"{gold}");
    private void OnScoreChanged(int score) => SetText(_scoreText, $"{score}");
    private void OnOrderCompleted(OrderModel o, BattleResult r) => RefreshMarketButtonState();

    private void GameManager_OnStateChanged() => RefreshMarketButtonState();

    public void OnMarketButtonClicked()
    {
        if (GameManager.Instance.CurrentState != GameState.Preparation) return;
        UIManager.Instance.ShowPanel("Market");
    }

    private static void SetText(TextMeshProUGUI t, string s) { if (t != null) t.text = s; }
}
