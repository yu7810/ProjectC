using UnityEngine;

/// <summary>
/// Listens for Tab key presses and toggles the global info-panel visibility
/// for all live SlotInfoUI instances.
///
/// Attach to the same GameObject as BoardManager.
/// </summary>
public class TokenInfoToggle : MonoBehaviour
{
    public static TokenInfoToggle Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            CharacterToken.SetGlobalShowAll(!CharacterToken.GlobalShowAll);
    }
}
