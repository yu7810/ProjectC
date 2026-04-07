using System;
using UnityEngine;

/// <summary>
/// Handles mouse-driven drag-and-drop for CharacterTokens.
///
/// Attach to the same GameObject as BoardManager.
/// Requires the Main Camera to be tagged "MainCamera".
///
/// A drag is initiated only after the mouse button has been held for at least
/// HoldThreshold seconds (long press), preventing accidental drags on clicks.
/// </summary>
public class DragController : MonoBehaviour
{
    public static DragController Instance { get; private set; }

    /// <summary>Fired when a token is released over a valid target slot.</summary>
    public event Action<CharacterToken, BoardSlot, BoardSlot> OnTokenDropped;

    // ── Tuning ─────────────────────────────────────────────────────────────────

    /// <summary>Seconds the mouse must be held before dragging begins.</summary>
    private const float HoldThreshold = 0.15f;

    /// <summary>Z offset applied while dragging so the token renders in front.</summary>
    private const float DragZOffset = -0.5f;

    // ── State ──────────────────────────────────────────────────────────────────

    private CharacterToken _candidate;    // token under the mouse, not yet confirmed drag
    private float          _holdTimer;

    private CharacterToken _dragging;
    private BoardSlot      _originSlot;
    private BoardSlot      _lastHighlit;

    private Camera _cam;

    // ──────────────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        _cam = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryBeginHold();
        }
        else if (Input.GetMouseButton(0))
        {
            if (_dragging != null)
            {
                DragMove();
            }
            else if (_candidate != null)
            {
                _holdTimer += Time.deltaTime;
                if (_holdTimer >= HoldThreshold)
                    StartDrag();
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (_dragging != null)
                TryDrop();
            else
                CancelHold();   // short click — no drag started
        }
    }

    // ── Hold detection ─────────────────────────────────────────────────────────

    private void TryBeginHold()
    {
        var ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 300f)) return;

        var token = hit.collider.GetComponentInParent<CharacterToken>();
        if (token == null) return;

        _candidate = token;
        _holdTimer = 0f;
    }

    private void StartDrag()
    {
        _dragging   = _candidate;
        _originSlot = _candidate.CurrentSlot;
        _candidate  = null;

        // Notify token so it clears its paired UI
        _dragging.OnDragStart();

        // Lift token in front of everything
        var p = _dragging.transform.position;
        _dragging.transform.position = new Vector3(p.x, p.y, p.z + DragZOffset);
    }

    private void CancelHold()
    {
        _candidate = null;
        _holdTimer = 0f;
    }

    // ── Drag move ──────────────────────────────────────────────────────────────

    private void DragMove()
    {
        float dragZ     = _dragging.transform.position.z;
        float distToCam = dragZ - _cam.transform.position.z;
        var   worldPos  = _cam.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, distToCam));

        _dragging.transform.position = new Vector3(worldPos.x, worldPos.y, dragZ);

        // Highlight slot under cursor
        var slotRay = _cam.ScreenPointToRay(Input.mousePosition);
        BoardSlot hovered = null;
        if (Physics.Raycast(slotRay, out var slotHit, 300f))
            hovered = slotHit.collider.GetComponent<BoardSlot>();

        if (hovered != _lastHighlit)
        {
            if (_lastHighlit != null)
                _lastHighlit.SetHighlight(false);

            if (hovered != null)
            {
                bool valid = IsValidDrop(_originSlot.Zone, hovered.Zone);
                hovered.SetHighlight(true, valid);
            }

            _lastHighlit = hovered;
        }
    }

    // ── Drop ───────────────────────────────────────────────────────────────────

    private void TryDrop()
    {
        if (_lastHighlit != null) { _lastHighlit.SetHighlight(false); _lastHighlit = null; }

        var ray = _cam.ScreenPointToRay(Input.mousePosition);
        BoardSlot target = null;
        if (Physics.Raycast(ray, out var hit, 300f))
            target = hit.collider.GetComponent<BoardSlot>();

        var token  = _dragging;
        var origin = _originSlot;
        _dragging   = null;
        _originSlot = null;

        if (target != null && target != origin && IsValidDrop(origin.Zone, target.Zone))
            OnTokenDropped?.Invoke(token, origin, target);
        else
            token.ReturnToOrigin();   // ReturnToOrigin also calls OnDragCancelled internally
    }

    // ── Validation ─────────────────────────────────────────────────────────────

    private static bool IsValidDrop(SlotZone from, SlotZone to)
    {
        if (from == to)                                                 return true;
        if (from == SlotZone.Bench      && to == SlotZone.Deployment)  return true;
        if (from == SlotZone.Deployment && to == SlotZone.Bench)       return true;
        if (from == SlotZone.Market     && to == SlotZone.Bench)       return true;
        if (from == SlotZone.Market     && to == SlotZone.Deployment)  return true;
        return false;
    }
}
