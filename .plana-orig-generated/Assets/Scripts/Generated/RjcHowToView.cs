using TMPro;
using UnityEngine;

/// <summary>
/// Four rules, one card each, every one carrying a small diagram built from the SAME pieces
/// the chamber is drawn from - the dial plate, the crown sigils, a ward crest.
///
/// The linkage is the one thing a player cannot guess, so the second card shows it rather
/// than describing it: three plates with the middle one marked, and the arrows the real
/// board draws when a dial is held. A rule page made of different-looking parts teaches the
/// wrong board.
/// </summary>
public sealed class RjcHowToView : MonoBehaviour
{
    private const float CardTop = 316f;
    private const float CardHeight = 376f;
    private const float CardGap = 34f;
    private const float DiagramSize = 230f;
    private const float FooterWidth = 680f;
    private const float FooterHeight = 136f;

    private bool _built;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.PlayIntro();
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

        RectTransform back = RjcUi.Stretch(root, "HowToBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = RjcUi.Stretch(root, "HowToWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.82f));

        RectTransform frame = RjcUi.Frame(root);
        RjcWidgets.Heading(frame, RjcConfig.HowTo, RjcConfig.HeadingCentre);

        this.BuildCard(frame, 0, "READ THE SEAL",
            RjcText.Lines("THE PLATE ABOVE THE DOOR SHOWS THE ANGLE", "EVERY CROWN MUST FINISH AT"));
        this.BuildCard(frame, 1, "MIND THE LINKAGE",
            RjcText.Lines("A TAPPED DIAL TURNS RIGHT -", "ITS NEIGHBOURS TURN LEFT"));
        this.BuildCard(frame, 2, "SPEND MOVES WISELY",
            RjcText.Lines("PAR IS THE PERFECT SOLVE.", "THE BUDGET IS PAR PLUS SLACK"));
        this.BuildCard(frame, 3, "STRIKE IN KEY ORDER",
            RjcText.Lines("THE KEY STRIP NAMES THE ORDER.", "A WRONG STRIKE COSTS A MOVE"));

        RectTransform footer = RjcUi.At(frame, "MenuKey", RjcConfig.CanvasHalf, RjcConfig.FooterCentre(FooterHeight), FooterWidth, FooterHeight);
        RjcWidgets.Stone(footer, RjcConfig.Menu, RjcConfig.CtaSize, 0, () => this.OnMenu());
    }

    private void BuildCard(RectTransform frame, int index, string title, string lines)
    {
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        float y = CardTop + (CardHeight + CardGap) * index + CardHeight * 0.5f;
        RectTransform seat = RjcUi.At(frame, "Rule" + index.ToString(), RjcConfig.CanvasHalf, y, RjcConfig.PageWidth, CardHeight);
        RectTransform body = RjcWidgets.Card(seat, 32f);

        RectTransform diagram = RjcUi.Node(body, "Diagram");
        diagram.anchorMin = new Vector2(0f, 0.5f);
        diagram.anchorMax = new Vector2(0f, 0.5f);
        diagram.pivot = new Vector2(0.5f, 0.5f);
        diagram.sizeDelta = new Vector2(DiagramSize, DiagramSize);
        diagram.anchoredPosition = new Vector2(DiagramSize * 0.5f + 30f, 0f);
        this.BuildDiagram(diagram, index);

        float textLeft = DiagramSize + 60f;
        RectTransform titleRect = RjcUi.Node(body, "Title");
        titleRect.anchorMin = new Vector2(0f, 0.52f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.offsetMin = new Vector2(textLeft, 0f);
        titleRect.offsetMax = new Vector2(-34f, -26f);
        TextMeshProUGUI titleLabel = RjcUi.Label(titleRect, font, title, RjcConfig.CaptionSize + 6f, RjcPalette.PaleGold);
        RjcText.Align(titleLabel, TextAlignmentOptions.Left);

        RectTransform bodyRect = RjcUi.Node(body, "Body");
        bodyRect.anchorMin = new Vector2(0f, 0f);
        bodyRect.anchorMax = new Vector2(1f, 0.52f);
        bodyRect.offsetMin = new Vector2(textLeft, 26f);
        bodyRect.offsetMax = new Vector2(-34f, 0f);
        TextMeshProUGUI bodyLabel = RjcUi.Label(bodyRect, font, lines, RjcConfig.LabelSize + 4f, RjcPalette.Parchment);
        RjcText.Align(bodyLabel, TextAlignmentOptions.Left);
    }

    /// <summary>Each diagram is drawn from the pieces the real chamber uses, at the angles
    /// the rule is about - a picture of the actual board rather than an illustration of
    /// one.</summary>
    private void BuildDiagram(RectTransform host, int index)
    {
        if (index == 0)
        {
            this.DrawSealDiagram(host);
            return;
        }

        if (index == 1)
        {
            this.DrawLinkageDiagram(host);
            return;
        }

        if (index == 2)
        {
            this.DrawBudgetDiagram(host);
            return;
        }

        this.DrawWardDiagram(host);
    }

    /// <summary>The seal: a small plate with two crowns already at their asked-for angle.</summary>
    private void DrawSealDiagram(RectTransform host)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform well = RjcUi.Stretch(host, "Seal", 8f, 46f, 8f, 46f);
        RectTransform body = RjcWidgets.Well(well, 18f);
        for (int i = 0; i < 2; i++)
        {
            RectTransform crown = RjcUi.Local(body, "Crown" + i.ToString(), -44f + 88f * i, 0f, 72f, 72f);
            RjcUi.Picture(crown, art == null ? null : art.Crown(i), RjcPalette.Gold);
            RjcUi.SetAngle(crown, i == 0 ? 0f : -90f);
        }
    }

    /// <summary>The linkage: three plates, the tapped one gilt, its neighbours tarnished -
    /// which is exactly what the board shows under a held finger.</summary>
    private void DrawLinkageDiagram(RectTransform host)
    {
        RjcArt art = RjcArt.Instance;
        for (int i = 0; i < 3; i++)
        {
            RectTransform plate = RjcUi.Local(host, "Dial" + i.ToString(), -74f + 74f * i, 0f, 68f, 68f);
            RjcUi.Plate(plate, art == null ? null : art.Plate, i == 1 ? RjcPalette.Gold : RjcPalette.Spent, 34f);
            RectTransform crown = RjcUi.Stretch(plate, "Crown", 12f, 12f, 12f, 12f);
            RjcUi.Picture(crown, art == null ? null : art.Crown(i + 1), i == 1 ? RjcPalette.Deep : RjcPalette.Warm);
            RjcUi.SetAngle(plate, i == 1 ? 24f : -24f);
        }
    }

    /// <summary>The budget: four marks, one of them already spent.</summary>
    private void DrawBudgetDiagram(RectTransform host)
    {
        RjcArt art = RjcArt.Instance;
        for (int i = 0; i < 4; i++)
        {
            RectTransform mark = RjcUi.Local(host, "Mark" + i.ToString(), -72f + 48f * i, 0f, 34f, 76f);
            RjcUi.Plate(mark, art == null ? null : art.Plate, i < 3 ? RjcPalette.Gold : RjcPalette.Spent, 14f);
        }
    }

    /// <summary>The key order: two crests with their ordinal under each, the first one lit.</summary>
    private void DrawWardDiagram(RectTransform host)
    {
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        for (int i = 0; i < 2; i++)
        {
            RectTransform crest = RjcUi.Local(host, "Crest" + i.ToString(), -52f + 104f * i, -18f, 86f, 86f);
            RjcUi.Plate(crest, art == null ? null : art.Plate, i == 0 ? RjcPalette.Gold : RjcPalette.Spent, 18f);
            RectTransform crown = RjcUi.Stretch(crest, "Crown", 14f, 14f, 14f, 14f);
            RjcUi.Picture(crown, art == null ? null : art.Crown(i + 3), i == 0 ? RjcPalette.Deep : RjcPalette.Warm);

            RectTransform ordinal = RjcUi.Local(host, "Ordinal" + i.ToString(), -52f + 104f * i, 62f, 86f, 46f);
            RjcUi.Label(ordinal, font, (i + 1).ToString(), RjcConfig.LabelSize, RjcPalette.Parchment);
        }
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
