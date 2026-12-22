using UnityEngine;

/// <summary>
/// The one colour table of the app: gilt on near-black velvet, with a jester crimson and a
/// royal violet as the two accents that are allowed to be loud.
///
/// Every colour meant for TEXT here is LIGHT, and that is not a style choice. The whole app
/// shares ONE font material carrying ONE near-black outline, so a dark glyph is painted over
/// by its own outline and collapses into a blot. The bright accent is therefore spent on
/// borders, pips, rims and VALUE text, while the primary call to action is a DEEP gilt plate
/// with a cream caption - never a bright plate with a dark one.
///
/// Crimson and violet come in two strengths for the same reason: the saturated pair is for
/// fills and rims, the lifted pair for the few words that have to be said in that colour.
/// </summary>
public static class RjcPalette
{
    /// <summary>Near-black velvet. The page ground and the shared text outline.</summary>
    public static Color Deep { get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);

    /// <summary>The dark cloth a sheet or control strip is cut from.</summary>
    public static Color Surface { get; } = new Color(0.078431f, 0.078431f, 0.094118f, 1f);

    /// <summary>A raised card face: pop bodies, ledger cards, option rows.</summary>
    public static Color Card { get; } = new Color(0.109804f, 0.109804f, 0.141176f, 1f);

    /// <summary>Warm brass shadow: the recess inside a seal plate or a bar track.</summary>
    public static Color Warm { get; } = new Color(0.117647f, 0.101961f, 0.078431f, 1f);

    /// <summary>Gilt. Borders, lit wards, matched rims, the pips of a crown rating.</summary>
    public static Color Gold { get; } = new Color(0.831373f, 0.686275f, 0.215686f, 1f);

    /// <summary>Pale gilt. Headings, numerals, the caption of a secondary key.</summary>
    public static Color PaleGold { get; } = new Color(0.960784f, 0.843137f, 0.478431f, 1f);

    /// <summary>Deep gilt. The fill of the primary call to action, so its cream caption has
    /// something dark to stand on while the plate still reads as gold leaf.</summary>
    public static Color DeepGold { get; } = new Color(0.431373f, 0.329412f, 0.086275f, 1f);

    /// <summary>Candle cream: the caption on a deep gilt plate.</summary>
    public static Color Cream { get; } = new Color(0.968627f, 0.925490f, 0.823529f, 1f);

    /// <summary>Parchment. Body text, hints, par lines.</summary>
    public static Color Parchment { get; } = new Color(0.788235f, 0.760784f, 0.705882f, 1f);

    /// <summary>Jester crimson, for FILLS: a wrong strike, the bell notch, a warning plate.</summary>
    public static Color Crimson { get; } = new Color(0.701961f, 0.149020f, 0.231373f, 1f);

    /// <summary>Lifted crimson, the only crimson used for WORDS.</summary>
    public static Color CrimsonText { get; } = new Color(0.890196f, 0.337255f, 0.419608f, 1f);

    /// <summary>Royal violet, for fills: brazier glow and the ward charge sweep.</summary>
    public static Color Violet { get; } = new Color(0.419608f, 0.184314f, 0.627451f, 1f);

    /// <summary>Lifted violet, for the rare word said in violet.</summary>
    public static Color VioletText { get; } = new Color(0.705882f, 0.560784f, 0.901961f, 1f);

    /// <summary>Tarnished brass: a spent move mark, an unlit ward, a locked card.</summary>
    public static Color Spent { get; } = new Color(0.227451f, 0.207843f, 0.156863f, 1f);

    /// <summary>The caption of a control that cannot be used yet.</summary>
    public static Color SpentText { get; } = new Color(0.541176f, 0.505882f, 0.431373f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the velvet ground. An unlit ward is the same brass as a
    /// lit one, just drained of its light, so the two read as one object in two states.</summary>
    public static Color Drained(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Deep.r * amount,
                         source.g * keep + Deep.g * amount,
                         source.b * keep + Deep.b * amount,
                         source.a);
    }
}
