using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central coordinator for the 3-D board.
///
/// Scene setup:
///   1. Create one GameObject named "BoardManager".
///   2. Attach: BoardManager, DragController, TokenInfoToggle.
///   3. Create three rows of child GameObjects (each with a BoardSlot component):
///        DeployRow  – BoardSlot zone=Deployment, index 0-N, PairedUI assigned
///        BenchRow   – BoardSlot zone=Bench,      index 0-N, PairedUI assigned
///        MarketRow  – BoardSlot zone=Market,     index 0-N, PairedUI assigned
///   4. Assign the slot arrays and token prefab in the Inspector.
///
/// Token positions are determined entirely by each BoardSlot's Transform in the scene.
/// </summary>
public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance { get; private set; }

    // ── Inspector ──────────────────────────────────────────────────────────────

    [Header("Slot Arrays  (assign in Inspector)")]
    [SerializeField] private BoardSlot[] _deploySlots;
    [SerializeField] private BoardSlot[] _benchSlots;
    [SerializeField] private BoardSlot[] _marketSlots;

    [Header("Token Prefab")]
    [SerializeField] private CharacterToken _tokenPrefab;

    // ── Events ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Raised whenever Deployment zone changes (stage/recall).
    /// DeploymentUI subscribes to this to update the stats numbers.
    /// </summary>
    public event Action OnDeploymentChanged;

    // ── Private ────────────────────────────────────────────────────────────────

    // id → live token (covers all zones)
    private readonly Dictionary<string, CharacterToken> _tokens =
        new Dictionary<string, CharacterToken>();

    // ──────────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        if (DragController.Instance != null)
            DragController.Instance.OnTokenDropped += HandleDrop;

        EventBus.OnEmployeeDied   += OnEmployeeDied;
        EventBus.OnOrderCompleted += OnOrderCompleted;
    }

    private void OnDisable()
    {
        if (DragController.Instance != null)
            DragController.Instance.OnTokenDropped -= HandleDrop;

        EventBus.OnEmployeeDied   -= OnEmployeeDied;
        EventBus.OnOrderCompleted -= OnOrderCompleted;
    }

    private void Start()
    {
        // Initial population after all singletons are ready
        RefreshAll();
    }

    // ── Public refresh API ─────────────────────────────────────────────────────

    public void RefreshAll()
    {
        RefreshDeployment();
        RefreshBench();
        RefreshMarket();
    }

    public void RefreshDeployment()
    {
        ClearSlots(_deploySlots);
        var deployed = EmployeeSystem.Instance.GetDeployedEmployees();
        for (int i = 0; i < _deploySlots.Length && i < deployed.Count; i++)
            SpawnToken(deployed[i], _deploySlots[i], false);
    }

    public void RefreshBench()
    {
        ClearSlots(_benchSlots);
        var available = EmployeeSystem.Instance.GetAvailableEmployees();
        for (int i = 0; i < _benchSlots.Length && i < available.Count; i++)
            SpawnToken(available[i], _benchSlots[i], false);
    }

    public void RefreshMarket()
    {
        ClearSlots(_marketSlots);
        var pool = RecruitmentSystem.Instance.MarketPool;
        for (int i = 0; i < _marketSlots.Length && i < pool.Count; i++)
            SpawnToken(pool[i], _marketSlots[i], true);
    }

    // ── Event handlers ─────────────────────────────────────────────────────────

    private void OnEmployeeDied(EmployeeModel e)
    {
        if (!_tokens.TryGetValue(e.id, out var token)) return;
        token.CurrentSlot?.Vacate();
        DestroyToken(token);
    }

    private void OnOrderCompleted(OrderModel order, BattleResult result)
    {
        // Dead employees are already removed via OnEmployeeDied.
        // Reset deployment row and refresh bench (survivors recalled by ResolveOrder).
        RefreshDeployment();
        RefreshBench();
    }

    // ── Drag handler ───────────────────────────────────────────────────────────

    private void HandleDrop(CharacterToken token, BoardSlot from, BoardSlot to)
    {
        if (from.Zone == to.Zone)
        {
            SwapWithinZone(token, from, to);
            return;
        }

        if      (from.Zone == SlotZone.Bench      && to.Zone == SlotZone.Deployment)
            BenchToDeploy(token, from, to);
        else if (from.Zone == SlotZone.Deployment && to.Zone == SlotZone.Bench)
            DeployToBench(token, from, to);
        else if (from.Zone == SlotZone.Market)
            MarketToBoard(token, from, to);
        else
            token.ReturnToOrigin();
    }

    // ── Move logic ─────────────────────────────────────────────────────────────

    /// <summary>Move or swap two tokens within the same zone (no system state change).</summary>
    private void SwapWithinZone(CharacterToken token, BoardSlot from, BoardSlot to)
    {
        if (to.IsOccupied && _tokens.TryGetValue(to.OccupantId, out var other))
        {
            from.Vacate();
            OccupyTokenAt(from, other);
            other.SnapToSlot(from);
        }
        else
        {
            from.Vacate();
        }

        OccupyTokenAt(to, token);
        token.SnapToSlot(to);
    }

    /// <summary>Move a bench token into a deployment slot (stage for battle).</summary>
    private void BenchToDeploy(CharacterToken token, BoardSlot from, BoardSlot to)
    {
        if (to.IsOccupied && _tokens.TryGetValue(to.OccupantId, out var displaced))
        {
            EmployeeSystem.Instance.RecallEmployee(displaced.EmployeeId);
            from.Vacate();
            OccupyTokenAt(from, displaced);
            displaced.SnapToSlot(from);
        }
        else
        {
            from.Vacate();
        }

        EmployeeSystem.Instance.StageEmployee(token.EmployeeId);
        OccupyTokenAt(to, token);
        token.SnapToSlot(to);
        OnDeploymentChanged?.Invoke();
    }

    /// <summary>Move a deploy token back to the bench (recall from battle).</summary>
    private void DeployToBench(CharacterToken token, BoardSlot from, BoardSlot to)
    {
        if (to.IsOccupied && _tokens.TryGetValue(to.OccupantId, out var displaced))
        {
            EmployeeSystem.Instance.StageEmployee(displaced.EmployeeId);
            from.Vacate();
            OccupyTokenAt(from, displaced);
            displaced.SnapToSlot(from);
        }
        else
        {
            from.Vacate();
        }

        EmployeeSystem.Instance.RecallEmployee(token.EmployeeId);
        OccupyTokenAt(to, token);
        token.SnapToSlot(to);
        OnDeploymentChanged?.Invoke();
    }

    /// <summary>Drag a market token to bench or deployment slot to purchase.</summary>
    private void MarketToBoard(CharacterToken token, BoardSlot from, BoardSlot to)
    {
        string buyId = token.EmployeeId;
        bool purchased = RecruitmentSystem.Instance.PurchaseEmployee(buyId);
        if (!purchased)
        {
            token.ReturnToOrigin();
            return;
        }

        // Remove the market token
        from.Vacate();
        DestroyToken(token);

        // The employee is now in the roster (available, not deployed).
        // Place them on the target slot.
        var newModel = FindInRoster(buyId);
        if (newModel != null)
        {
            if (to.IsOccupied)
            {
                // Target occupied — find any free bench slot instead
                var free = FindFreeSlot(_benchSlots);
                if (free != null) SpawnToken(newModel, free, false);
                // else roster is full; token is hired but won't show until a slot frees
            }
            else
            {
                if (to.Zone == SlotZone.Deployment)
                    EmployeeSystem.Instance.StageEmployee(newModel.id);

                SpawnToken(newModel, to, false);
            }
        }

        RefreshMarket();
        OnDeploymentChanged?.Invoke();
    }

    // ── Token lifecycle ────────────────────────────────────────────────────────

    /// <summary>
    /// Occupy a slot with an existing live token, updating the paired UI.
    /// Looks up the EmployeeModel from the EmployeeSystem roster.
    /// </summary>
    private void OccupyTokenAt(BoardSlot slot, CharacterToken token)
    {
        var model = FindInRoster(token.EmployeeId);
        if (model != null) slot.OccupyWith(model);
        else               slot.Occupy(token.EmployeeId);   // fallback (no UI update)
    }

    private void SpawnToken(EmployeeModel model, BoardSlot slot, bool isMarket)
    {
        if (_tokenPrefab == null)
        {
            Debug.LogWarning("[BoardManager] _tokenPrefab is not assigned.");
            return;
        }

        var t = Instantiate(_tokenPrefab, slot.transform.position, Quaternion.identity);

        if (isMarket) t.InitMarket(model, slot);
        else          t.Init(model, slot);

        slot.OccupyWith(model);
        _tokens[model.id] = t;
    }

    private void DestroyToken(CharacterToken token)
    {
        if (token == null) return;
        _tokens.Remove(token.EmployeeId);
        Destroy(token.gameObject);
    }

    private void ClearSlots(BoardSlot[] slots)
    {
        foreach (var slot in slots)
        {
            if (slot.IsOccupied && _tokens.TryGetValue(slot.OccupantId, out var t))
                DestroyToken(t);
            slot.Vacate();
        }
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private static BoardSlot FindFreeSlot(BoardSlot[] slots)
    {
        foreach (var s in slots)
            if (!s.IsOccupied) return s;
        return null;
    }

    /// <summary>Find an employee in the roster by id (available, not deployed).</summary>
    private static EmployeeModel FindInRoster(string id)
    {
        foreach (var e in EmployeeSystem.Instance.GetAvailableEmployees())
            if (e.id == id) return e;
        // Also check deployed (purchase + stage scenario)
        foreach (var e in EmployeeSystem.Instance.GetDeployedEmployees())
            if (e.id == id) return e;
        return null;
    }
}
