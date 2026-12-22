using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The sealed door: the brass panel, the ward crests fixed to it, and the bolts that slide
/// out as the sequence is struck.
///
/// The crests are the TARGETS of the second phase, so they are real keys registered with the
/// router. They are deliberately dark and unresponsive while the court is still being turned
/// - a door that answers taps before the seal is broken teaches the wrong order of play.
/// </summary>
public sealed class RjcDoorView
{
    private const float BoltWidth = 96f;
    private const float BoltHeight = 26f;
    private const float BoltDrop = 96f;
    private const float CrestInset = 22f;

    private Image[] _crests;
    private Image[] _bolts;
    private RjcKey[] _keys;
    private RectTransform _panel;

    public RectTransform Panel
    {
        get { return this._panel; }
    }

    public RjcDoorView Init(RectTransform parent, RjcChamberSpec spec, System.Action<int> onStrike)
    {
        RjcArt art = RjcArt.Instance;
        int wards = spec.Wards;
        this._panel = RjcUi.At(parent, "Door", RjcConfig.CanvasHalf,
            RjcConfig.DoorTop + RjcConfig.DoorHeight * 0.5f, RjcConfig.DoorWidth, RjcConfig.DoorHeight);
        RectTransform body = RjcWidgets.Well(this._panel, 34f);

        RectTransform band = RjcUi.Node(body, "Band");
        band.anchorMin = new Vector2(0f, 1f);
        band.anchorMax = new Vector2(1f, 1f);
        band.pivot = new Vector2(0.5f, 1f);
        band.offsetMin = new Vector2(0f, -48f);
        band.offsetMax = new Vector2(0f, 0f);
        RjcUi.Fill(band, RjcPalette.WithAlpha(RjcPalette.Gold, 0.4f));

        this._crests = new Image[wards];
        this._bolts = new Image[wards];
        this._keys = new RjcKey[wards];
        float crestY = RjcConfig.WardCrestCentre - RjcConfig.DoorTop;
        for (int door = 0; door < wards; door++)
        {
            int captured = door;
            float x = RjcConfig.WardX(wards, door) - (RjcConfig.CanvasHalf - RjcConfig.DoorWidth * 0.5f);
            RectTransform seat = RjcUi.At(this._panel, "Ward" + door.ToString(), x, crestY,
                RjcConfig.WardCrestSize, RjcConfig.WardCrestSize);
            this._crests[door] = RjcUi.Plate(seat, art == null ? null : art.Plate, RjcPalette.Spent, 24f);

            RectTransform mark = RjcUi.Stretch(seat, "Crown", CrestInset, CrestInset, CrestInset, CrestInset);
            RjcUi.Picture(mark, art == null ? null : art.Crown(spec.WardSigil[door]), RjcPalette.Warm);

            RectTransform bolt = RjcUi.At(this._panel, "Bolt" + door.ToString(), x,
                crestY + BoltDrop, BoltWidth, BoltHeight);
            this._bolts[door] = RjcUi.Plate(bolt, art == null ? null : art.Plate, RjcPalette.Spent, 14f);

            RjcKey key = new RjcKey().Init(seat, RjcWidgets.HitArea(seat, 0, () => onStrike(captured)),
                this._crests[door], null, RjcPalette.Gold, RjcPalette.Cream, RjcPalette.Spent, RjcPalette.SpentText);
            key.SetUsable(false);
            this._keys[door] = key;
        }

        return this;
    }

    /// <summary>The door wakes only once the court is sealed. Until then every crest is
    /// dark and refuses, which is the difference between a locked door and a broken one.</summary>
    public void SetAwake(bool awake)
    {
        if (this._keys == null)
        {
            return;
        }

        for (int door = 0; door < this._keys.Length; door++)
        {
            if (this._keys[door] == null)
            {
                continue;
            }

            this._keys[door].Button.interactable = awake;
        }
    }

    public void Paint(RjcChamberState state)
    {
        if (this._crests == null || state == null)
        {
            return;
        }

        bool awake = state.Phase == RjcChamberState.PhaseWards || state.Phase == RjcChamberState.PhaseWon;
        for (int door = 0; door < this._crests.Length; door++)
        {
            bool lit = state.WardLit(door);
            if (this._crests[door] != null)
            {
                // An unlit crest is the SAME brass as a lit one, drained of its light, so the
                // two states read as one object in two conditions rather than two objects.
                this._crests[door].color = lit
                    ? RjcPalette.Gold
                    : RjcPalette.Drained(RjcPalette.Gold, awake ? 0.62f : 0.84f);
            }

            if (this._bolts[door] != null)
            {
                this._bolts[door].color = lit ? RjcPalette.PaleGold : RjcPalette.Spent;
            }
        }
    }

    /// <summary>The door opening: the panel rises off the screen and takes the wards with
    /// it, which is the one moment the chamber is no longer a puzzle.</summary>
    public System.Collections.IEnumerator Open(float seconds)
    {
        if (this._panel == null)
        {
            yield break;
        }

        Vector2 home = this._panel.anchoredPosition;
        Vector2 away = home + new Vector2(0f, RjcConfig.DoorHeight + 120f);
        float clock = 0f;
        float span = Mathf.Max(0.1f, seconds);
        while (clock < span)
        {
            clock += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(clock / span);
            float eased = t * t * (3f - 2f * t);
            if (this._panel == null)
            {
                yield break;
            }

            this._panel.anchoredPosition = Vector2.Lerp(home, away, eased);
            yield return null;
        }

        if (this._panel != null)
        {
            this._panel.anchoredPosition = away;
        }
    }
}
