using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the court pause, and the confirmation the
/// reset asks for.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its
/// keys one layer above everything under it, and RjcTouch only ever picks from the highest
/// live layer, so the screen beneath becomes unreachable the moment the card opens and
/// reachable again the moment it closes. There is no state for a path to forget to clear.
///
/// The scrim is a graphic like any other and does NOT block anything by itself - it is there
/// so the card reads as being in front, which a screenshot has to show.
/// </summary>
public sealed class RjcModal
{
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int Layer { get; } = 10;

    private const float CardWidth = 900f;
    private const float Rim = 4f;
    private const float Pad = 44f;
    private const float HeaderHeight = 108f;
    private const float BodyHeight = 92f;
    private const float KeyHeight = 128f;
    private const float KeyGap = 22f;

    private RectTransform _root;
    private RectTransform _body;

    public bool Open
    {
        get { return this._root != null && this._root.gameObject.activeSelf; }
    }

    /// <summary>Build the card, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public RjcModal Init(RectTransform host)
    {
        this._root = RjcUi.Stretch(host, "Modal", 0f, 0f, 0f, 0f);
        RjcUi.Fill(this._root, RjcPalette.WithAlpha(RjcPalette.Deep, 0.78f));
        this._root.gameObject.SetActive(false);
        return this;
    }

    public void Hide()
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        this._root.gameObject.SetActive(false);
    }

    /// <summary>
    /// Raise a card with a header, a body line and up to two keys. The card is rebuilt each
    /// time rather than reused: a pause card and a reset question are different questions,
    /// and a reused card is how one of them ends up wearing the other one caption.
    /// </summary>
    public void Show(string header, string body, string primary, System.Action onPrimary,
                     string secondary, System.Action onSecondary)
    {
        if (this._root == null)
        {
            return;
        }

        this.ClearKeys();
        RjcArt art = RjcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int keys = secondary == null ? 1 : 2;
        float height = Pad * 2f + HeaderHeight + BodyHeight + KeyHeight * keys + KeyGap * keys;
        RectTransform card = RjcUi.Local(this._root, "Card", 0f, 0f, CardWidth, height);
        this._body = RjcWidgets.Card(card, 40f);

        float inner = CardWidth - Rim * 2f;
        float row = Pad + HeaderHeight * 0.5f;
        RectTransform headerRect = RjcUi.At(this._body, "Header", inner * 0.5f, row, inner - Pad, HeaderHeight);
        RjcUi.Label(headerRect, font, header, RjcConfig.TitleSize, RjcPalette.PaleGold);

        row = row + HeaderHeight * 0.5f + BodyHeight * 0.5f;
        RectTransform bodyRect = RjcUi.At(this._body, "Body", inner * 0.5f, row, inner - Pad, BodyHeight);
        RjcUi.Label(bodyRect, font, body, RjcConfig.BodySize, RjcPalette.Parchment);

        row = row + BodyHeight * 0.5f + KeyGap + KeyHeight * 0.5f;
        RectTransform first = RjcUi.At(this._body, "PrimaryKey", inner * 0.5f, row, inner - Pad * 1.4f, KeyHeight);
        RjcWidgets.Gold(first, primary, RjcConfig.CtaSize, Layer, onPrimary);

        if (secondary != null)
        {
            row = row + KeyHeight * 0.5f + KeyGap + KeyHeight * 0.5f;
            RectTransform second = RjcUi.At(this._body, "SecondaryKey", inner * 0.5f, row, inner - Pad * 1.4f, KeyHeight);
            RjcWidgets.Stone(second, secondary, RjcConfig.CtaSize, Layer, onSecondary);
        }

        this._root.gameObject.SetActive(true);
        this._root.SetAsLastSibling();
    }

    private void ClearKeys()
    {
        if (this._root == null)
        {
            return;
        }

        RjcTouch touch = RjcTouch.Instance;
        if (touch != null)
        {
            touch.UnregisterUnder(this._root);
        }

        RjcUi.Clear(this._root);
        this._body = null;
    }
}
