using System.Collections;
using UnityEngine;

/// <summary>
/// A 3-D token representing one employee on the board.
///
/// Prefab structure:
///   CharacterToken  [CharacterToken + CapsuleCollider (auto)]
///     └─ ModelRoot  [empty Transform — attach your 3-D model here as a child]
///
/// All employee information is displayed by the paired SlotInfoUI (Canvas), NOT
/// on the token itself.  The token handles:
///   – 3-D position (SnapToSlot / ReturnToOrigin lerp)
///   – Hover detection  → forwards to CurrentSlot.PairedUI
///   – Drag state       → tells PairedUI to Hide while dragging
///   – GlobalShowAll flag (set by TokenInfoToggle via Tab)
/// </summary>
public class CharacterToken : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────────────────────────

    [Header("Model")]
    [SerializeField] private Transform _modelRoot;

    // ── Public state ───────────────────────────────────────────────────────────

    public string    EmployeeId    { get; private set; }
    public bool      IsMarketToken { get; private set; }
    public BoardSlot CurrentSlot   { get; private set; }

    // ── Global Tab-toggle flag (read by SlotInfoUI) ────────────────────────────

    public static bool GlobalShowAll { get; private set; }

    /// <summary>Called by TokenInfoToggle on Tab press.</summary>
    public static void SetGlobalShowAll(bool show)
    {
        GlobalShowAll = show;
        SlotInfoUI.SetGlobalShowAll(show);
    }

    // ── Private ────────────────────────────────────────────────────────────────

    private EmployeeModel _model;
    private Coroutine     _snapRoutine;

    // ──────────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (_modelRoot == null)
        {
            var mr = new GameObject("ModelRoot").transform;
            mr.SetParent(transform, false);
            _modelRoot = mr;
        }

        if (GetComponent<Collider>() == null)
            gameObject.AddComponent<CapsuleCollider>();
    }

    // ── Initialisation ─────────────────────────────────────────────────────────

    public void Init(EmployeeModel model, BoardSlot slot)
    {
        _model        = model;
        EmployeeId    = model.id;
        IsMarketToken = false;
        CurrentSlot   = slot;
    }

    public void InitMarket(EmployeeModel model, BoardSlot slot)
    {
        Init(model, slot);
        IsMarketToken = true;
    }

    // ── Hover → paired UI ─────────────────────────────────────────────────────

    // ── Drag helpers (called by DragController) ────────────────────────────────

    /// <summary>Hide the paired UI and disable colliders while drag is in progress.</summary>
    public void OnDragStart()
    {
        CurrentSlot?.PairedUI?.Clear();
        SetCollidersEnabled(false);
    }

    /// <summary>
    /// Restore the paired UI after a failed drag (token returned to origin).
    /// </summary>
    public void OnDragCancelled()
    {
        SetCollidersEnabled(true);
        if (_model != null)
            CurrentSlot?.PairedUI?.Populate(_model);
    }

    /// <summary>Called by DragController after a successful drop.</summary>
    public void OnDragDropped()
    {
        SetCollidersEnabled(true);
    }

    private void SetCollidersEnabled(bool enabled)
    {
        foreach (var col in GetComponentsInChildren<Collider>(true))
            col.enabled = enabled;
    }

    // ── Movement ───────────────────────────────────────────────────────────────

    private const float SlotYOffset = 0.64f;

    public static Vector3 TokenPositionFor(BoardSlot slot)
    {
        var p = slot.transform.position;
        return new Vector3(p.x, p.y + SlotYOffset, p.z);
    }

    public void SnapToSlot(BoardSlot slot)
    {
        CurrentSlot = slot;
        if (_snapRoutine != null) StopCoroutine(_snapRoutine);
        _snapRoutine = StartCoroutine(LerpTo(TokenPositionFor(slot), 0.12f));
    }

    public void ReturnToOrigin()
    {
        if (_snapRoutine != null) StopCoroutine(_snapRoutine);
        _snapRoutine = StartCoroutine(LerpTo(TokenPositionFor(CurrentSlot), 0.12f));
        OnDragCancelled();
    }

    private IEnumerator LerpTo(Vector3 target, float duration)
    {
        var   start = transform.position;
        float t     = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.position = Vector3.Lerp(start, target,
                Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
            yield return null;
        }
        transform.position = target;
    }

}
