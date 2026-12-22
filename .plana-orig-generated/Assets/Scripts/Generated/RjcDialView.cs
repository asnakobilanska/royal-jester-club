using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One brass dial: the plate, the crown engraved on it, the rim that lights when the crown
/// finally sits as the seal asks, and - on a jester dial - the crimson bell notch that says
/// this one turns alone.
///
/// The CROWN is what rotates, not the plate, because the plate is a disc and a turning disc
/// shows nothing. A quarter turn clockwise is minus ninety degrees around Z, so the stored
/// rotation count maps straight onto an angle and the two can never drift apart.
///
/// It is a plain class rather than a component on purpose. The chamber owns its dials
/// directly, and a reference held in a field is one that no renaming pass can orphan.
/// </summary>
public sealed class RjcDialView
{
    private const float RimShare = 1.16f;
    private const float BellShare = 0.3f;

    /// <summary>No chevron: nothing is being held.</summary>
    public static int GhostNone { get; } = 0;

    /// <summary>This dial is the one under the finger - it will turn right.</summary>
    public static int GhostForward { get; } = 1;

    /// <summary>This dial is a neighbour of the held one - it will turn left.</summary>
    public static int GhostBack { get; } = 2;

    public RectTransform Rect { get; private set; }

    public int Index { get; private set; }

    private RectTransform _crown;
    private Image _plate;
    private Image _rim;
    private RectTransform _ghostForward;
    private RectTransform _ghostBack;
    private float _angle;

    public RjcDialView Init(RectTransform parent, int index, float centreX, float centreY, float size, int sigil, bool jester)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        this.Index = index;

        RectTransform seat = RjcUi.At(parent, "Dial" + index.ToString(), centreX, centreY, size, size);
        this.Rect = seat;

        RectTransform rimRect = RjcUi.Local(seat, "Rim", 0f, 0f, size * RimShare, size * RimShare);
        this._rim = RjcUi.Plate(rimRect, plate, RjcPalette.WithAlpha(RjcPalette.Gold, 0f), size * RimShare * 0.5f);

        this._plate = RjcUi.Plate(seat, plate, RjcPalette.Warm, size * 0.5f);

        RectTransform face = RjcUi.Local(seat, "Face", 0f, 0f, size * 0.86f, size * 0.86f);
        RjcUi.Plate(face, plate, RjcPalette.Spent, size * 0.43f);

        float crownSize = size * RjcConfig.CrownShare;
        this._crown = RjcUi.Local(seat, "Crown", 0f, 0f, crownSize, crownSize);
        RjcUi.Picture(this._crown, art == null ? null : art.Crown(sigil), RjcPalette.PaleGold);

        if (jester)
        {
            RectTransform bell = RjcUi.Local(seat, "Bell", 0f, size * 0.37f, size * BellShare, size * BellShare * 0.52f);
            RjcUi.Plate(bell, plate, RjcPalette.Crimson, size * BellShare * 0.26f);
        }

        // Two chevrons, both centred on this dial: one is shown when the dial is the one
        // being held, the other when it is a neighbour about to be turned the other way.
        // Putting them on the dial they describe is what makes the linkage legible - a
        // chevron floating between two plates belongs to neither.
        Color ghost = RjcPalette.WithAlpha(RjcPalette.VioletText, 0.95f);
        this._ghostForward = RjcWidgets.TurnGhost(seat, "GhostForward", 0f, 0f, size * 0.5f, true, ghost);
        this._ghostBack = RjcWidgets.TurnGhost(seat, "GhostBack", 0f, 0f, size * 0.5f, false, ghost);
        this.ShowGhost(GhostNone);
        return this;
    }

    /// <summary>Place the crown at a rotation with no animation: how a board opens.</summary>
    public void SetRotation(int rotation)
    {
        this._angle = -90f * rotation;
        RjcUi.SetAngle(this._crown, this._angle);
    }

    /// <summary>The turn itself, which is the one animation a player reads a rule from:
    /// three crowns moving at once IS the linkage, made visible.</summary>
    public System.Collections.IEnumerator Turn(int rotation, float seconds)
    {
        float from = this._angle;
        float to = this.NearestAngle(from, rotation);
        this._angle = -90f * rotation;
        yield return RjcUi.Spin(this._crown, from, to, seconds);
        RjcUi.SetAngle(this._crown, this._angle);
    }

    /// <summary>Turn the SHORT way round. Without this a dial going from three quarters back
    /// to none would spin three quarters backwards, which reads as a different move than the
    /// one the player made.</summary>
    private float NearestAngle(float from, int rotation)
    {
        float target = -90f * rotation;
        while (target - from > 180f)
        {
            target = target - 360f;
        }

        while (from - target > 180f)
        {
            target = target + 360f;
        }

        return target;
    }

    /// <summary>A matched dial gets a gilt rim and a warmer face, so the seal can be read off
    /// the court without comparing angles by eye.</summary>
    public void SetMatched(bool matched)
    {
        if (this._rim != null)
        {
            this._rim.color = RjcPalette.WithAlpha(RjcPalette.Gold, matched ? 0.9f : 0f);
        }

        if (this._plate != null)
        {
            this._plate.color = matched ? RjcPalette.DeepGold : RjcPalette.Warm;
        }
    }

    /// <summary>The chevron shown under a held finger when the linkage preview is on. It
    /// says which way THIS dial is about to go; it changes nothing by itself.</summary>
    public void ShowGhost(int mode)
    {
        this.Toggle(this._ghostForward, mode == GhostForward);
        this.Toggle(this._ghostBack, mode == GhostBack);
    }

    private void Toggle(RectTransform rect, bool on)
    {
        if (rect == null)
        {
            return;
        }

        if (rect.gameObject.activeSelf != on)
        {
            rect.gameObject.SetActive(on);
        }
    }
}
