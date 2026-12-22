using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The key strip: the ward crests in the order they must be struck, left to right, each with
/// its ordinal under it.
///
/// From the fourth chamber on it fades to silhouettes a few seconds after the door wakes, so
/// the order has to be remembered rather than copied - and RECALL buys it back for a moment
/// at the price of one move. The dimming is why that key exists at all.
/// </summary>
public sealed class RjcWardStrip
{
    private const float OrdinalHeight = 34f;

    private Image[] _cells;
    private Image[] _marks;
    private TextMeshProUGUI[] _ordinals;
    private RectTransform _rect;

    public RectTransform Rect
    {
        get { return this._rect; }
    }

    public RjcWardStrip Init(RectTransform parent, RjcChamberSpec spec, float centreY)
    {
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int wards = spec.Wards;
        float cell = RjcConfig.StripCellSize;
        float pitch = cell + 34f;
        this._rect = RjcUi.At(parent, "KeyStrip", RjcConfig.CanvasHalf, centreY,
            pitch * wards + 60f, RjcConfig.StripHeight);
        RectTransform body = RjcWidgets.Well(this._rect, 22f);

        this._cells = new Image[wards];
        this._marks = new Image[wards];
        this._ordinals = new TextMeshProUGUI[wards];
        float first = -(wards - 1) * pitch * 0.5f;
        for (int k = 0; k < wards; k++)
        {
            RectTransform slot = RjcUi.Local(body, "Key" + k.ToString(), first + pitch * k, -8f, cell, cell);
            this._cells[k] = RjcUi.Plate(slot, art == null ? null : art.Plate, RjcPalette.Card, 18f);

            RectTransform mark = RjcUi.Stretch(slot, "Crown", 16f, 14f, 16f, 20f);
            int door = spec.WardOrder[k];
            this._marks[k] = RjcUi.Picture(mark, art == null ? null : art.Crown(spec.WardSigil[door]), RjcPalette.PaleGold);

            RectTransform ordinal = RjcUi.Local(body, "Ordinal" + k.ToString(), first + pitch * k, cell * 0.5f - 4f, cell, OrdinalHeight);
            this._ordinals[k] = RjcUi.Label(ordinal, font, (k + 1).ToString(), RjcConfig.FontMin, RjcPalette.Parchment);
        }

        return this;
    }

    /// <summary>Lit shows the crests; dim leaves their silhouettes and the ordinals, so the
    /// strip is still obviously the key - just no longer readable.</summary>
    public void SetLit(bool lit)
    {
        if (this._marks == null)
        {
            return;
        }

        for (int k = 0; k < this._marks.Length; k++)
        {
            if (this._marks[k] != null)
            {
                this._marks[k].color = lit ? RjcPalette.PaleGold : RjcPalette.Spent;
            }

            if (this._ordinals[k] != null)
            {
                RjcText.SetColour(this._ordinals[k], lit ? RjcPalette.Parchment : RjcPalette.SpentText);
            }
        }
    }

    /// <summary>Mark how much of the sequence has been struck, so the strip also answers
    /// "where am I" and not only "what is the order".</summary>
    public void Paint(RjcChamberState state)
    {
        if (this._cells == null || state == null)
        {
            return;
        }

        for (int k = 0; k < this._cells.Length; k++)
        {
            if (this._cells[k] == null)
            {
                continue;
            }

            bool done = k < state.WardProgress;
            bool next = k == state.WardProgress && state.Phase == RjcChamberState.PhaseWards;
            this._cells[k].color = done ? RjcPalette.DeepGold : (next ? RjcPalette.Warm : RjcPalette.Card);
        }
    }
}
