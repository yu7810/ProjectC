using UnityEngine;

/// <summary>Which logical row this slot belongs to.</summary>
public enum SlotZone { Bench, Deployment, Market }

/// <summary>
/// A single fixed position on the board.
///
/// Place this component on an empty GameObject in the scene.
/// In the Inspector, assign:
///   – Zone and Index
///   – PairedUI: the SlotInfoUI that corresponds to this slot in the Canvas
///
/// OccupyWith/Vacate manage both OccupantId and the paired UI automatically.
/// </summary>
public class BoardSlot : MonoBehaviour
{
    // ── Inspector ──────────────────────────────────────────────────────────────

    [SerializeField] private SlotZone   _zone;
    [SerializeField] private int        _index;
    [SerializeField] private SlotInfoUI _pairedUI;   // Canvas UI panel for this slot

    // ── Public state ───────────────────────────────────────────────────────────

    public SlotZone   Zone      => _zone;
    public int        Index     => _index;
    public SlotInfoUI PairedUI  => _pairedUI;

    public string OccupantId { get; private set; }
    public bool   IsOccupied => !string.IsNullOrEmpty(OccupantId);

    // ── Highlight ──────────────────────────────────────────────────────────────

    private Material _mat;
    private Color    _baseColor;

    private static readonly Color HighlightValid   = new Color(0.4f, 1.0f, 0.4f, 0.8f);
    private static readonly Color HighlightInvalid = new Color(1.0f, 0.3f, 0.3f, 0.8f);

    private void Awake()
    {
        var rend = GetComponent<Renderer>();
        if (rend)
        {
            _mat       = rend.material;
            _baseColor = _mat.color;
        }

        // Ensure a collider exists so DragController can raycast onto slots
        if (!GetComponent<Collider>())
            gameObject.AddComponent<BoxCollider>();
    }

    // ── Occupy / Vacate ────────────────────────────────────────────────────────

    /// <summary>Mark this slot as occupied and populate the paired UI.</summary>
    public void OccupyWith(EmployeeModel model)
    {
        OccupantId = model.id;
        _pairedUI?.Populate(model);
    }

    /// <summary>Legacy: occupies by id only, does not update UI.</summary>
    public void Occupy(string id) => OccupantId = id;

    /// <summary>Clear the occupant and hide the paired UI.</summary>
    public void Vacate()
    {
        OccupantId = string.Empty;
        _pairedUI?.Clear();
    }

    // ── Highlight ──────────────────────────────────────────────────────────────

    /// <param name="on">True to activate, false to restore base colour.</param>
    /// <param name="valid">Green when true, red when false.</param>
    public void SetHighlight(bool on, bool valid = true)
    {
        if (_mat == null) return;
        _mat.color = on ? (valid ? HighlightValid : HighlightInvalid) : _baseColor;
    }
}
