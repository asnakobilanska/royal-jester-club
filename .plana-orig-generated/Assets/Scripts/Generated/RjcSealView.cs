using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The seal plate above the door: a miniature of the court with every crown drawn at the
/// angle the chamber demands, and a pip under each one that lights when the real dial below
/// finally matches.
///
/// It is the whole puzzle statement, so it is laid out in the SAME grid shape as the court -
/// a target pattern in a different arrangement from the board would be a riddle about the
/// picture rather than about the dials.
/// </summary>
public sealed class RjcSealView
{
    private const float PipSize = 14f;
    private const float PipDrop = 0.42f;

    private Image[] _pips;
    private RectTransform[] _crowns;

    public RjcSealView Init(RectTransform parent, RjcChamberSpec spec, float centreY)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform seat = RjcUi.At(parent, "SealPlate", RjcConfig.CanvasHalf, centreY,
            RjcConfig.SealWidth, RjcConfig.SealHeight);
        RectTransform body = RjcWidgets.Well(seat, 26f);

        int cells = spec.Cells;
        this._pips = new Image[cells];
        this._crowns = new RectTransform[cells];

        float cell = this.MiniCell(spec);
        float crown = cell * 0.68f;
        for (int i = 0; i < cells; i++)
        {
            float x = (RjcGrid.Column(spec.Cols, i) - (spec.Cols - 1) * 0.5f) * cell;
            float y = (RjcGrid.Row(spec.Cols, i) - (spec.Rows - 1) * 0.5f) * cell;
            RectTransform slot = RjcUi.Local(body, "Mini" + i.ToString(), x, y, cell, cell);

            RectTransform mark = RjcUi.Local(slot, "Crown", 0f, 0f, crown, crown);
            RjcUi.Picture(mark, art == null ? null : art.Crown(spec.Sigil[i]), RjcPalette.Gold);
            RjcUi.SetAngle(mark, -90f * spec.Target[i]);
            this._crowns[i] = mark;

            RectTransform pip = RjcUi.Local(slot, "Pip", 0f, cell * PipDrop, PipSize, PipSize);
            this._pips[i] = RjcUi.Plate(pip, art == null ? null : art.Plate, RjcPalette.Spent, PipSize * 0.5f);
        }

        return this;
    }

    /// <summary>The miniature cell, derived from whatever room the plate actually has, so a
    /// three-row court shrinks to fit instead of running off the brass.</summary>
    private float MiniCell(RjcChamberSpec spec)
    {
        float byWidth = (RjcConfig.SealWidth - 120f) / spec.Cols;
        float byHeight = (RjcConfig.SealHeight - 76f) / spec.Rows;
        return byWidth < byHeight ? byWidth : byHeight;
    }

    /// <summary>Light the pip of every dial that now stands as the seal asks.</summary>
    public void Paint(RjcChamberState state)
    {
        if (this._pips == null || state == null)
        {
            return;
        }

        for (int i = 0; i < this._pips.Length; i++)
        {
            if (this._pips[i] == null)
            {
                continue;
            }

            this._pips[i].color = state.Matched(i) ? RjcPalette.Gold : RjcPalette.Spent;
        }
    }

    /// <summary>The whole plate goes crimson when the budget runs out - the seal held.</summary>
    public void Drain()
    {
        if (this._crowns == null)
        {
            return;
        }

        for (int i = 0; i < this._crowns.Length; i++)
        {
            if (this._crowns[i] == null)
            {
                continue;
            }

            Image mark = this._crowns[i].GetComponent<Image>();
            if (mark != null)
            {
                mark.color = RjcPalette.Crimson;
            }
        }
    }
}
