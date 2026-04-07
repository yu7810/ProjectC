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

    [Header("Drag Settings")]
    [Tooltip("World-space Y the token is locked to while being dragged.")]
    [SerializeField] private float _dragY = -3.5f;

    // ── State ──────────────────────────────────────────────────────────────────

    private CharacterToken _candidate;    // token under the mouse, not yet confirmed drag
    private float          _holdTimer;

    private CharacterToken _dragging;
    private BoardSlot      _originSlot;
    private BoardSlot      _lastHighlit;
    private CharacterToken _hoveredToken; // token currently under mouse (no drag)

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

        // Hover detection (only when not dragging)
        if (_dragging == null)
            UpdateHover();
    }

    private void UpdateHover()
    {
        var ray = _cam.ScreenPointToRay(Input.mousePosition);
        CharacterToken hit = null;
        if (Physics.Raycast(ray, out var hitInfo, 300f))
            hit = hitInfo.collider.GetComponentInParent<CharacterToken>();

        if (hit == _hoveredToken) return;

        _hoveredToken?.CurrentSlot?.PairedUI?.OnHoverExit();
        _hoveredToken = hit;
        _hoveredToken?.CurrentSlot?.PairedUI?.OnHoverEnter();
    }

    // ── Hold detection ─────────────────────────────────────────────────────────

    private void TryBeginHold()
    {
        var ray = _cam.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out var hit, 300f)) return;

        var token = hit.collider.GetComponentInParent<CharacterToken>();
        if (token == null) return;

        // Block drag if this is a market token the player cannot afford
        if (token.IsMarketToken && !RecruitmentSystem.Instance.CanAfford(token.EmployeeId))
            return;

        _candidate = token;
        _holdTimer = 0f;
    }

    private void StartDrag()
    {
        _dragging   = _candidate;
        _originSlot = _candidate.CurrentSlot;
        _candidate  = null;

        // Clear hover before drag takes over
        if (_hoveredToken != null)
        {
            _hoveredToken.CurrentSlot?.PairedUI?.OnHoverExit();
            _hoveredToken = null;
        }

        // Notify token so it clears its paired UI
        _dragging.OnDragStart();

        // Move token to drag layer
        var p = _dragging.transform.position;
        _dragging.transform.position = new Vector3(p.x, _dragY, p.z);
    }

    private void CancelHold()
    {
        _candidate = null;
        _holdTimer = 0f;
    }

    // ── Drag move ──────────────────────────────────────────────────────────────

    private void DragMove()
    {
        // 射線與 Y = _dragY 水平面求交點，適用傾斜鏡頭
        var ray = _cam.ScreenPointToRay(Input.mousePosition);
        float t = (_dragY - ray.origin.y) / ray.direction.y;
        if (t > 0f)
        {
            var worldPos = ray.origin + t * ray.direction;
            _dragging.transform.position = new Vector3(worldPos.x, _dragY, worldPos.z);
        }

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
        {
            token.OnDragDropped();
            OnTokenDropped?.Invoke(token, origin, target);
        }
        else
            token.ReturnToOrigin();   // ReturnToOrigin also calls OnDragCancelled internally
    }

    // ── Validation ─────────────────────────────────────────────────────────────

    private static bool IsValidDrop(SlotZone from, SlotZone to)
    {
        if (to == SlotZone.Market)                                      return false;
        if (from == to)                                                 return true;
        if (from == SlotZone.Bench      && to == SlotZone.Deployment)  return true;
        if (from == SlotZone.Deployment && to == SlotZone.Bench)       return true;
        if (from == SlotZone.Market     && to == SlotZone.Bench)       return true;
        return false;
    }
}
