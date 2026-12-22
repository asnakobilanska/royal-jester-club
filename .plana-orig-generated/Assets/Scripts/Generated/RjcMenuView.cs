using TMPro;
using UnityEngine;

/// <summary>
/// The Royal Hall: the screen the app settles on, and the one route into everything else.
///
/// It is rebuilt from scratch every time it is shown rather than updated in place, because
/// the facts it reads - Court Favor, how many chambers are open - change while the player is
/// somewhere else. Rebuilding is cheap here and it removes a whole class of screen that
/// still shows last session's numbers.
///
/// The primary key says PLAY and the three secondary keys say what they open in the words a
/// player would use; each one reaches its screen in a single tap from here.
/// </summary>
public sealed class RjcMenuView : MonoBehaviour
{
    private const float ChipY = 190f;
    private const float ChipWidth = 600f;
    private const float ChipHeight = 118f;
    private const float MarkY = 548f;
    private const float MarkSize = 440f;
    private const float ObjectiveY = 866f;
    private const float ProgressY = 938f;
    private const float SheetY = 1650f;
    private const float SheetHeight = 1180f;
    private const float PlayY = 1216f;
    private const float PlayWidth = 720f;
    private const float PlayHeight = 172f;
    private const float RowOneY = 1416f;
    private const float RowTwoY = 1568f;
    private const float WideWidth = 964f;
    private const float HalfWidth = 470f;
    private const float KeyHeight = 128f;
    private const float PipsY = 1784f;
    private const float PipsLabelY = 1872f;
    private const float HintY = 1988f;
    private const float PipSize = 64f;

    private bool _built;
    private RectTransform _frame;
    private TextMeshProUGUI _favour;
    private TextMeshProUGUI _progress;
    private UnityEngine.UI.Image[] _pips;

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
        this.BuildHall();
    }

    private void BuildHall()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RjcUi.Stretch(root, "HallBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgMain, Color.white);

        // A much lighter wash than the splash carries, so the two screens can never be
        // mistaken for one another by a frame comparison or by a person.
        RectTransform wash = RjcUi.Stretch(root, "HallWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.52f));

        RectTransform frame = RjcUi.Frame(root);
        this._frame = frame;
        TMP_FontAsset font = art.Font;

        this.BuildFavourChip(frame, font);

        RectTransform mark = RjcUi.At(frame, "BrandMark", RjcConfig.CanvasHalf, MarkY, MarkSize, MarkSize);
        RjcUi.Picture(mark, art.Logo, Color.white);

        RectTransform objective = RjcUi.At(frame, "Objective", RjcConfig.CanvasHalf, ObjectiveY, 920f, 62f);
        RjcUi.Label(objective, font, RjcConfig.Objective, RjcConfig.BodySize, RjcPalette.Parchment);

        RectTransform progress = RjcUi.At(frame, "Progress", RjcConfig.CanvasHalf, ProgressY, 920f, 72f);
        this._progress = RjcUi.Label(progress, font, "", RjcConfig.CaptionSize, RjcPalette.PaleGold);

        this.BuildSheet(frame, font);
    }

    private void BuildFavourChip(RectTransform frame, TMP_FontAsset font)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform chip = RjcUi.At(frame, "FavourChip", RjcConfig.CanvasHalf, ChipY, ChipWidth, ChipHeight);
        RectTransform body = RjcWidgets.Card(chip, 30f);

        RectTransform icon = RjcUi.Node(body, "Crown");
        icon.anchorMin = new Vector2(0f, 0.5f);
        icon.anchorMax = new Vector2(0f, 0.5f);
        icon.pivot = new Vector2(0.5f, 0.5f);
        icon.sizeDelta = new Vector2(66f, 66f);
        icon.anchoredPosition = new Vector2(62f, 0f);
        RjcUi.Picture(icon, art == null ? null : art.Crown(0), RjcPalette.Gold);

        RectTransform text = RjcUi.Node(body, "Count");
        text.anchorMin = new Vector2(0f, 0f);
        text.anchorMax = new Vector2(1f, 1f);
        text.offsetMin = new Vector2(118f, 10f);
        text.offsetMax = new Vector2(-24f, -10f);
        this._favour = RjcUi.Label(text, font, "", RjcConfig.BodySize, RjcPalette.PaleGold);
        RjcText.Align(this._favour, TextAlignmentOptions.Left);
    }

    private void BuildSheet(RectTransform frame, TMP_FontAsset font)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform sheet = RjcUi.At(frame, "HallSheet", RjcConfig.CanvasHalf, SheetY, RjcConfig.CanvasWidth, SheetHeight);
        RjcUi.Plate(sheet, art == null ? null : art.Plate, RjcPalette.WithAlpha(RjcPalette.Surface, 0.96f), 48f);
        RjcUi.TopRule(sheet, RjcPalette.Gold, 6f);

        RectTransform play = RjcUi.At(frame, "PlayKey", RjcConfig.CanvasHalf, PlayY, PlayWidth, PlayHeight);
        RjcWidgets.Gold(play, RjcConfig.Play, RjcConfig.HeroSize, 0, () => this.OnPlay());

        RectTransform chambers = RjcUi.At(frame, "ChambersKey", RjcConfig.CanvasHalf, RowOneY, WideWidth, KeyHeight);
        RjcWidgets.Stone(chambers, RjcConfig.Chambers, RjcConfig.CtaSize, 0, () => this.OnChambers());

        RectTransform howTo = RjcUi.At(frame, "HowToKey", RjcConfig.CanvasHalf - 247f, RowTwoY, HalfWidth, KeyHeight);
        RjcWidgets.Stone(howTo, RjcConfig.HowTo, RjcConfig.BodySize, 0, () => this.OnHowTo());

        RectTransform settings = RjcUi.At(frame, "SettingsKey", RjcConfig.CanvasHalf + 247f, RowTwoY, HalfWidth, KeyHeight);
        RjcWidgets.Stone(settings, RjcConfig.Settings, RjcConfig.BodySize, 0, () => this.OnSettings());

        RectTransform pips = RjcUi.At(frame, "FavourPips", RjcConfig.CanvasHalf, PipsY, 720f, PipSize + 12f);
        this._pips = RjcWidgets.CrownPips(pips, 3, PipSize, 34f);

        RectTransform pipLabel = RjcUi.At(frame, "FavourLabel", RjcConfig.CanvasHalf, PipsLabelY, 920f, 56f);
        RjcUi.Label(pipLabel, font, RjcConfig.Favour, RjcConfig.LabelSize, RjcPalette.Parchment);

        RectTransform hint = RjcUi.At(frame, "HallHint", RjcConfig.CanvasHalf, HintY, 960f, 60f);
        RjcUi.Label(hint, font, RjcConfig.HintDials, RjcConfig.LabelSize, RjcPalette.SpentText);
    }

    /// <summary>The pips show the rating of the LAST chamber opened, which is the one number
    /// a returning player actually wants: how well the court is going right now.</summary>
    private void Refresh()
    {
        int opened = RjcStore.Opened;
        int unlocked = RjcStore.Unlocked;
        RjcText.SetText(this._favour, RjcStore.Favour.ToString() + " / " + RjcStore.FavourCeiling.ToString());
        RjcText.SetText(this._progress, RjcConfig.Chamber + " " + unlocked.ToString() + " UNLOCKED - "
            + RjcText.OutOf(opened, RjcConfig.ChamberCount) + " OPENED");
        RjcWidgets.PaintPips(this._pips, RjcStore.Crowns(this.LatestOpened(opened, unlocked)));
    }

    private int LatestOpened(int opened, int unlocked)
    {
        if (opened <= 0)
        {
            return 1;
        }

        return unlocked > 1 ? unlocked - 1 : 1;
    }

    private void PlayIntro()
    {
        if (this._frame == null)
        {
            return;
        }

        this.StopAllCoroutines();
        this.StartCoroutine(RjcUi.FadeIn(RjcUi.Group(this.gameObject), RjcConfig.FadeSeconds));
    }

    private void OnPlay()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenChamber(RjcStore.Unlocked);
    }

    private void OnChambers()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenChambers();
    }

    private void OnHowTo()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenHowTo();
    }

    private void OnSettings()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenSettings();
    }
}
