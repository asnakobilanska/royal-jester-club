using TMPro;
using UnityEngine;

/// <summary>
/// Everything in the chamber that is read rather than turned: the chamber name, the move
/// budget, the control hint, and the two costed keys - the Jester Nudge and the Recall.
///
/// The hint is permanent and it names the GESTURE and its RESULT, because the linkage is the
/// one rule a player cannot guess from looking. It changes with the phase, so the screen
/// always says what the next useful action is.
///
/// The bottom strip mirrors when the court hand is set to left. Mirroring is a position
/// change only - the keys, their captions and their costs are identical either way.
/// </summary>
public sealed class RjcHudView
{
    private const float MovesWidth = 560f;
    private const float PipRowWidth = 340f;
    private const float PipSize = 40f;

    private TextMeshProUGUI _chamber;
    private TextMeshProUGUI _moves;
    private TextMeshProUGUI _hint;
    private UnityEngine.UI.Image[] _pips;
    private RjcKey _nudge;
    private RjcKey _recall;
    private RectTransform _movesRect;

    public RectTransform MovesRect
    {
        get { return this._movesRect; }
    }

    public RjcHudView Init(RectTransform frame, bool leftHanded, bool hasRecall, System.Action onNudge, System.Action onRecall)
    {
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;

        RectTransform chamber = RjcUi.At(frame, "ChamberLabel", RjcConfig.CanvasHalf,
            RjcConfig.BarTop + RjcConfig.BarHeight * 0.5f, 520f, 76f);
        this._chamber = RjcUi.Label(chamber, font, "", RjcConfig.CaptionSize, RjcPalette.PaleGold);

        // The move figure and the crown pips keep their own x-bands: a long budget can never
        // run under the rating beside it.
        this._movesRect = RjcUi.At(frame, "Moves", RjcConfig.CanvasHalf - 180f,
            RjcConfig.HudTop + RjcConfig.HudHeight * 0.5f, MovesWidth, RjcConfig.HudHeight);
        this._moves = RjcUi.Label(this._movesRect, font, "", RjcConfig.ValueSize, RjcPalette.PaleGold);
        RjcText.Align(this._moves, TextAlignmentOptions.Left);

        RectTransform pips = RjcUi.At(frame, "ParPips", RjcConfig.CanvasHalf + 300f,
            RjcConfig.HudTop + RjcConfig.HudHeight * 0.5f, PipRowWidth, PipSize + 10f);
        this._pips = RjcWidgets.CrownPips(pips, 3, PipSize, 22f);

        RectTransform hint = RjcUi.At(frame, "Hint", RjcConfig.CanvasHalf,
            RjcConfig.HintTop + RjcConfig.HintHeight * 0.5f, 1000f, RjcConfig.HintHeight);
        this._hint = RjcUi.Label(hint, font, RjcConfig.HintDials, RjcConfig.LabelSize, RjcPalette.Parchment);

        this.BuildStrip(frame, leftHanded, hasRecall, onNudge, onRecall);
        return this;
    }

    /// <summary>
    /// The bottom strip. Left-handed play swaps the two keys across the centre line and
    /// nothing else, so a player who switches hands still knows where everything is.
    ///
    /// RECALL is only BUILT in the chambers where the key strip dims, because that is the
    /// only place it can do anything. A key that is always there and never usable reads as a
    /// broken control; leaving it out instead lets the Nudge take the whole strip.
    /// </summary>
    private void BuildStrip(RectTransform frame, bool leftHanded, bool hasRecall, System.Action onNudge, System.Action onRecall)
    {
        float y = RjcConfig.StripeTop + RjcConfig.StripeHeight * 0.5f;
        if (!hasRecall)
        {
            RectTransform alone = RjcUi.At(frame, "NudgeKey", RjcConfig.CanvasHalf, y,
                RjcConfig.NudgeWidth + RjcConfig.RecallWidth * 0.5f, RjcConfig.StripeHeight);
            this._nudge = RjcWidgets.Gold(alone, RjcConfig.Nudge, RjcConfig.CtaSize, 0, onNudge);
            return;
        }

        float total = RjcConfig.NudgeWidth + RjcConfig.RecallWidth + RjcConfig.StripeGap;
        float left = RjcConfig.CanvasHalf - total * 0.5f;
        float nudgeX = left + RjcConfig.NudgeWidth * 0.5f;
        float recallX = left + RjcConfig.NudgeWidth + RjcConfig.StripeGap + RjcConfig.RecallWidth * 0.5f;
        if (leftHanded)
        {
            recallX = left + RjcConfig.RecallWidth * 0.5f;
            nudgeX = left + RjcConfig.RecallWidth + RjcConfig.StripeGap + RjcConfig.NudgeWidth * 0.5f;
        }

        RectTransform nudge = RjcUi.At(frame, "NudgeKey", nudgeX, y, RjcConfig.NudgeWidth, RjcConfig.StripeHeight);
        this._nudge = RjcWidgets.Gold(nudge, RjcConfig.Nudge, RjcConfig.CtaSize, 0, onNudge);

        RectTransform recall = RjcUi.At(frame, "RecallKey", recallX, y, RjcConfig.RecallWidth, RjcConfig.StripeHeight);
        this._recall = RjcWidgets.Stone(recall, RjcConfig.Recall, RjcConfig.BodySize, 0, onRecall);
    }

    /// <summary>
    /// Repaint every read-out from the live state. The move figure turns crimson at two
    /// remaining, which is the only warning the game gives and the only one it needs.
    /// </summary>
    public void Paint(RjcChamberState state)
    {
        if (state == null)
        {
            return;
        }

        RjcChamberSpec spec = state.Spec;
        RjcText.SetText(this._chamber, RjcConfig.Chamber + " " + spec.Chamber.ToString());
        RjcText.SetText(this._moves, RjcConfig.Moves + "  " + RjcText.OutOf(state.MovesLeft, spec.Budget));
        RjcText.SetColour(this._moves, state.MovesLeft <= 2 ? RjcPalette.CrimsonText : RjcPalette.PaleGold);
        RjcWidgets.PaintPips(this._pips, spec.CrownsFor(state.MovesUsed));
        RjcText.SetText(this._hint, this.HintFor(state));

        if (this._nudge != null)
        {
            this._nudge.SetText(RjcConfig.Nudge + " " + state.NudgesLeft.ToString());
            this._nudge.SetUsable(state.Phase == RjcChamberState.PhaseDials
                && state.NudgesLeft > 0 && state.MovesLeft >= RjcConfig.NudgeCost);
        }

        if (this._recall != null)
        {
            this._recall.SetText(RjcConfig.Recall + " " + state.RecallsLeft.ToString());
            this._recall.SetUsable(state.Phase == RjcChamberState.PhaseWards
                && state.RecallsLeft > 0 && state.MovesLeft >= 1);
        }
    }

    private string HintFor(RjcChamberState state)
    {
        if (state.Phase == RjcChamberState.PhaseWards)
        {
            return RjcConfig.HintWards;
        }

        if (state.Spec.Jester >= 0)
        {
            return RjcText.Lines(RjcConfig.HintDials, RjcConfig.HintJester);
        }

        return RjcConfig.HintDials;
    }
}
