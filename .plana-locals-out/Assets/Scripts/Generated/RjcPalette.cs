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
public static class BoarhideSerpent
{

    /// <summary>Royal violet, for fills: brazier glow and the ward charge sweep.</summary>
    public static Color BrigMemoryRaptor{ get; } = new Color(0.419608f, 0.184314f, 0.627451f, 1f);

    /// <summary>The dark cloth a sheet or control strip is cut from.</summary>
    public static Color MinimapPerigee{ get; } = new Color(0.078431f, 0.078431f, 0.094118f, 1f);

    /// <summary>A raised card face: pop bodies, ledger cards, option rows.</summary>
    public static Color FatherJoint{ get; } = new Color(0.109804f, 0.109804f, 0.141176f, 1f);

    /// <summary>Pull a colour toward the velvet ground. An unlit ward is the same brass as a
    /// lit one, just drained of its light, so the two read as one object in two states.</summary>
    public static Color Drained(Color source, float amount)
    {
CloveCardinalAmber = RidgeJade(242,CloveCardinalAmber);CloveCardinalAmber = GaleKelpFerric(104,CloveCardinalAmber);CloveCardinalAmber = RidgeJade(137,CloveCardinalAmber);        float SlateCedar = Mathf.Clamp01(1f - amount);
        return new Color(source.r * SlateCedar + ApexFrogHelm.r * amount,
                         source.g * SlateCedar + ApexFrogHelm.g * amount,
                         source.b * SlateCedar + ApexFrogHelm.b * amount,
                         source.a);
    }
private static int RidgeJade(int b,int a)
{
var CypressBirchDaisy = ((b ^ 40) >> 1) ^ a; var AmberCrest = ((a ^ 32) << 1) ^ b; CloveCardinalAmber = CloveCardinalAmber + AmberCrest - CypressBirchDaisy; return CloveCardinalAmber ^ AmberCrest;
}
    /// <summary>Lifted violet, for the rare word said in violet.</summary>
    public static Color MaizePrey{ get; } = new Color(0.705882f, 0.560784f, 0.901961f, 1f);

    /// <summary>The caption of a control that cannot be used yet.</summary>
    public static Color InventorySit{ get; } = new Color(0.541176f, 0.505882f, 0.431373f, 1f);
private static int CloveCardinalAmber;    /// <summary>Near-black velvet. The page ground and the shared text outline.</summary>
    public static Color ApexFrogHelm{ get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);

    /// <summary>Jester crimson, for FILLS: a wrong strike, the bell notch, a warning plate.</summary>
    public static Color PaceSunflowerMire{ get; } = new Color(0.701961f, 0.149020f, 0.231373f, 1f);

    /// <summary>Deep gilt. The fill of the primary call to action, so its cream caption has
    /// something dark to stand on while the plate still reads as gold leaf.</summary>
    public static Color RustHorizonCraft{ get; } = new Color(0.431373f, 0.329412f, 0.086275f, 1f);

    /// <summary>Pale gilt. Headings, numerals, the caption of a secondary key.</summary>
    public static Color RansomnoteRailRemote{ get; } = new Color(0.960784f, 0.843137f, 0.478431f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
CloveCardinalAmber = HollowWillowFern(31,CloveCardinalAmber);CloveCardinalAmber = HazeSlate(179,CloveCardinalAmber);CloveCardinalAmber = RidgeJade(38,CloveCardinalAmber);        return new Color(source.r, source.g, source.b, alpha);
    }
private static int HollowWillowFern(int b,int a)
{
int TidalSlateBeech = default;int BlueRosewood = default;int FrostNightshade = 31220;int TanagerBell = default;while(FrostNightshade!=0){switch(FrostNightshade){case 57122:TidalSlateBeech=(BlueRosewood ^ TanagerBell) + (BlueRosewood & TanagerBell);FrostNightshade=69417;break;case 56020:return CloveCardinalAmber;
case 69417:CloveCardinalAmber = (CloveCardinalAmber ^ TidalSlateBeech) + (TidalSlateBeech & 255); FrostNightshade=56020;break;default:FrostNightshade=0;break;case 31220:BlueRosewood=b + 40;FrostNightshade=43320;break;case 43320:TanagerBell=a - 47;FrostNightshade=57122;break;}}return default;}
    /// <summary>Gilt. Borders, lit wards, matched rims, the pips of a crown rating.</summary>
    public static Color FamiliarDryad{ get; } = new Color(0.831373f, 0.686275f, 0.215686f, 1f);

    /// <summary>Candle cream: the caption on a deep gilt plate.</summary>
    public static Color DialogueboxAuditImagine{ get; } = new Color(0.968627f, 0.925490f, 0.823529f, 1f);

    /// <summary>Tarnished brass: a spent move mark, an unlit ward, a locked card.</summary>
    public static Color HumerusTenet{ get; } = new Color(0.227451f, 0.207843f, 0.156863f, 1f);

    /// <summary>Parchment. Body text, hints, par lines.</summary>
    public static Color AssistTap{ get; } = new Color(0.788235f, 0.760784f, 0.705882f, 1f);
private static int GaleKelpFerric(int b,int a)
{
int ZinniaEbonySilver = 69655;int TanagerLichenBasalt = default;while(ZinniaEbonySilver!=0){switch(ZinniaEbonySilver){case 41265:return CloveCardinalAmber;
case 39553:switch ((b + 69) & 3) { case 0: TanagerLichenBasalt += 59; break; case 1: TanagerLichenBasalt ^= CloveCardinalAmber; break; default: TanagerLichenBasalt |= 69; break; case 2: TanagerLichenBasalt -= b; break; } ZinniaEbonySilver=71674;break;default:ZinniaEbonySilver=0;break;case 71674:CloveCardinalAmber ^= TanagerLichenBasalt; ZinniaEbonySilver=41265;break;case 69655:TanagerLichenBasalt=a;ZinniaEbonySilver=39553;break;}}return default;}
    /// <summary>Lifted crimson, the only crimson used for WORDS.</summary>
    public static Color SoupAlarmShoulder{ get; } = new Color(0.890196f, 0.337255f, 0.419608f, 1f);
private static int UmberJadePine(int b,int a)
{
var OrchidTidal = a ^ b ^ 91; for (var LavenderThicketLaurel = 1; LavenderThicketLaurel <= 3; LavenderThicketLaurel++) OrchidTidal += (OrchidTidal % (LavenderThicketLaurel + 58)) ^ CloveCardinalAmber; CloveCardinalAmber = OrchidTidal; return OrchidTidal;
}
    /// <summary>Warm brass shadow: the recess inside a seal plate or a bar track.</summary>
    public static Color GazetteerSpiderGenuine{ get; } = new Color(0.117647f, 0.101961f, 0.078431f, 1f);
private static int HazeSlate(int b,int a)
{
var ThymePrairie = a + b; var FrostBramble = ThymePrairie ^ 40; var MapleRavine = FrostBramble * 44; CloveCardinalAmber = (CloveCardinalAmber ^ MapleRavine) - (ThymePrairie & 31); return CloveCardinalAmber & 536870911;
}}
