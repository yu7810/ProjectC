using UnityEngine;

public class CompanySystem : MonoBehaviour
{
    public static CompanySystem Instance { get; private set; }

    [SerializeField] private int _startingGold = 1000;

    public int Gold { get; private set; }

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Initialize() 
    { 
        Gold = _startingGold;
        EventBus.RaiseGoldChanged(Gold);
    }

    /// <summary>Returns true and deducts if funds are sufficient.</summary>
    public bool SpendGold(int amount)
    {
        if (amount < 0 || Gold < amount) return false;
        Gold -= amount;
        EventBus.RaiseGoldChanged(Gold);
        return true;
    }

    public void EarnGold(int amount)
    {
        if (amount < 0) return;
        Gold += amount;
        EventBus.RaiseGoldChanged(Gold);
    }
}
