using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Three settings, every one of which changes something a player can see.
///
/// Each row carries a LIVE preview of what it controls, not a description of it: flipping
/// the linkage preview makes the ghost arrows appear in the row itself, and flipping the
/// court hand mirrors the little control strip on the spot. A setting whose effect is only
/// visible two screens away is a setting nobody trusts.
///
/// There is no sound row, because this game has no sound - and a volume control that
/// controls nothing is worse than none at all.
/// </summary>
public sealed class RjcSettingsView : MonoBehaviour
{
    private const float RowTop = 302f;
    private const float RowHeight = 300f;
    private const float RowGap = 36f;
    private const float LabelY = 74f;
    private const float PreviewY = 180f;
    private const float ChoiceWidth = 420f;
    private const float NoteY = 1718f;
    private const float FooterWidth = 680f;
    private const float FooterHeight = 136f;

    private bool _built;
    private RjcKey[] _previewChoice;
    private RjcKey[] _handChoice;
    private RectTransform _arrowLeft;
    private RectTransform _arrowRight;
    private RectTransform _handNudge;
    private RectTransform _handRecall;
    private RjcModal _confirm;
    private TextMeshProUGUI[] _ledger;
    private TextMeshProUGUI _note;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void OnDisable()
    {
        this.CloseConfirm();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildPage();
    }

    private void BuildPage()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RjcUi.Stretch(root, "SettingsBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgMain, Color.white);
        RectTransform wash = RjcUi.Stretch(root, "SettingsWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.82f));

        RectTransform frame = RjcUi.Frame(root);
        RjcWidgets.Heading(frame, RjcConfig.Settings, RjcConfig.HeadingCentre);

        this.BuildPreviewRow(frame, 0);
        this.BuildHandRow(frame, 1);
        this.BuildLedgerRow(frame, 2);
        this.BuildResetRow(frame, 3);

        RectTransform note = RjcUi.At(frame, "Note", RjcConfig.CanvasHalf, NoteY, 960f, 64f);
        this._note = RjcUi.Label(note, art.Font, "", RjcConfig.LabelSize, RjcPalette.SpentText);

        RectTransform footer = RjcUi.At(frame, "MenuKey", RjcConfig.CanvasHalf, RjcConfig.FooterCentre(FooterHeight), FooterWidth, FooterHeight);
        RjcWidgets.Stone(footer, RjcConfig.Menu, RjcConfig.CtaSize, 0, () => this.OnMenu());

        this._confirm = new RjcModal().Init(root);
    }

    private RectTransform RowBody(RectTransform frame, int index, string title)
    {
        RjcArt art = RjcArt.Instance;
        float y = RowTop + (RowHeight + RowGap) * index + RowHeight * 0.5f;
        RectTransform seat = RjcUi.At(frame, "Row" + index.ToString(), RjcConfig.CanvasHalf, y, RjcConfig.PageWidth, RowHeight);
        RectTransform body = RjcWidgets.Card(seat, 30f);
        RectTransform label = RjcUi.At(body, "Title", RjcConfig.PageWidth * 0.5f - 4f, LabelY, RjcConfig.PageWidth - 80f, 68f);
        TextMeshProUGUI titleLabel = RjcUi.Label(label, art == null ? null : art.Font, title, RjcConfig.CaptionSize, RjcPalette.PaleGold);
        RjcText.Align(titleLabel, TextAlignmentOptions.Left);
        return body;
    }

    /// <summary>Linkage preview: the row shows the very arrows it switches on, over a pair of
    /// mini dials, so the answer to "what does this do" is in the row itself.</summary>
    private void BuildPreviewRow(RectTransform frame, int index)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform body = this.RowBody(frame, index, "LINKAGE PREVIEW");

        RectTransform demo = RjcUi.Node(body, "Demo");
        demo.anchorMin = new Vector2(0f, 0.5f);
        demo.anchorMax = new Vector2(0f, 0.5f);
        demo.pivot = new Vector2(0.5f, 0.5f);
        demo.sizeDelta = new Vector2(300f, 110f);
        demo.anchoredPosition = new Vector2(196f, -PreviewY + RowHeight * 0.5f);

        for (int i = 0; i < 3; i++)
        {
            RectTransform plate = RjcUi.Local(demo, "Dial" + i.ToString(), -92f + 92f * i, 0f, 78f, 78f);
            RjcUi.Plate(plate, art == null ? null : art.Plate, i == 1 ? RjcPalette.Gold : RjcPalette.Spent, 39f);
            RectTransform crown = RjcUi.Stretch(plate, "Crown", 14f, 14f, 14f, 14f);
            RjcUi.Picture(crown, art == null ? null : art.Crown(i), i == 1 ? RjcPalette.Deep : RjcPalette.Warm);
        }

        Color ghost = RjcPalette.WithAlpha(RjcPalette.VioletText, 0.9f);
        this._arrowLeft = RjcWidgets.TurnGhost(demo, "GhostLeft", -92f, 0f, 62f, false, ghost);
        this._arrowRight = RjcWidgets.TurnGhost(demo, "GhostRight", 92f, 0f, 62f, false, ghost);

        RectTransform choices = RjcUi.Node(body, "Choices");
        choices.anchorMin = new Vector2(1f, 0.5f);
        choices.anchorMax = new Vector2(1f, 0.5f);
        choices.pivot = new Vector2(0.5f, 0.5f);
        choices.sizeDelta = new Vector2(ChoiceWidth, RjcWidgets.KeyFloor);
        choices.anchoredPosition = new Vector2(-(ChoiceWidth * 0.5f + 34f), -PreviewY + RowHeight * 0.5f);
        this._previewChoice = RjcWidgets.Segments(choices, new string[] { "ON", "OFF" }, ChoiceWidth, 0, value => this.OnPreviewChoice(value));
    }

    /// <summary>Court hand: the row carries a miniature of the chamber control strip and
    /// mirrors it the instant the choice changes.</summary>
    private void BuildHandRow(RectTransform frame, int index)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform body = this.RowBody(frame, index, "COURT HAND");

        RectTransform demo = RjcUi.Node(body, "Demo");
        demo.anchorMin = new Vector2(0f, 0.5f);
        demo.anchorMax = new Vector2(0f, 0.5f);
        demo.pivot = new Vector2(0.5f, 0.5f);
        demo.sizeDelta = new Vector2(300f, 110f);
        demo.anchoredPosition = new Vector2(196f, -PreviewY + RowHeight * 0.5f);
        RjcUi.Plate(demo, art == null ? null : art.Plate, RjcPalette.WithAlpha(RjcPalette.Surface, 0.9f), 22f);

        this._handNudge = RjcUi.Local(demo, "MiniNudge", 0f, 0f, 160f, 70f);
        RjcUi.Plate(this._handNudge, art == null ? null : art.Plate, RjcPalette.DeepGold, 18f);
        RjcUi.Caption(this._handNudge, art == null ? null : art.Font, RjcConfig.Nudge, RjcConfig.LabelSize, RjcPalette.Cream, 12f);

        this._handRecall = RjcUi.Local(demo, "MiniRecall", 0f, 0f, 96f, 70f);
        RjcUi.Plate(this._handRecall, art == null ? null : art.Plate, RjcPalette.Card, 18f);
        RjcUi.Caption(this._handRecall, art == null ? null : art.Font, RjcConfig.Recall, RjcConfig.FontMin, RjcPalette.PaleGold, 8f);

        RectTransform choices = RjcUi.Node(body, "Choices");
        choices.anchorMin = new Vector2(1f, 0.5f);
        choices.anchorMax = new Vector2(1f, 0.5f);
        choices.pivot = new Vector2(0.5f, 0.5f);
        choices.sizeDelta = new Vector2(ChoiceWidth, RjcWidgets.KeyFloor);
        choices.anchoredPosition = new Vector2(-(ChoiceWidth * 0.5f + 34f), -PreviewY + RowHeight * 0.5f);
        this._handChoice = RjcWidgets.Segments(choices, new string[] { "RIGHT", "LEFT" }, ChoiceWidth, 0, value => this.OnHandChoice(value));
    }

    /// <summary>What the reset below would erase, said in numbers. A destructive control
    /// should sit next to the thing it destroys, not two screens away from it.</summary>
    private void BuildLedgerRow(RectTransform frame, int index)
    {
        RectTransform body = this.RowBody(frame, index, "ROYAL LEDGER");
        float cell = (RjcConfig.PageWidth - 120f) / 3f;
        this._ledger = new TextMeshProUGUI[3];
        string[] labels = new string[] { RjcConfig.Favour, "CHAMBERS OPEN", "BEST CHAMBER" };
        for (int i = 0; i < 3; i++)
        {
            RectTransform slot = RjcUi.At(body, "Slot" + i.ToString(),
                60f + cell * (i + 0.5f) - 4f, PreviewY + 4f, cell - 16f, 150f);
            this._ledger[i] = RjcWidgets.Readout(slot, labels[i], "", RjcPalette.PaleGold);
        }
    }

    private void BuildResetRow(RectTransform frame, int index)
    {
        RectTransform body = this.RowBody(frame, index, RjcConfig.ResetTitle);
        RectTransform key = RjcUi.At(body, "ResetKey", RjcConfig.PageWidth * 0.5f - 4f, PreviewY + 10f, 560f, RjcWidgets.KeyFloor + 14f);
        RjcWidgets.Stone(key, RjcConfig.Confirm, RjcConfig.CtaSize, 0, () => this.OnResetAsked());
    }

    /// <summary>Paint every row from what is actually stored, so the page is correct whether
    /// it was just opened or just changed.</summary>
    private void Refresh()
    {
        bool preview = RjcStore.LinkagePreview;
        bool left = RjcStore.LeftHanded;
        RjcWidgets.PaintSegments(this._previewChoice, preview ? 0 : 1);
        RjcWidgets.PaintSegments(this._handChoice, left ? 1 : 0);
        this.ShowGhosts(preview);
        this.MirrorStrip(left);
        this.PaintLedger();
        RjcText.SetText(this._note, preview
            ? "HOLD A DIAL IN THE CHAMBER TO SEE THE LINKAGE"
            : "THE LINKAGE IS HIDDEN - READ IT FROM THE SEAL");
    }

    private void PaintLedger()
    {
        if (this._ledger == null)
        {
            return;
        }

        RjcText.SetText(this._ledger[0], RjcStore.Favour.ToString() + " / " + RjcStore.FavourCeiling.ToString());
        RjcText.SetText(this._ledger[1], RjcText.OutOf(RjcStore.Opened, RjcConfig.ChamberCount));
        RjcText.SetText(this._ledger[2], RjcStore.Unlocked.ToString());
    }

    private void ShowGhosts(bool on)
    {
        this.Toggle(this._arrowLeft, on);
        this.Toggle(this._arrowRight, on);
    }

    private void MirrorStrip(bool left)
    {
        if (this._handNudge != null)
        {
            this._handNudge.anchoredPosition = new Vector2(left ? 58f : -58f, 0f);
        }

        if (this._handRecall != null)
        {
            this._handRecall.anchoredPosition = new Vector2(left ? -92f : 92f, 0f);
        }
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

    private void OnPreviewChoice(int choice)
    {
        RjcStore.SetLinkagePreview(choice == 0);
        this.Refresh();
    }

    private void OnHandChoice(int choice)
    {
        RjcStore.SetLeftHanded(choice == 1);
        this.Refresh();
    }

    private void OnResetAsked()
    {
        if (this._confirm == null)
        {
            return;
        }

        this._confirm.Show(RjcConfig.ResetTitle, RjcConfig.ResetAsk,
            RjcConfig.Confirm, () => this.OnResetConfirmed(),
            RjcConfig.Cancel, () => this.CloseConfirm());
    }

    private void OnResetConfirmed()
    {
        RjcStore.ResetProgress();
        this.CloseConfirm();
        this.Refresh();
        RjcText.SetText(this._note, "THE LEDGER IS CLEARED - ONLY CHAMBER 1 IS OPEN");
    }

    private void CloseConfirm()
    {
        if (this._confirm == null)
        {
            return;
        }

        this._confirm.Hide();
    }

    private void PlayIntro()
    {
        this.StopAllCoroutines();
        this.StartCoroutine(RjcUi.FadeIn(RjcUi.Group(this.gameObject), RjcConfig.FadeSeconds));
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
