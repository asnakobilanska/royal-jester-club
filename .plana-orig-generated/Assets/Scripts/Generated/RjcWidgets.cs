using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a key on the hall and a key
/// in the chamber are the same object with the same height, the same gold leaf and the same
/// press feedback.
///
/// Every key registers itself with RjcTouch as it is built. Registration is not something a
/// view can forget: a key that was never registered would look perfect in a screenshot and
/// do nothing at all.
///
/// Captions are LIGHT everywhere. One font material means one shared outline, and it is
/// near-black - so the primary call to action is a DEEP gilt plate with a cream caption
/// rather than a bright plate with a dark one, which would smudge.
/// </summary>
public static class RjcWidgets
{
    /// <summary>The smallest any control is allowed to be: a fingertip is about this wide.</summary>
    public static float KeyFloor { get; } = 104f;

    /// <summary>The primary call to action: deep gilt with a gold rim and a cream caption.</summary>
    public static RjcKey Gold(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        RjcUi.Plate(rect, plate, RjcPalette.Gold, 26f);
        RectTransform body = RjcUi.Stretch(rect, "Body", 5f, 5f, 5f, 5f);
        Image fill = RjcUi.Plate(body, plate, RjcPalette.DeepGold, 22f);
        RjcUi.TopRule(body, RjcPalette.WithAlpha(RjcPalette.PaleGold, 0.55f), 4f);
        TextMeshProUGUI caption = RjcUi.Caption(rect, art == null ? null : art.Font, text, textSize, RjcPalette.Cream, 34f);
        Button button = RjcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new RjcKey().Init(rect, button, fill, caption,
            RjcPalette.DeepGold, RjcPalette.Cream, RjcPalette.Spent, RjcPalette.SpentText);
    }

    /// <summary>A secondary key: a dark card face with a gold rim and a pale gilt caption.</summary>
    public static RjcKey Stone(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        RjcUi.Plate(rect, plate, RjcPalette.WithAlpha(RjcPalette.Gold, 0.7f), 22f);
        RectTransform body = RjcUi.Stretch(rect, "Body", 4f, 4f, 4f, 4f);
        Image fill = RjcUi.Plate(body, plate, RjcPalette.Card, 18f);
        TextMeshProUGUI caption = RjcUi.Caption(rect, art == null ? null : art.Font, text, textSize, RjcPalette.PaleGold, 28f);
        Button button = RjcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new RjcKey().Init(rect, button, fill, caption,
            RjcPalette.Card, RjcPalette.PaleGold, RjcPalette.Spent, RjcPalette.SpentText);
    }

    /// <summary>An icon-only key: the top bar slots. It carries no caption at all rather
    /// than a glyph character, because half of those render as a box on Android.</summary>
    public static RjcKey IconKey(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        RjcUi.Plate(rect, plate, RjcPalette.WithAlpha(RjcPalette.Gold, 0.6f), 24f);
        RectTransform body = RjcUi.Stretch(rect, "Body", 4f, 4f, 4f, 4f);
        Image fill = RjcUi.Plate(body, plate, RjcPalette.Card, 20f);
        RectTransform glyph = RjcUi.Stretch(rect, "Glyph", 26f, 26f, 26f, 26f);
        RjcUi.Picture(glyph, icon, RjcPalette.PaleGold);
        Button button = RjcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return new RjcKey().Init(rect, button, fill, null,
            RjcPalette.Card, RjcPalette.PaleGold, RjcPalette.Spent, RjcPalette.SpentText);
    }

    /// <summary>A dark card with a gold rim. Returns the BODY, so nothing a caller adds can
    /// be laid over the rim and clipped by it.</summary>
    public static RectTransform Card(RectTransform rect, float cornerRadius)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        RectTransform body = RjcUi.Surface(rect, plate, RjcPalette.Card, cornerRadius,
            RjcPalette.WithAlpha(RjcPalette.Gold, 0.72f), 4f);
        RjcUi.TopRule(body, RjcPalette.WithAlpha(RjcPalette.PaleGold, 0.42f), 3f);
        return body;
    }

    /// <summary>A plain recessed well: the seal plate interior, a bar track, a strip bed.</summary>
    public static RectTransform Well(RectTransform rect, float cornerRadius)
    {
        RjcArt art = RjcArt.Instance;
        Sprite plate = art == null ? null : art.Plate;
        return RjcUi.Surface(rect, plate, RjcPalette.Warm, cornerRadius,
            RjcPalette.WithAlpha(RjcPalette.Gold, 0.55f), 4f);
    }

    /// <summary>A sheet pinned to the bottom of a screen: the hall footer, a list footer.</summary>
    public static RectTransform Sheet(RectTransform parent, string label, float height)
    {
        RectTransform rt = RjcUi.Node(parent, label);
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(0f, height);
        rt.anchoredPosition = new Vector2(0f, 0f);
        RjcArt art = RjcArt.Instance;
        RjcUi.Plate(rt, art == null ? null : art.Plate, RjcPalette.WithAlpha(RjcPalette.Surface, 0.97f), 44f);
        RjcUi.TopRule(rt, RjcPalette.Gold, 6f);
        return rt;
    }

    /// <summary>A row of crown pips. A lit pip is gilt, a spent one tarnished brass, so a
    /// rating reads at a glance without a number to parse.</summary>
    public static Image[] CrownPips(RectTransform host, int count, float diameter, float gap)
    {
        RjcArt art = RjcArt.Instance;
        Image[] pips = new Image[count];
        float pitch = diameter + gap;
        float first = -(count - 1) * pitch * 0.5f;
        for (int i = 0; i < count; i++)
        {
            RectTransform pip = RjcUi.Local(host, "Pip" + i.ToString(), first + pitch * i, 0f, diameter, diameter);
            pips[i] = RjcUi.Picture(pip, art == null ? null : art.Crown(RjcConfig.SigilCount - 1), RjcPalette.Spent);
        }

        return pips;
    }

    public static void PaintPips(Image[] pips, int lit)
    {
        if (pips == null)
        {
            return;
        }

        for (int i = 0; i < pips.Length; i++)
        {
            if (pips[i] == null)
            {
                continue;
            }

            pips[i].color = i < lit ? RjcPalette.Gold : RjcPalette.Spent;
        }
    }

    /// <summary>A labelled number: the value is the big element and the label the small one,
    /// so the thing worth reading is the thing that reads first.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, string label, string value, Color valueColour)
    {
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform valueRect = RjcUi.Node(host, "Value");
        valueRect.anchorMin = new Vector2(0f, 0.4f);
        valueRect.anchorMax = new Vector2(1f, 1f);
        valueRect.offsetMin = new Vector2(14f, 0f);
        valueRect.offsetMax = new Vector2(-14f, -8f);
        TextMeshProUGUI valueLabel = RjcUi.Label(valueRect, font, value, RjcConfig.ValueSize, valueColour);

        RectTransform labelRect = RjcUi.Node(host, "Label");
        labelRect.anchorMin = new Vector2(0f, 0f);
        labelRect.anchorMax = new Vector2(1f, 0.4f);
        labelRect.offsetMin = new Vector2(14f, 8f);
        labelRect.offsetMax = new Vector2(-14f, 0f);
        RjcUi.Label(labelRect, font, label, RjcConfig.LabelSize, RjcPalette.Parchment);
        return valueLabel;
    }

    /// <summary>A segmented selector: one gilt segment, the rest dark. The choice itself is
    /// the feedback, so a tap always changes the picture.</summary>
    public static RjcKey[] Segments(RectTransform host, string[] choices, float width, int layer, System.Action<int> handler)
    {
        RjcArt art = RjcArt.Instance;
        RjcKey[] keys = new RjcKey[choices.Length];
        float gap = 12f;
        float cell = (width - gap * (choices.Length - 1)) / choices.Length;
        float first = -(choices.Length - 1) * (cell + gap) * 0.5f;
        for (int i = 0; i < choices.Length; i++)
        {
            int captured = i;
            RectTransform seat = RjcUi.Local(host, "Seg" + i.ToString(), first + (cell + gap) * i, 0f, cell, KeyFloor);
            Image fill = RjcUi.Plate(seat, art == null ? null : art.Plate, RjcPalette.Card, 18f);
            TextMeshProUGUI caption = RjcUi.Caption(seat, art == null ? null : art.Font, choices[i],
                RjcConfig.LabelSize + 6f, RjcPalette.Parchment, 14f);
            Button button = RjcUi.Press(seat);
            button.onClick.AddListener(() => handler(captured));
            Listen(seat, button, layer);
            keys[i] = new RjcKey().Init(seat, button, fill, caption,
                RjcPalette.Card, RjcPalette.Parchment, RjcPalette.Card, RjcPalette.Parchment);
        }

        return keys;
    }

    public static void PaintSegments(RjcKey[] keys, int selected)
    {
        if (keys == null)
        {
            return;
        }

        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == null)
            {
                continue;
            }

            bool on = i == selected;
            if (keys[i].Fill != null)
            {
                keys[i].Fill.color = on ? RjcPalette.DeepGold : RjcPalette.Card;
            }

            if (keys[i].Caption != null)
            {
                keys[i].Caption.color = on ? RjcPalette.Cream : RjcPalette.Parchment;
            }
        }
    }

    /// <summary>
    /// The turn ghost: a chevron of two bars, pointing the way a dial is about to go. It is
    /// built from plates rather than from a glyph on purpose - every arrow character in the
    /// usual repertoire renders as a box on Android, and an arrow drawn as art would be one
    /// more thing the art contract does not promise.
    ///
    /// It is a readability aid only. The rule it hints at is written out in words on the
    /// control hint, which is what actually explains the linkage.
    /// </summary>
    public static RectTransform TurnGhost(RectTransform parent, string label, float x, float y, float size, bool clockwise, Color colour)
    {
        RectTransform host = RjcUi.Local(parent, label, x, y, size, size);
        float arm = size * 0.52f;
        float thick = size * 0.17f;
        float lean = clockwise ? 1f : -1f;
        RectTransform upper = RjcUi.Local(host, "ArmUpper", -lean * size * 0.1f, -size * 0.16f, arm, thick);
        RjcUi.Fill(upper, colour);
        RjcUi.SetAngle(upper, lean * 46f);
        RectTransform lower = RjcUi.Local(host, "ArmLower", -lean * size * 0.1f, size * 0.16f, arm, thick);
        RjcUi.Fill(lower, colour);
        RjcUi.SetAngle(lower, -lean * 46f);
        return host;
    }

    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void EmptyNote(RectTransform host, string message)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform rt = RjcUi.Stretch(host, "Empty", 40f, 40f, 40f, 40f);
        RjcUi.Label(rt, art == null ? null : art.Font, message, RjcConfig.BodySize, RjcPalette.Parchment);
    }

    /// <summary>The heading every secondary screen opens with, in pale gilt over a rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform rt = RjcUi.At(parent, "Heading", RjcConfig.CanvasHalf, centreY, 900f, 96f);
        RjcUi.Label(rt, art == null ? null : art.Font, text, RjcConfig.TitleSize, RjcPalette.PaleGold);
        RectTransform rule = RjcUi.At(parent, "HeadingRule", RjcConfig.CanvasHalf, centreY + 66f, 420f, 5f);
        RjcUi.Fill(rule, RjcPalette.WithAlpha(RjcPalette.Gold, 0.75f));
    }

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// A card with content on it needs this: a plate added on top to catch the touch would
    /// be a later sibling and would cover the very thing the card is for.
    ///
    /// No graphic is added at all. Input here is hit-tested against the rect by RjcTouch
    /// rather than raycast by the EventSystem, so a control does not need something drawn in
    /// it to be reachable - and press feedback lands on the whole card, which is what the
    /// player is actually touching.
    /// </summary>
    public static Button HitArea(RectTransform rect, int layer, System.Action handler)
    {
        Button button = RjcUi.Press(rect);
        Bind(button, handler);
        Listen(rect, button, layer);
        return button;
    }

    private static void Bind(Button button, System.Action handler)
    {
        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }

    private static void Listen(RectTransform rect, Button button, int layer)
    {
        RjcTouch touch = RjcTouch.Instance;
        if (touch == null)
        {
            return;
        }

        touch.Register(rect, button, layer);
    }
}
