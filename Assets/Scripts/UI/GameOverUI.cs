using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _roundText;
    [SerializeField] private Button          _restartButton;

    private void OnEnable()
    {
        if (_titleText) _titleText.text = "公司倒閉";
        if (_scoreText) _scoreText.text = $"{GameManager.Instance.RunManager.TotalScore}";
        if (_roundText) _roundText.text = $"{GameManager.Instance.RunManager.CurrentRound}";
    }

    public void OnRestartClicked()
    {
        UIManager.Instance.HidePanel("GameOver");
        GameManager.Instance.OnGameOverConfirmed();
    }
}
