using UnityEngine;

public class RosterUI : MonoBehaviour
{
    public static RosterUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    /// <summary>Delegates bench display to BoardManager.</summary>
    public void Refresh() => BoardManager.Instance?.RefreshBench();

    public void OnCloseClicked() => UIManager.Instance.HidePanel("Roster");
}

