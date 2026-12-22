using TMPro;
using UnityEngine;

/// <summary>
/// The chamber ledger: twelve doors, which of them are open, and what each one was opened
/// for. Tapping an open card starts that chamber; a locked one shows its padlock and does
/// not answer, which is a clearer "not yet" than a card that opens an error.
///
/// Rebuilt on every show, because the crown a player just earned has to be on the card the
/// moment they come back to look at it.
///
/// It also carries the empty state of the whole app: if a build ever shipped with nothing
/// open at all, the grid area says so in words instead of showing a blank page.
/// </summary>
public sealed class RjcChambersView : MonoBehaviour
{
    private const float GridTop = 300f;
    private const float CardWidth = 300f;
    private const float CardHeight = 330f;
    private const float GapX = 36f;
    private const float GapY = 38f;
    private const int GridCols = 3;
    private const float NumberY = 84f;
    private const float PipsY = 186f;
    private const float PipSize = 46f;
    private const float ParY = 268f;
    private const float SummaryY = 1824f;
    private const float NoteY = 1906f;
    private const float FooterWidth = 680f;
    private const float FooterHeight = 136f;

    private bool _built;
    private RectTransform _grid;
    private TextMeshProUGUI _summary;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Rebuild();
        this.PlayIntro();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RjcUi.Stretch(root, "LedgerBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgMain, Color.white);
        RectTransform wash = RjcUi.Stretch(root, "LedgerWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.8f));

        RectTransform frame = RjcUi.Frame(root);
        RjcWidgets.Heading(frame, RjcConfig.Chambers, RjcConfig.HeadingCentre);

        float gridHeight = 4f * CardHeight + 3f * GapY;
        this._grid = RjcUi.At(frame, "Grid", RjcConfig.CanvasHalf, GridTop + gridHeight * 0.5f,
            GridCols * CardWidth + (GridCols - 1) * GapX, gridHeight);

        RectTransform summary = RjcUi.At(frame, "Summary", RjcConfig.CanvasHalf, SummaryY, 960f, 70f);
        this._summary = RjcUi.Label(summary, art.Font, "", RjcConfig.CaptionSize, RjcPalette.PaleGold);

        RectTransform note = RjcUi.At(frame, "Note", RjcConfig.CanvasHalf, NoteY, 960f, 62f);
        RjcUi.Label(note, art.Font, "OPEN A CHAMBER TO UNSEAL THE NEXT", RjcConfig.LabelSize, RjcPalette.SpentText);

        RectTransform footer = RjcUi.At(frame, "MenuKey", RjcConfig.CanvasHalf, RjcConfig.FooterCentre(FooterHeight), FooterWidth, FooterHeight);
        RjcWidgets.Stone(footer, RjcConfig.Menu, RjcConfig.CtaSize, 0, () => this.OnMenu());
    }

    private void Rebuild()
    {
        if (this._grid == null)
        {
            return;
        }

        RjcTouch touch = RjcTouch.Instance;
        if (touch != null)
        {
            touch.UnregisterUnder(this._grid);
        }

        RjcUi.Clear(this._grid);
        RjcText.SetText(this._summary, RjcConfig.Favour + " " + RjcStore.Favour.ToString()
            + " / " + RjcStore.FavourCeiling.ToString());
        if (RjcStore.Unlocked < 1)
        {
            RjcWidgets.EmptyNote(this._grid, RjcConfig.LedgerEmpty);
            return;
        }

        for (int chamber = 1; chamber <= RjcConfig.ChamberCount; chamber++)
        {
            this.BuildCard(chamber);
        }
    }

    private void BuildCard(int chamber)
    {
        int index = chamber - 1;
        int column = index % GridCols;
        int row = index / GridCols;
        float x = (CardWidth + GapX) * column + CardWidth * 0.5f;
        float y = (CardHeight + GapY) * row + CardHeight * 0.5f;
        bool open = RjcStore.IsOpen(chamber);
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;

        RectTransform seat = RjcUi.At(this._grid, "Chamber" + chamber.ToString(), x, y, CardWidth, CardHeight);
        RectTransform body = RjcWidgets.Card(seat, 28f);

        RectTransform number = RjcUi.At(body, "Number", CardWidth * 0.5f - 4f, NumberY, CardWidth - 40f, 76f);
        RjcUi.Label(number, font, chamber.ToString(), RjcConfig.ValueSize,
            open ? RjcPalette.PaleGold : RjcPalette.SpentText);

        if (open)
        {
            RectTransform pips = RjcUi.At(body, "Pips", CardWidth * 0.5f - 4f, PipsY, CardWidth - 40f, PipSize + 8f);
            RjcWidgets.PaintPips(RjcWidgets.CrownPips(pips, 3, PipSize, 18f), RjcStore.Crowns(chamber));

            RectTransform court = RjcUi.At(body, "Court", CardWidth * 0.5f - 4f, ParY, CardWidth - 40f, 50f);
            RjcUi.Label(court, font, this.CourtLine(chamber), RjcConfig.LabelSize, RjcPalette.Parchment);

            RjcWidgets.HitArea(seat, 0, () => this.OnChamber(chamber));
            return;
        }

        RectTransform lockMark = RjcUi.At(body, "Lock", CardWidth * 0.5f - 4f, PipsY + 12f, 92f, 92f);
        RjcUi.Picture(lockMark, art == null ? null : art.Crown(index % RjcConfig.SigilCount), RjcPalette.Spent);

        RectTransform locked = RjcUi.At(body, "Locked", CardWidth * 0.5f - 4f, ParY, CardWidth - 32f, 50f);
        RjcUi.Label(locked, font, "SEALED", RjcConfig.LabelSize, RjcPalette.SpentText);
    }

    /// <summary>What the card can promise before the chamber is forged: its court shape and
    /// how many wards guard its door. Par is only known once a board exists, so the ledger
    /// never prints a number it would sometimes be wrong about.</summary>
    private string CourtLine(int chamber)
    {
        return RjcConfig.Cols.ToString() + " x " + RjcConfig.RowsFor(chamber).ToString()
            + " - " + RjcConfig.WardsFor(chamber - 1).ToString() + " WARDS";
    }

    private void PlayIntro()
    {
        this.StopAllCoroutines();
        this.StartCoroutine(RjcUi.FadeIn(RjcUi.Group(this.gameObject), RjcConfig.FadeSeconds));
    }

    private void OnChamber(int chamber)
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenChamber(chamber);
    }

    private void OnMenu()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
