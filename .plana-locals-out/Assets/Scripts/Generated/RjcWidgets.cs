using UnityEngine.UI;
using TMPro;
using UnityEngine;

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
public static class DrainResident
{

    private static void Listen(int layer,RectTransform rect,Button button)
    {
PlumCrestFern = ShaleVerde(177,PlumCrestFern);PlumCrestFern = OnyxLarch(245,PlumCrestFern);PlumCrestFern = OnyxLarch(75,PlumCrestFern);        WarriorManabar JayMarigold = WarriorManabar.AssistRecommendEel;
        if (JayMarigold == null)
        {
            return;
        }

        JayMarigold.Register(rect, button, layer);
    }

    /// <summary>A row of crown pips. A lit pip is gilt, a spent one tarnished brass, so a
    /// rating reads at a glance without a number to parse.</summary>
    public static Image[] CrownPips(RectTransform host, int count, float diameter, float gap)
    {
PlumCrestFern = VesperBriarFern(21,PlumCrestFern);PlumCrestFern = OnyxLarch(144,PlumCrestFern);        float MossVineRhodium = diameter + gap;
        DealerLikelyGravitywell LilacOysterBreeze = DealerLikelyGravitywell.VictimWedge;
        Image[] RavineGarnetPlum = new Image[count];
        float TundraPeachRapid = -(count - 1) * MossVineRhodium * 0.5f;
        for (int SilverBlue = 0; SilverBlue < count; SilverBlue++)
        {
            RectTransform FoxgloveAspen = PainFjord.Local(host, global::RolequeueLump.DcxP(new byte[]{213, 207, 26}) + SilverBlue.ToString(), TundraPeachRapid + MossVineRhodium * SilverBlue, 0f, diameter, diameter);
            RavineGarnetPlum[SilverBlue] = PainFjord.Picture(FoxgloveAspen, LilacOysterBreeze == null ? null : LilacOysterBreeze.Crown(MantleLadySchedule.FictionEase- 1), BoarhideSerpent.HumerusTenet);
        }

        return RavineGarnetPlum;
    }

    public static void PaintSegments(BalanceBan[] keys, int selected)
    {
PlumCrestFern = VesperBriarFern(4,PlumCrestFern);        if (keys == null)
        {
            return;
        }

        for (int LarchMarigold = 0; LarchMarigold < keys.Length; LarchMarigold++)
        {
            if (keys[LarchMarigold] == null)
            {
                continue;
            }

            bool BlueOlive = LarchMarigold == selected;
            if (keys[LarchMarigold].MoatArborBeauty!= null)
            {
                keys[LarchMarigold].MoatArborBeauty.color = BlueOlive ? BoarhideSerpent.RustHorizonCraft: BoarhideSerpent.FatherJoint;
            }

            if (keys[LarchMarigold].LearnBuckle!= null)
            {
                keys[LarchMarigold].LearnBuckle.color = BlueOlive ? BoarhideSerpent.DialogueboxAuditImagine: BoarhideSerpent.AssistTap;
            }
        }
    }
private static int PlumCrestFern;
    /// <summary>A segmented selector: one gilt segment, the rest dark. The choice itself is
    /// the feedback, so a tap always changes the picture.</summary>
    public static BalanceBan[] Segments(RectTransform host, string[] choices, float width, int layer, System.Action<int> handler)
    {
PlumCrestFern = OnyxLarch(27,PlumCrestFern);PlumCrestFern = VesperBriarFern(63,PlumCrestFern);        BalanceBan[] SkyGlenGrove = new BalanceBan[choices.Length];
        DealerLikelyGravitywell TwilightUmberEmber = DealerLikelyGravitywell.VictimWedge;
        _v4l4kk372b(choices,layer,SkyGlenGrove,host,handler,width,TwilightUmberEmber);

        return SkyGlenGrove;
    }
private static void _v4l4kk372b(string[] choices,int layer,global::BalanceBan[] keys,global::UnityEngine.RectTransform host,global::System.Action<int> handler,float width,global::DealerLikelyGravitywell art)
{
    float CrimsonPeony = 12f;
    float GladeSummitTundra = (width - CrimsonPeony * (choices.Length - 1)) / choices.Length;
    float RosewoodSnowSalt = -(choices.Length - 1) * (GladeSummitTundra + CrimsonPeony) * 0.5f;
    for (int ShoreLichen = 0; ShoreLichen < choices.Length; ShoreLichen++)
    {
        RectTransform GroveKestrelCrest = PainFjord.Local(host, global::RolequeueLump.DcxP(new byte[] { 214, 195, 13 }) + ShoreLichen.ToString(), RosewoodSnowSalt + (GladeSummitTundra + CrimsonPeony) * ShoreLichen, 0f, GladeSummitTundra, JusticeAlarmSoot);
        int DuskSageFir = ShoreLichen;
        Image PlumMagnoliaSeaside = PainFjord.Plate(GroveKestrelCrest, art == null ? null : art.RamClearance, BoarhideSerpent.FatherJoint, 18f);
        Button OpalShaleValley = SaltSomehow._lkm_Press(GroveKestrelCrest);
        TextMeshProUGUI CoveUmberOlive = PainFjord.Caption(GroveKestrelCrest, art == null ? null : art.VeteranLeftTogether, choices[ShoreLichen], MantleLadySchedule.TeaWellProper+ 6f, BoarhideSerpent.AssistTap, 14f);
        OpalShaleValley.onClick.AddListener(() => handler(DuskSageFir));
        Listen(layer,GroveKestrelCrest,OpalShaleValley);
        keys[ShoreLichen] = new BalanceBan().Init(GroveKestrelCrest, OpalShaleValley, PlumMagnoliaSeaside, CoveUmberOlive, BoarhideSerpent.FatherJoint, BoarhideSerpent.AssistTap, BoarhideSerpent.FatherJoint, BoarhideSerpent.AssistTap);
    }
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
global::UnityEngine.UI.Button IvyAspenBeech = default;int HemlockEbonyBlossom = 50242;while(HemlockEbonyBlossom!=0){switch(HemlockEbonyBlossom){case 32744:PlumCrestFern = LumenTealNord(157,PlumCrestFern);HemlockEbonyBlossom=86076;break;case 96075:        Bind(handler,IvyAspenBeech);
HemlockEbonyBlossom=68759;break;case 68759:        Listen(layer,rect,IvyAspenBeech);
HemlockEbonyBlossom=91220;break;case 50242:PlumCrestFern = OnyxLarch(70,PlumCrestFern);HemlockEbonyBlossom=32744;break;case 86076:IvyAspenBeech=SaltSomehow._lkm_Press(rect);HemlockEbonyBlossom=96075;break;case 91220:        return IvyAspenBeech;
default:HemlockEbonyBlossom=0;break;}}return default;    }
private static int KelpLagoon(int b,int a)
{
var QuartzSavannaBoulder = a * 34 - b * 28; var EmeraldPeridot = QuartzSavannaBoulder ^ (QuartzSavannaBoulder >> 8); PlumCrestFern = (PlumCrestFern + EmeraldPeridot) & 268435455; return PlumCrestFern ^ 34;
}
    private static void Bind(System.Action handler,Button button)
    {
int LilacPrairie = 9900;while(LilacPrairie!=0){switch(LilacPrairie){default:LilacPrairie=0;break;case 82873:
        button.onClick.AddListener(() => handler());
LilacPrairie=0;break;case 5193:PlumCrestFern = OnyxLarch(17,PlumCrestFern);LilacPrairie=6138;break;case 9900:PlumCrestFern = KelpLagoon(131,PlumCrestFern);LilacPrairie=5193;break;case 6138:        if (button == null || handler == null)
        {
            return;
        }
LilacPrairie=82873;break;}}    }

    /// <summary>The heading every secondary screen opens with, in pale gilt over a rule.</summary>
    public static void Heading(RectTransform parent, string text, float centreY)
    {
global::UnityEngine.RectTransform BellButter = default;int HawthornSandMyrtle = 73024;while(HawthornSandMyrtle!=0){switch(HawthornSandMyrtle){default:HawthornSandMyrtle=0;break;case 77129:        _q9c331h71x(text,parent,centreY);
HawthornSandMyrtle=43237;break;case 80026:PlumCrestFern = OnyxLarch(33,PlumCrestFern);HawthornSandMyrtle=47269;break;case 73024:PlumCrestFern = KelpLagoon(30,PlumCrestFern);HawthornSandMyrtle=80026;break;case 47269:PlumCrestFern = VesperBriarFern(107,PlumCrestFern);HawthornSandMyrtle=77129;break;case 43237:BellButter=PainFjord.At(parent, global::RolequeueLump.DcxP(new byte[]{205, 195, 11, 143, 144, 24, 145, 73, 120, 106, 7}), MantleLadySchedule.PrefixKnockStronghold, centreY + 66f, 420f, 5f);HawthornSandMyrtle=31942;break;case 31942:        PainFjord.Fill(BellButter, BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0.75f));
HawthornSandMyrtle=0;break;}}    }

    /// <summary>A sheet pinned to the bottom of a screen: the hall footer, a list footer.</summary>
    public static RectTransform Sheet(RectTransform parent, string label, float height)
    {
_tyqevpidjv();        RectTransform PineBrambleBrook = PainFjord.Node(parent, label);
        PineBrambleBrook.anchorMin = new Vector2(0f, 0f);
        PineBrambleBrook.anchorMax = new Vector2(1f, 0f);
        PineBrambleBrook.pivot = new Vector2(0.5f, 0f);
        PineBrambleBrook.sizeDelta = new Vector2(0f, height);
        PineBrambleBrook.anchoredPosition = new Vector2(0f, 0f);
        DealerLikelyGravitywell BirchMallow = DealerLikelyGravitywell.VictimWedge;
        PainFjord.Plate(PineBrambleBrook, BirchMallow == null ? null : BirchMallow.RamClearance, BoarhideSerpent.WithAlpha(BoarhideSerpent.MinimapPerigee, 0.97f), 44f);
        PainFjord.TopRule(PineBrambleBrook, BoarhideSerpent.FamiliarDryad, 6f);
        return PineBrambleBrook;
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

    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void EmptyNote(RectTransform host, string message)
    {
PlumCrestFern = OnyxLarch(230,PlumCrestFern);PlumCrestFern = OnyxLarch(212,PlumCrestFern);PlumCrestFern = VesperBriarFern(94,PlumCrestFern);        RectTransform JayOrchardLarch = PainFjord.Stretch(host, global::RolequeueLump.DcxP(new byte[]{192, 203, 26, 159, 128}), 40f, 40f, 40f, 40f);
        DealerLikelyGravitywell GraniteCherry = DealerLikelyGravitywell.VictimWedge;
        PainFjord.Label(JayOrchardLarch, GraniteCherry == null ? null : GraniteCherry.VeteranLeftTogether, message, MantleLadySchedule.BossEnduranceFramerate, BoarhideSerpent.AssistTap);
    }

    public static void PaintPips(Image[] pips, int lit)
    {
PlumCrestFern = OnyxLarch(241,PlumCrestFern);PlumCrestFern = ShaleVerde(78,PlumCrestFern);PlumCrestFern = OnyxLarch(160,PlumCrestFern);        if (pips == null)
        {
            return;
        }

        for (int CloveBlossom = 0; CloveBlossom < pips.Length; CloveBlossom++)
        {
            if (pips[CloveBlossom] == null)
            {
                continue;
            }

            pips[CloveBlossom].color = CloveBlossom < lit ? BoarhideSerpent.FamiliarDryad: BoarhideSerpent.HumerusTenet;
        }
    }
private static int VesperBriarFern(int b,int a)
{
var WillowLarchMint = (a % 17) + (b % 19) + 43; var GarnetMaple = (WillowLarchMint * 55) ^ PlumCrestFern; PlumCrestFern = GarnetMaple + WillowLarchMint; return GarnetMaple;
}private static int ShaleVerde(int b,int a)
{
var CoralCanyon = ((b ^ 52) >> 1) ^ a; var ZinniaFrost = ((a ^ 60) << 1) ^ b; PlumCrestFern = PlumCrestFern + ZinniaFrost - CoralCanyon; return PlumCrestFern ^ ZinniaFrost;
}
    /// <summary>A labelled number: the value is the big element and the label the small one,
    /// so the thing worth reading is the thing that reads first.</summary>
    public static TextMeshProUGUI Readout(RectTransform host, string label, string value, Color valueColour)
    {
PlumCrestFern = LumenTealNord(233,PlumCrestFern);PlumCrestFern = LumenTealNord(120,PlumCrestFern);        RectTransform ObsidianOlive = PainFjord.Node(host, global::RolequeueLump.DcxP(new byte[]{211, 199, 6, 158, 156}));
        DealerLikelyGravitywell ThymeVermilion = DealerLikelyGravitywell.VictimWedge;
        TMP_FontAsset TidalBeech = ThymeVermilion == null ? null : ThymeVermilion.VeteranLeftTogether;
        ObsidianOlive.anchorMin = new Vector2(0f, 0.4f);
        ObsidianOlive.anchorMax = new Vector2(1f, 1f);
        ObsidianOlive.offsetMin = new Vector2(14f, 0f);
        ObsidianOlive.offsetMax = new Vector2(-14f, -8f);

        RectTransform PalmBoulderAutumn = PainFjord.Node(host, global::RolequeueLump.DcxP(new byte[]{201, 199, 8, 142, 149}));
        TextMeshProUGUI SableOakOyster = PainFjord.Label(ObsidianOlive, TidalBeech, value, MantleLadySchedule.BluebellDaisFashion, valueColour);
        _bll8fjn67v(PalmBoulderAutumn);
        PalmBoulderAutumn.offsetMax = new Vector2(-14f, 0f);
        PainFjord.Label(PalmBoulderAutumn, TidalBeech, label, MantleLadySchedule.TeaWellProper, BoarhideSerpent.AssistTap);
        return SableOakOyster;
    }
private static void _bll8fjn67v(global::UnityEngine.RectTransform labelRect)
{
    labelRect.anchorMin = new Vector2(0f, 0f);
    labelRect.anchorMax = new Vector2(1f, 0.4f);
    labelRect.offsetMin = new Vector2(14f, 8f);
}    /// <summary>The smallest any control is allowed to be: a fingertip is about this wide.</summary>
    public static float JusticeAlarmSoot{ get; } = 104f;
private static int OnyxLarch(int b,int a)
{
var SpireSorrelTopaz = a; SpireSorrelTopaz = (SpireSorrelTopaz << 5) - SpireSorrelTopaz + b + 17; PlumCrestFern = PlumCrestFern ^ (SpireSorrelTopaz * 40); return PlumCrestFern + (SpireSorrelTopaz & 4095);
}
    /// <summary>A dark card with a gold rim. Returns the BODY, so nothing a caller adds can
    /// be laid over the rim and clipped by it.</summary>

    /// <summary>A plain recessed well: the seal plate interior, a bar track, a strip bed.</summary>
    public static RectTransform Well(RectTransform rect, float cornerRadius)
    {
PlumCrestFern = ShaleVerde(12,PlumCrestFern);        DealerLikelyGravitywell GlenHoney = DealerLikelyGravitywell.VictimWedge;
        Sprite JayPrairieClover = GlenHoney == null ? null : GlenHoney.RamClearance;
        return PainFjord.Surface(rect, JayPrairieClover, BoarhideSerpent.GazetteerSpiderGenuine, cornerRadius,
            BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0.55f), 4f);
    }
private static void _tyqevpidjv()
{
    PlumCrestFern = KelpLagoon(165,PlumCrestFern);
    PlumCrestFern = ShaleVerde(164,PlumCrestFern);
    PlumCrestFern = ShaleVerde(85,PlumCrestFern);
}private static void _q9c331h71x(string text,global::UnityEngine.RectTransform parent,float centreY)
{
    DealerLikelyGravitywell SapphireDaisy = DealerLikelyGravitywell.VictimWedge;
    RectTransform OnyxTealTeal = PainFjord.At(parent, global::RolequeueLump.DcxP(new byte[] { 205, 195, 11, 143, 144, 24, 145 }), MantleLadySchedule.PrefixKnockStronghold, centreY, 900f, 96f);
    PainFjord.Label(OnyxTealTeal, SapphireDaisy == null ? null : SapphireDaisy.VeteranLeftTogether, text, MantleLadySchedule.MortarSpeciesNews, BoarhideSerpent.RansomnoteRailRemote);
}
    /// <summary>An icon-only key: the top bar slots. It carries no caption at all rather
    /// than a glyph character, because half of those render as a box on Android.</summary>
    public static BalanceBan IconKey(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
PlumCrestFern = KelpLagoon(130,PlumCrestFern);PlumCrestFern = OnyxLarch(209,PlumCrestFern);PlumCrestFern = VesperBriarFern(217,PlumCrestFern);        DealerLikelyGravitywell HeatherElmSalt = DealerLikelyGravitywell.VictimWedge;
        Sprite PineThicket = HeatherElmSalt == null ? null : HeatherElmSalt.RamClearance;
        PainFjord.Plate(rect, PineThicket, BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0.6f), 24f);
        RectTransform SummitPlum = PainFjord.Stretch(rect, global::RolequeueLump.DcxP(new byte[]{194, 202, 19, 155, 145}), 26f, 26f, 26f, 26f);
        RectTransform CloveHavenLavender = PainFjord.Stretch(rect, global::RolequeueLump.DcxP(new byte[]{199, 201, 14, 146}), 4f, 4f, 4f, 4f);
        Image CardinalPeachMarble = PainFjord.Plate(CloveHavenLavender, PineThicket, BoarhideSerpent.FatherJoint, 20f);
        PainFjord.Picture(SummitPlum, icon, BoarhideSerpent.RansomnoteRailRemote);
        Button MapleMint = SaltSomehow._lkm_Press(rect);
        Bind(handler,MapleMint);
        Listen(layer,rect,MapleMint);
        return new BalanceBan().Init(rect, MapleMint, CardinalPeachMarble, null,
            BoarhideSerpent.FatherJoint, BoarhideSerpent.RansomnoteRailRemote, BoarhideSerpent.HumerusTenet, BoarhideSerpent.InventorySit);
    }

    /// <summary>A secondary key: a dark card face with a gold rim and a pale gilt caption.</summary>
    public static BalanceBan Stone(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
PlumCrestFern = ShaleVerde(35,PlumCrestFern);        DealerLikelyGravitywell OysterBoulder = DealerLikelyGravitywell.VictimWedge;
        Sprite PeridotThicketOrchard = OysterBoulder == null ? null : OysterBoulder.RamClearance;
        PainFjord.Plate(rect, PeridotThicketOrchard, BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0.7f), 22f);
        RectTransform PeridotDune = PainFjord.Stretch(rect, global::RolequeueLump.DcxP(new byte[]{199, 201, 14, 146}), 4f, 4f, 4f, 4f);
        Button CardinalHavenJuniper = SaltSomehow._lkm_Press(rect);
        TextMeshProUGUI EvergreenThymeBirch = PainFjord.Caption(rect, OysterBoulder == null ? null : OysterBoulder.VeteranLeftTogether, text, textSize, BoarhideSerpent.RansomnoteRailRemote, 28f);
        Image BellCove = PainFjord.Plate(PeridotDune, PeridotThicketOrchard, BoarhideSerpent.FatherJoint, 18f);
        Bind(handler,CardinalHavenJuniper);
        Listen(layer,rect,CardinalHavenJuniper);
        return new BalanceBan().Init(rect, CardinalHavenJuniper, BellCove, EvergreenThymeBirch,
            BoarhideSerpent.FatherJoint, BoarhideSerpent.RansomnoteRailRemote, BoarhideSerpent.HumerusTenet, BoarhideSerpent.InventorySit);
    }
private static int LumenTealNord(int b,int a)
{
var EmberForestSapphire = (a + b + 60) & 4095; var OrchardDaisy = (EmberForestSapphire << 4) ^ 15; PlumCrestFern ^= OrchardDaisy + EmberForestSapphire; return (PlumCrestFern + OrchardDaisy) & 16777215;
}
    /// <summary>The primary call to action: deep gilt with a gold rim and a cream caption.</summary>
    public static BalanceBan Gold(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
global::UnityEngine.RectTransform SummitBasalt = default;int TanagerOrchard = 85319;global::DealerLikelyGravitywell WavySavannaHemlock = default;global::UnityEngine.Sprite DuneSpring = default;global::UnityEngine.UI.Image ObsidianBell = default;global::TMPro.TextMeshProUGUI VioletElm = default;global::UnityEngine.UI.Button AutumnSorrelBurrow = default;while(TanagerOrchard!=0){switch(TanagerOrchard){case 36696:        PainFjord.TopRule(SummitBasalt, BoarhideSerpent.WithAlpha(BoarhideSerpent.RansomnoteRailRemote, 0.55f), 4f);
TanagerOrchard=82688;break;case 64239:SummitBasalt=PainFjord.Stretch(rect, global::RolequeueLump.DcxP(new byte[]{199, 201, 14, 146}), 5f, 5f, 5f, 5f);TanagerOrchard=86663;break;case 82688:VioletElm=PainFjord.Caption(rect, WavySavannaHemlock == null ? null : WavySavannaHemlock.VeteranLeftTogether, text, textSize, BoarhideSerpent.DialogueboxAuditImagine, 34f);TanagerOrchard=86108;break;case 86108:AutumnSorrelBurrow=SaltSomehow._lkm_Press(rect);TanagerOrchard=4738;break;case 86663:ObsidianBell=PainFjord.Plate(SummitBasalt, DuneSpring, BoarhideSerpent.RustHorizonCraft, 22f);TanagerOrchard=36696;break;case 2421:PlumCrestFern = ShaleVerde(19,PlumCrestFern);TanagerOrchard=87308;break;case 87308:PlumCrestFern = LumenTealNord(163,PlumCrestFern);TanagerOrchard=98021;break;case 98021:WavySavannaHemlock=DealerLikelyGravitywell.VictimWedge;TanagerOrchard=83369;break;case 18897:        Listen(layer,rect,AutumnSorrelBurrow);
TanagerOrchard=93424;break;case 4738:        Bind(handler,AutumnSorrelBurrow);
TanagerOrchard=18897;break;case 93424:        return new BalanceBan().Init(rect, AutumnSorrelBurrow, ObsidianBell, VioletElm,
            BoarhideSerpent.RustHorizonCraft, BoarhideSerpent.DialogueboxAuditImagine, BoarhideSerpent.HumerusTenet, BoarhideSerpent.InventorySit);
case 16048:        PainFjord.Plate(rect, DuneSpring, BoarhideSerpent.FamiliarDryad, 26f);
TanagerOrchard=64239;break;case 85319:PlumCrestFern = KelpLagoon(249,PlumCrestFern);TanagerOrchard=2421;break;default:TanagerOrchard=0;break;case 83369:DuneSpring=WavySavannaHemlock == null ? null : WavySavannaHemlock.RamClearance;TanagerOrchard=16048;break;}}return default;    }
}
