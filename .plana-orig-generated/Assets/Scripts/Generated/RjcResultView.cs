using TMPro;
using UnityEngine;

/// <summary>
/// How the chamber ended, said in the words of this game rather than in "you win".
///
/// Three routes leave it and none of them is a dead end: the next chamber after a win, the
/// same one again, and the hall. A player who has just run out of moves is one tap from
/// another attempt, which is the whole reason a loss here is never a wall.
///
/// It is filled from the facts the app recorded BEFORE the panel was shown, so the card is
/// already correct on the very first frame anyone sees of it - including the first frame a
/// review capture takes.
/// </summary>
public sealed class RjcResultView : MonoBehaviour
{
    private const float CardY = 672f;
    private const float CardWidth = 972f;
    private const float CardHeight = 672f;
    private const float HeadingY = 430f;
    private const float PipsY = 660f;
    private const float PipSize = 104f;
    private const float BodyY = 836f;
    private const float BestY = 920f;
    private const float PrimaryY = 1216f;
    private const float PrimaryWidth = 760f;
    private const float PrimaryHeight = 172f;
    private const float SecondaryY = 1412f;
    private const float MenuY = 1572f;
    private const float KeyWidth = 680f;
    private const float KeyHeight = 136f;
    private const float FavourY = 1756f;
    private const float FooterY = 1838f;

    private bool _built;
    private TextMeshProUGUI _heading;
    private TextMeshProUGUI _body;
    private TextMeshProUGUI _best;
    private TextMeshProUGUI _favour;
    private TextMeshProUGUI _footer;
    private UnityEngine.UI.Image[] _pips;
    private RjcKey _primary;
    private RjcKey _replay;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildCard();
    }

    private void BuildCard()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RjcUi.Stretch(root, "ResultBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = RjcUi.Stretch(root, "ResultWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.74f));

        RectTransform frame = RjcUi.Frame(root);
        TMP_FontAsset font = art.Font;

        // One sheet carries the whole verdict - headline, rating and figures - so the top of
        // the screen reads as a card handed over rather than as four loose lines.
        RectTransform card = RjcUi.At(frame, "VerdictCard", RjcConfig.CanvasHalf, CardY, CardWidth, CardHeight);
        RjcWidgets.Card(card, 40f);

        RectTransform heading = RjcUi.At(frame, "Heading", RjcConfig.CanvasHalf, HeadingY, 980f, 128f);
        this._heading = RjcUi.Label(heading, font, "", RjcConfig.TitleSize, RjcPalette.PaleGold);

        RectTransform pips = RjcUi.At(frame, "Pips", RjcConfig.CanvasHalf, PipsY, 720f, PipSize + 16f);
        this._pips = RjcWidgets.CrownPips(pips, 3, PipSize, 46f);

        RectTransform body = RjcUi.At(frame, "Body", RjcConfig.CanvasHalf, BodyY, 960f, 70f);
        this._body = RjcUi.Label(body, font, "", RjcConfig.BodySize, RjcPalette.Parchment);

        RectTransform best = RjcUi.At(frame, "Best", RjcConfig.CanvasHalf, BestY, 960f, 62f);
        this._best = RjcUi.Label(best, font, "", RjcConfig.LabelSize, RjcPalette.SpentText);

        RectTransform primary = RjcUi.At(frame, "PrimaryKey", RjcConfig.CanvasHalf, PrimaryY, PrimaryWidth, PrimaryHeight);
        this._primary = RjcWidgets.Gold(primary, RjcConfig.NextChamber, RjcConfig.CtaSize, 0, () => this.OnPrimary());

        RectTransform replay = RjcUi.At(frame, "ReplayKey", RjcConfig.CanvasHalf, SecondaryY, KeyWidth, KeyHeight);
        this._replay = RjcWidgets.Stone(replay, RjcConfig.PlayAgain, RjcConfig.CtaSize, 0, () => this.OnReplay());

        RectTransform menu = RjcUi.At(frame, "MenuKey", RjcConfig.CanvasHalf, MenuY, KeyWidth, KeyHeight);
        RjcWidgets.Stone(menu, RjcConfig.Menu, RjcConfig.CtaSize, 0, () => this.OnMenu());

        RectTransform favour = RjcUi.At(frame, "Favour", RjcConfig.CanvasHalf, FavourY, 960f, 70f);
        this._favour = RjcUi.Label(favour, font, "", RjcConfig.CaptionSize, RjcPalette.PaleGold);

        RectTransform footer = RjcUi.At(frame, "Footer", RjcConfig.CanvasHalf, FooterY, 960f, 62f);
        this._footer = RjcUi.Label(footer, font, "", RjcConfig.LabelSize, RjcPalette.SpentText);
    }

    /// <summary>
    /// A win offers the next chamber first and the same one again below it; a loss offers
    /// the same chamber as the primary key, captioned TRY AGAIN, and hides the second key
    /// rather than showing two ways to do one thing.
    /// </summary>
    private void Refresh()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        bool win = app.LastWin;
        bool last = app.LastChamber >= RjcConfig.ChamberCount;
        RjcText.SetText(this._heading, win ? RjcConfig.WinHeader : RjcConfig.LoseHeader);
        RjcText.SetColour(this._heading, win ? RjcPalette.PaleGold : RjcPalette.CrimsonText);
        RjcText.SetText(this._body, win ? this.WinLine(app) : RjcConfig.LoseBody);
        RjcText.SetText(this._best, RjcConfig.Chamber + " " + app.LastChamber.ToString() + " BEST "
            + RjcStore.Crowns(app.LastChamber).ToString() + " / 3");
        RjcWidgets.PaintPips(this._pips, app.LastCrowns);
        RjcText.SetText(this._favour, RjcConfig.Favour + " " + RjcStore.Favour.ToString()
            + " / " + RjcStore.FavourCeiling.ToString());
        RjcText.SetText(this._footer, win && !last
            ? "CHAMBER " + app.NextChamber.ToString() + " IS UNSEALED"
            : "THE SAME CHAMBER, A NEW SEAL EVERY TIME");

        if (this._primary != null)
        {
            this._primary.SetText(this.PrimaryCaption(win, last));
        }

        if (this._replay != null)
        {
            this._replay.SetActive(win && !last);
        }
    }

    /// <summary>Every caption that offers another attempt carries the word AGAIN, so the
    /// route back into the game is named the same way wherever it appears.</summary>
    private string PrimaryCaption(bool win, bool last)
    {
        if (win && !last)
        {
            return RjcConfig.NextChamber;
        }

        return win ? RjcConfig.PlayAgain : RjcConfig.TryAgain;
    }

    private string WinLine(RjcApp app)
    {
        return "SOLVED IN " + app.LastMoves.ToString() + " MOVES - " + RjcConfig.Par + " " + app.LastPar.ToString();
    }

    private void PlayIntro()
    {
        this.StopAllCoroutines();
        this.StartCoroutine(RjcUi.FadeIn(RjcUi.Group(this.gameObject), RjcConfig.FadeSeconds));
    }

    /// <summary>The primary key: on to the next chamber after a win, back into the same one
    /// after a loss. Both are a fresh attempt, so both reforge the board.</summary>
    private void OnPrimary()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenChamber(app.NextChamber);
    }

    private void OnReplay()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenChamber(app.LastChamber);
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
