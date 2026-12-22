using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity serializes an asset by GUID, so these bindings survive every renaming pass -
/// which is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five crown sigils are the five themed symbols the art contract draws, used here as
/// the crowns on the dials, on the seal and on the ward crests. The two button plates are
/// drawn PICTURES with their own painted bodies and borders, not transparent-centred
/// 9-slices, so no control is cut from them - chrome comes from the engine plate, which is
/// the only surface guaranteed to take this palette cleanly.
/// </summary>
public sealed class RjcArt : MonoBehaviour
{
    [SerializeField] private Sprite _bgSplash;
    [SerializeField] private Sprite _bgMain;
    [SerializeField] private Sprite _bgGame;
    [SerializeField] private Sprite _logo;
    [SerializeField] private Sprite _iconHome;
    [SerializeField] private Sprite _iconPause;
    [SerializeField] private Sprite _crownSun;
    [SerializeField] private Sprite _crownMoon;
    [SerializeField] private Sprite _crownThorn;
    [SerializeField] private Sprite _crownBell;
    [SerializeField] private Sprite _crownKey;
    [SerializeField] private Sprite _buttonRect;
    [SerializeField] private Sprite _buttonRound;
    [SerializeField] private Sprite _plate;
    [SerializeField] private TMP_FontAsset _font;

    private Sprite[] _crowns;

    public static RjcArt Instance { get; private set; }

    /// <summary>The abstract jester-crown mark. It carries no letters, here or anywhere.</summary>
    public Sprite Logo { get { return this._logo; } }

    public Sprite IconHome { get { return this._iconHome; } }

    public Sprite IconPause { get { return this._iconPause; } }

    /// <summary>The engine 9-slice every plate, card and bar is cut from. A project where it
    /// fails to resolve still draws crisp rectangles, which suits brass hardware anyway.</summary>
    public Sprite Plate { get { return this._plate; } }

    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling, even though chrome is cut from the engine plate.</summary>
    public Sprite ButtonRect { get { return this._buttonRect; } }

    public Sprite ButtonRound { get { return this._buttonRound; } }

    public TMP_FontAsset Font { get { return this._font; } }

    /// <summary>The chamber interior: the one full backdrop the art contract really draws.</summary>
    public Sprite BgGame { get { return this.Backdrop(this._bgGame, this._bgMain); } }

    /// <summary>The audience hall behind the menu.</summary>
    public Sprite BgMain { get { return this.Backdrop(this._bgMain, this._bgGame); } }

    /// <summary>The gate the brand card stands on.</summary>
    public Sprite BgSplash { get { return this.Backdrop(this._bgSplash, this._bgGame); } }

    /// <summary>One of the five crown sigils, by index, wrapped so a caller never has to
    /// range-check what the forge handed it.</summary>
    public Sprite Crown(int index)
    {
        Sprite[] crowns = this.Crowns();
        if (crowns.Length == 0)
        {
            return null;
        }

        int at = index % crowns.Length;
        if (at < 0)
        {
            at = at + crowns.Length;
        }

        return crowns[at];
    }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// A tiny sprite spread over 2400 units is a blurry smear, and no gate catches that, so
    /// anything below the floor is refused here and the chamber art is used instead.
    /// </summary>
    private Sprite Backdrop(Sprite wanted, Sprite spare)
    {
        if (this.WideEnough(wanted))
        {
            return wanted;
        }

        if (this.WideEnough(spare))
        {
            return spare;
        }

        return null;
    }

    private bool WideEnough(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= RjcConfig.BackdropFloorPx;
    }

    private Sprite[] Crowns()
    {
        if (this._crowns == null)
        {
            this._crowns = new Sprite[] { this._crownSun, this._crownMoon, this._crownThorn, this._crownBell, this._crownKey };
        }

        return this._crowns;
    }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }
}
