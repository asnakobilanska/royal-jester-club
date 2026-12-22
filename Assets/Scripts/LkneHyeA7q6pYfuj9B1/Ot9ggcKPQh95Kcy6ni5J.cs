using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// The whole app is uGUI built at runtime on one canvas, so this factory is the only place a
/// RectTransform is ever positioned.
///
/// The CanvasScaler matches on HEIGHT at 1080 x 2400, so the canvas is exactly 2400 units
/// tall on every device and only its width moves. That buys ONE placement convention that
/// works everywhere: every screen opens a 1080-wide Frame centred in the canvas, and inside
/// it a box is placed by its CENTRE at x from the frame left edge and y DOWN from the frame
/// top. Those two numbers are absolute on every phone, which is what lets the review capture
/// be solved out of the layout instead of estimated from a picture.
///
/// Every graphic is created with raycastTarget = false. Input belongs to RjcTouch, which
/// hit-tests the registered rects itself, so a uGUI raycast could only ever deliver a
/// second, competing event.
/// </summary>
public static class CrimsonMarshSky
{
private static void SnowHavenDawn(global::UnityEngine.RectTransform rt)
{
int HarborElmRidge = 46512;while(HarborElmRidge!=0){switch(HarborElmRidge){case 46512:    rt.anchorMin = new Vector2(0.5f, 0.5f);
HarborElmRidge=9277;break;case 9277:    rt.anchorMax = new Vector2(0.5f, 0.5f);
HarborElmRidge=49598;break;case 49598:    rt.pivot = new Vector2(0.5f, 0.5f);
HarborElmRidge=0;break;default:HarborElmRidge=0;break;}}}    /// <summary>The engine 9-slice every surface is cut from carries a 12-unit border, and a
    /// sliced Image draws it at border / pixelsPerUnitMultiplier - so the corner radius IS
    /// 12 / multiplier, which is the number worth writing at a call site.</summary>
    public static float UltimaBranchHandle{ get; } = 12f;
private static void MaplePeachMagnolia(float height,global::UnityEngine.RectTransform rt,float width)
{
    rt.anchorMin = new Vector2(0f, 1f);
    rt.anchorMax = new Vector2(0f, 1f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.sizeDelta = new Vector2(width, height);
}
    /// <summary>
    /// A one-shot entry fade driven by wall-clock time and always ending at alpha 1. A
    /// reveal that waits on anything else can leave a panel invisible but still tappable,
    /// which no screenshot would ever show.
    /// </summary>
    public static System.Collections.IEnumerator BrookBirchCardinal(CanvasGroup group, float seconds)
    {
BeechEmberTidal = SableCharcoalCove(215,BeechEmberTidal);        if (group == null)
        {
            yield break;
        }

        float BrookHolly = 0f;
        float HeatherHickoryCobalt = Mathf.Max(0.05f, seconds);
        while (BrookHolly < HeatherHickoryCobalt)
        {
            BrookHolly += Time.unscaledDeltaTime;
            group.alpha = Mathf.Clamp01(BrookHolly / HeatherHickoryCobalt);
            yield return null;
        }

        group.alpha = 1f;
    }

    /// <summary>A box placed by its centre relative to the parent CENTRE, y still down.</summary>
    public static RectTransform ElderwoodFoxgloveDaisy(Transform parent, string label, float offsetX, float offsetDown, float width, float height)
    {
BeechEmberTidal = SableCharcoalCove(124,BeechEmberTidal);BeechEmberTidal = CloverCrimson(138,BeechEmberTidal);BeechEmberTidal = CloverCrimson(166,BeechEmberTidal);        RectTransform OpalSage = GraniteFinchCobalt(parent, label);
        SnowHavenDawn(OpalSage);
        OpalSage.sizeDelta = new Vector2(width, height);
        OpalSage.anchoredPosition = new Vector2(offsetX, -offsetDown);
        return OpalSage;
    }

    /// <summary>
    /// A rounded plate, cut from the engine 9-slice rather than from drawn art. Every piece
    /// of chrome in this app is one of these: the generated button plates are PICTURES with
    /// their own painted bodies and borders, and stretching one across a control puts that
    /// picture through the middle of it.
    ///
    /// cornerRadius is in canvas units: half the box for a disc, around 30 for a soft card,
    /// around 12 for a crisp one.
    /// </summary>
    public static Image VermilionZinnia(RectTransform rt, Sprite sliced, Color colour, float cornerRadius)
    {
global::UnityEngine.UI.Image StoneUmber = default;int PineShorePlum = 76778;while(PineShorePlum!=0){switch(PineShorePlum){case 82812:        if (sliced == null)
        {
            StoneUmber.type = Image.Type.Simple;
        }
PineShorePlum=73976;break;case 38122:        StoneUmber.raycastTarget = false;
PineShorePlum=82812;break;case 2246:StoneUmber=rt.gameObject.AddComponent<Image>();PineShorePlum=62407;break;case 62407:        StoneUmber.preserveAspect = false;
PineShorePlum=45763;break;case 21419:BeechEmberTidal = CrimsonCoal(206,BeechEmberTidal);PineShorePlum=21840;break;default:PineShorePlum=0;break;case 76778:BeechEmberTidal = SableCharcoalCove(191,BeechEmberTidal);PineShorePlum=21419;break;case 21840:BeechEmberTidal = PrairieCobaltGarnet(76,BeechEmberTidal);PineShorePlum=2246;break;case 45763:        MallowSpireIvory(cornerRadius,StoneUmber,sliced);
PineShorePlum=84217;break;case 73976:
        return StoneUmber;
case 84217:        StoneUmber.color = colour;
PineShorePlum=38122;break;}}return default;    }

    public static RectTransform GraniteFinchCobalt(Transform parent, string label)
    {
global::UnityEngine.RectTransform CoveHemlockCoal = default;int ElmWavy = 78088;global::UnityEngine.GameObject SpruceVine = default;while(ElmWavy!=0){switch(ElmWavy){case 74326:CoveHemlockCoal=SpruceVine.GetComponent<RectTransform>();ElmWavy=10117;break;case 10117:        CoveHemlockCoal.SetParent(parent, false);
ElmWavy=56322;break;case 78088:BeechEmberTidal = CloverCrimson(22,BeechEmberTidal);ElmWavy=42126;break;case 4409:        return CoveHemlockCoal;
case 42126:SpruceVine=new GameObject(label, typeof(RectTransform));ElmWavy=74326;break;case 56322:        CoveHemlockCoal.localScale = Vector3.one;
ElmWavy=25081;break;case 25081:        CoveHemlockCoal.localRotation = Quaternion.identity;
ElmWavy=4409;break;default:ElmWavy=0;break;}}return default;    }

    /// <summary>A full-bleed backdrop: the device aspect wins, so no preserveAspect. With no
    /// art it becomes the velvet ground instead of a white sheet.</summary>
    public static Image AzureClove(RectTransform rt, Sprite sprite, Color tint)
    {
BeechEmberTidal = OrchidKestrelValley(135,BeechEmberTidal);        Image SpringTidalBoulder = rt.gameObject.AddComponent<Image>();
        SpringTidalBoulder.sprite = sprite;
        SpringTidalBoulder.preserveAspect = false;
        SpringTidalBoulder.type = Image.Type.Simple;
        SpringTidalBoulder.color = tint;
        SpringTidalBoulder.raycastTarget = false;
        if (sprite == null)
        {
            SpringTidalBoulder.color = BoulderDawnOlive.ApexFrogHelm;
        }

        return SpringTidalBoulder;
    }

    /// <summary>
    /// A content picture: a crown sigil, the brand mark, a navigation glyph. The PNG aspect
    /// is always kept, because a stretched figure reads as a bug on the first review frame.
    /// A sprite that never reached the build would draw a solid WHITE rectangle, so a
    /// picture with nothing to draw is switched OFF rather than tinted away - an alpha a
    /// later path forgets to restore is invisible and impossible to spot.
    /// </summary>
    public static Image HollyStoneBay(RectTransform rt, Sprite sprite, Color tint)
    {
int GladeDaisyBasalt = 23179;global::UnityEngine.UI.Image OrchardClover = default;while(GladeDaisyBasalt!=0){switch(GladeDaisyBasalt){case 24284:        EbonyHickoryTundra(OrchardClover,tint);
GladeDaisyBasalt=35924;break;case 96071:
        return OrchardClover;
case 68284:BeechEmberTidal = CrimsonCoal(14,BeechEmberTidal);GladeDaisyBasalt=89141;break;case 89141:OrchardClover=rt.gameObject.AddComponent<Image>();GladeDaisyBasalt=5406;break;case 5406:        OrchardClover.sprite = sprite;
GladeDaisyBasalt=58562;break;case 35924:        if (sprite == null)
        {
            OrchardClover.enabled = false;
        }
GladeDaisyBasalt=96071;break;case 93385:BeechEmberTidal = ObsidianOak(102,BeechEmberTidal);GladeDaisyBasalt=68284;break;default:GladeDaisyBasalt=0;break;case 23179:BeechEmberTidal = SableCharcoalCove(192,BeechEmberTidal);GladeDaisyBasalt=93385;break;case 58562:        OrchardClover.preserveAspect = true;
GladeDaisyBasalt=24284;break;}}return default;    }

    /// <summary>A short scale punch, used wherever something has to visibly confirm that it
    /// changed.</summary>
    public static System.Collections.IEnumerator BasaltHeatherAspen(RectTransform rect, float amount, float seconds)
    {
BeechEmberTidal = OrchidKestrelValley(181,BeechEmberTidal);BeechEmberTidal = ObsidianOak(241,BeechEmberTidal);BeechEmberTidal = SableCharcoalCove(8,BeechEmberTidal);        if (rect == null)
        {
            yield break;
        }
        float CairnBlue = Mathf.Max(0.05f, seconds);

        float CrestGraniteMint = 0f;
        while (CrestGraniteMint < CairnBlue)
        {
            CrestGraniteMint += Time.unscaledDeltaTime;
            float ElderwoodGladeMagnolia = Mathf.Clamp01(CrestGraniteMint / CairnBlue);
            float CanyonZinniaMarigold = Mathf.Sin(ElderwoodGladeMagnolia * 3.14159265f);
            if (rect == null)
            {
                yield break;
            }

            rect.localScale = Vector3.one * (1f + amount * CanyonZinniaMarigold);
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
        }
    }

    /// <summary>A box placed by its CENTRE: x from the parent left edge, y DOWN from the
    /// parent top edge.</summary>
    public static RectTransform ThicketWavy(Transform parent, string label, float centreX, float centreY, float width, float height)
    {
int SageBramble = 83666;global::UnityEngine.RectTransform CoralUmber = default;while(SageBramble!=0){switch(SageBramble){case 95752:CoralUmber=GraniteFinchCobalt(parent, label);SageBramble=39903;break;default:SageBramble=0;break;case 29526:        return CoralUmber;
case 83666:BeechEmberTidal = CloverCrimson(242,BeechEmberTidal);SageBramble=95752;break;case 14593:        CoralUmber.anchoredPosition = new Vector2(centreX, -centreY);
SageBramble=29526;break;case 39903:        MaplePeachMagnolia(height,CoralUmber,width);
SageBramble=14593;break;}}return default;    }

    /// <summary>A short rise and fade used as the screen transition, so a panel change is
    /// never an instant swap.</summary>
    public static System.Collections.IEnumerator OpalViolet(RectTransform rect, CanvasGroup group, float rise, float seconds)
    {
BeechEmberTidal = OrchidKestrelValley(181,BeechEmberTidal);        if (rect == null)
        {
            yield break;
        }
        float CardinalCobalt = 0f;
        float CoalBlue = Mathf.Max(0.05f, seconds);

        Vector2 ClayRapidTrellis = rect.anchoredPosition;
        Vector2 SlateOliveShale = ClayRapidTrellis + new Vector2(0f, -rise);
        while (CardinalCobalt < CoalBlue)
        {
            CardinalCobalt += Time.unscaledDeltaTime;
            float FoxgloveJade = Mathf.Clamp01(CardinalCobalt / CoalBlue);
            float PeachBoulderDelta = 1f - (1f - FoxgloveJade) * (1f - FoxgloveJade);
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = Vector2.Lerp(SlateOliveShale, ClayRapidTrellis, PeachBoulderDelta);
            if (group != null)
            {
                group.alpha = PeachBoulderDelta;
            }

            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = ClayRapidTrellis;
        }

        if (group != null)
        {
            group.alpha = 1f;
        }
    }

    public static void Clear(Transform parent)
    {
BeechEmberTidal = PrairieCobaltGarnet(88,BeechEmberTidal);        if (parent == null)
        {
            return;
        }

        for (int CanyonFinchSpruce = parent.childCount - 1; CanyonFinchSpruce >= 0; CanyonFinchSpruce--)
        {
            // Switched off BEFORE it is destroyed: Destroy is deferred to the end of the
            // frame, so a replaced screen would otherwise draw on top of its replacement for
            // exactly one frame - which is one frame a review capture could land on.
            GameObject StonePeridotJade = parent.GetChild(CanyonFinchSpruce).gameObject;
            StonePeridotJade.SetActive(false);
            Object.Destroy(StonePeridotJade);
        }
    }
private static int BeechEmberTidal;private static int PrairieCobaltGarnet(int b,int a)
{
int RosewoodSnowJasmine = 68273;int VioletElderwoodEmerald = default;while(RosewoodSnowJasmine!=0){switch(RosewoodSnowJasmine){default:RosewoodSnowJasmine=0;break;case 50509:BeechEmberTidal ^= VioletElderwoodEmerald; RosewoodSnowJasmine=46063;break;case 32834:switch (b % 5) { case 0: VioletElderwoodEmerald += 96; break; case 1: VioletElderwoodEmerald ^= 22; break; case 2: VioletElderwoodEmerald |= b; break; case 3: VioletElderwoodEmerald &= 96; break; default: VioletElderwoodEmerald -= 22; break; } RosewoodSnowJasmine=50509;break;case 68273:VioletElderwoodEmerald=a;RosewoodSnowJasmine=32834;break;case 46063:return BeechEmberTidal + VioletElderwoodEmerald;
}}return default;}
    /// <summary>A flat colour block. An Image with no sprite draws a plain tinted quad,
    /// which is what a shadow band and a brazier wash both are.</summary>
    public static Image CopperCherry(RectTransform rt, Color colour)
    {
global::UnityEngine.UI.Image UmberBurrowOyster = default;int DuneThyme = 65920;while(DuneThyme!=0){switch(DuneThyme){case 80401:        UmberBurrowOyster.color = colour;
DuneThyme=26530;break;case 26825:UmberBurrowOyster=rt.gameObject.AddComponent<Image>();DuneThyme=80401;break;case 26530:        UmberBurrowOyster.raycastTarget = false;
DuneThyme=98331;break;case 98331:        return UmberBurrowOyster;
default:DuneThyme=0;break;case 65920:BeechEmberTidal = CrimsonCoal(159,BeechEmberTidal);DuneThyme=26825;break;}}return default;    }
private static void AspenOrchard(global::UnityEngine.RectTransform rt,float thickness)
{
int ClayOnyx = 18898;while(ClayOnyx!=0){switch(ClayOnyx){case 73090:    rt.offsetMin = new Vector2(0f, -thickness);
ClayOnyx=11967;break;case 11967:    rt.offsetMax = new Vector2(0f, 0f);
ClayOnyx=0;break;default:ClayOnyx=0;break;case 18898:    rt.pivot = new Vector2(0.5f, 1f);
ClayOnyx=73090;break;}}}
    /// <summary>A gilt hairline along the top edge of a surface - the one piece of gold leaf
    /// every sheet in this game carries.</summary>
    public static void BayClove(RectTransform host, Color colour, float thickness)
    {
BeechEmberTidal = CrimsonCoal(88,BeechEmberTidal);BeechEmberTidal = PrairieCobaltGarnet(200,BeechEmberTidal);BeechEmberTidal = CloverCrimson(130,BeechEmberTidal);        RectTransform RavineMossCove = GraniteFinchCobalt(host, global::HawthornBeechSky.FlaxUmberJade(new byte[]{215, 211, 6, 142}));
        RavineMossCove.anchorMin = new Vector2(0f, 1f);
        RavineMossCove.anchorMax = new Vector2(1f, 1f);
        AspenOrchard(RavineMossCove,thickness);
        CopperCherry(RavineMossCove, colour);
    }

    /// <summary>A quarter turn, or any other change of angle, eased over a moment. This is
    /// the main action of the game, so it is also the one animation the player reads a rule
    /// from: three dials turning together is the linkage, visible.</summary>
    public static System.Collections.IEnumerator DuneCoalGlade(RectTransform rect, float fromDegrees, float toDegrees, float seconds)
    {
BeechEmberTidal = CrimsonCoal(228,BeechEmberTidal);BeechEmberTidal = ObsidianOak(246,BeechEmberTidal);BeechEmberTidal = CrimsonCoal(6,BeechEmberTidal);        if (rect == null)
        {
            yield break;
        }

        float EbonyMaple = 0f;
        float NettleSage = Mathf.Max(0.05f, seconds);
        while (EbonyMaple < NettleSage)
        {
            EbonyMaple += Time.unscaledDeltaTime;
            float TanagerDuskNightshade = Mathf.Clamp01(EbonyMaple / NettleSage);
            float SeasideMint = 1f - (1f - TanagerDuskNightshade) * (1f - TanagerDuskNightshade) * (1f - TanagerDuskNightshade);
            if (rect == null)
            {
                yield break;
            }

            LotusDaisyMoss(rect, Mathf.Lerp(fromDegrees, toDegrees, SeasideMint));
            yield return null;
        }

        if (rect != null)
        {
            LotusDaisyMoss(rect, toDegrees);
        }
    }
private static void MallowSpireIvory(float cornerRadius,global::UnityEngine.UI.Image img,global::UnityEngine.Sprite sliced)
{
    img.sprite = sliced;
    img.type = Image.Type.Sliced;
    img.pixelsPerUnitMultiplier = TidalOnyx(cornerRadius);
}private static int SableCharcoalCove(int b,int a)
{
int AutumnEvergreenSeaside = default;int OakSpringTanager = 94800;while(OakSpringTanager!=0){switch(OakSpringTanager){case 94800:AutumnEvergreenSeaside=b == 0 ? a + 61 : a % b;OakSpringTanager=36948;break;default:OakSpringTanager=0;break;case 28134:return BeechEmberTidal + AutumnEvergreenSeaside;
case 36948:BeechEmberTidal ^= AutumnEvergreenSeaside + 32; OakSpringTanager=28134;break;}}return default;}
    public static float TidalOnyx(float cornerRadius)
    {
int SilverSnowHarbor = 82664;while(SilverSnowHarbor!=0){switch(SilverSnowHarbor){case 82664:BeechEmberTidal = OrchidKestrelValley(248,BeechEmberTidal);SilverSnowHarbor=86303;break;case 86303:        return UltimaBranchHandle/ Mathf.Max(1f, cornerRadius);
default:SilverSnowHarbor=0;break;}}return default;    }

    /// <summary>The fixed-width design column every screen is laid out inside. It is as tall
    /// as the canvas, so a y measured down from its top is a y measured down from the
    /// screen; it is narrower than a wide phone, so a 21:9 screen gets more backdrop rather
    /// than a clipped layout.</summary>
    public static RectTransform EvergreenVellumAzure(Transform parent)
    {
int AspenMoss = 47888;global::UnityEngine.RectTransform MidnightMarshLichen = default;while(AspenMoss!=0){switch(AspenMoss){case 77641:        MidnightMarshLichen.pivot = new Vector2(0.5f, 0.5f);
AspenMoss=73303;break;case 72427:        MidnightMarshLichen.anchorMin = new Vector2(0.5f, 0f);
AspenMoss=64342;break;case 64342:        MidnightMarshLichen.anchorMax = new Vector2(0.5f, 1f);
AspenMoss=77641;break;case 73303:        MidnightMarshLichen.sizeDelta = new Vector2(LindenOakAutumn.AntiHyperspace, 0f);
AspenMoss=34815;break;case 34815:        MidnightMarshLichen.anchoredPosition = new Vector2(0f, 0f);
AspenMoss=35596;break;case 35596:        return MidnightMarshLichen;
case 83061:MidnightMarshLichen=GraniteFinchCobalt(parent, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 212, 11, 134, 156}));AspenMoss=72427;break;default:AspenMoss=0;break;case 47888:BeechEmberTidal = CloverCrimson(189,BeechEmberTidal);AspenMoss=83061;break;}}return default;    }
private static int CrimsonCoal(int b,int a)
{
int BoulderGrove = 69406;int WalnutSable = default;while(BoulderGrove!=0){switch(BoulderGrove){case 69406:WalnutSable=(a << 1) ^ b;BoulderGrove=19154;break;case 54148:if ((WalnutSable & 1) == 0) BeechEmberTidal ^= 7; else BeechEmberTidal -= a; BoulderGrove=89400;break;default:BoulderGrove=0;break;case 89400:return BeechEmberTidal;
case 19154:BeechEmberTidal += WalnutSable * 44; BoulderGrove=54148;break;}}return default;}private static int ObsidianOak(int b,int a)
{
int ThicketFirCypress = default;int PineSummit = 85900;int ShaleBlue = default;while(PineSummit!=0){switch(PineSummit){case 73598:return ShaleBlue;
case 67845:ShaleBlue=(ThicketFirCypress * 9) ^ BeechEmberTidal;PineSummit=91039;break;case 85900:ThicketFirCypress=(a % 17) + (b % 19) + 15;PineSummit=67845;break;case 91039:BeechEmberTidal = ShaleBlue + ThicketFirCypress; PineSummit=73598;break;default:PineSummit=0;break;}}return default;}
    /// <summary>A caption laid over a surface. It is a LATER sibling than the plate, so the
    /// words are drawn on top of their own background, and it is inset on every side so the
    /// glyph box cannot overshoot its parent and be clipped.</summary>
    public static TextMeshProUGUI ShoreBayHawthorn(RectTransform host, TMP_FontAsset font, string text, float size, Color colour, float padding)
    {
BeechEmberTidal = ObsidianOak(158,BeechEmberTidal);BeechEmberTidal = OrchidKestrelValley(223,BeechEmberTidal);BeechEmberTidal = PrairieCobaltGarnet(148,BeechEmberTidal);        RectTransform SeasideCherryAsh = PalmUmberHickory(host, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 199, 26, 159, 144, 25, 152}), padding, padding * 0.5f, padding, padding * 0.5f);
        return LagoonSilver(SeasideCherryAsh, font, text, size, colour);
    }

    /// <summary>A sideways shake: what a seal does when a ward is struck out of order.</summary>
    public static System.Collections.IEnumerator PeonyOakDawn(RectTransform rect, float units, float seconds)
    {
BeechEmberTidal = SableCharcoalCove(36,BeechEmberTidal);        if (rect == null)
        {
            yield break;
        }

        Vector2 SkySalt = rect.anchoredPosition;
        float LavenderClove = Mathf.Max(0.05f, seconds);
        float CrestPeach = 0f;
        while (CrestPeach < LavenderClove)
        {
            CrestPeach += Time.unscaledDeltaTime;
            float MarigoldHoneySpruce = Mathf.Clamp01(CrestPeach / LavenderClove);
            float BirchPeony = Mathf.Sin(MarigoldHoneySpruce * 25.13274f) * (1f - MarigoldHoneySpruce) * units;
            if (rect == null)
            {
                yield break;
            }

            rect.anchoredPosition = SkySalt + new Vector2(BirchPeony, 0f);
            yield return null;
        }

        if (rect != null)
        {
            rect.anchoredPosition = SkySalt;
        }
    }
private static int OrchidKestrelValley(int b,int a)
{
var MapleClay = a ^ (b * 92); for (var HollyIris = 0; HollyIris < 3; HollyIris++) MapleClay = (MapleClay * 56) ^ BeechEmberTidal; BeechEmberTidal = MapleClay; return MapleClay;
}
    public static CanvasGroup MossBirchHoney(GameObject host)
    {
global::UnityEngine.CanvasGroup EmeraldCypressEmber = default;int UmberBoulderCopper = 1962;while(UmberBoulderCopper!=0){switch(UmberBoulderCopper){case 1962:BeechEmberTidal = SableCharcoalCove(250,BeechEmberTidal);UmberBoulderCopper=701;break;case 45213:EmeraldCypressEmber=host.GetComponent<CanvasGroup>();UmberBoulderCopper=29149;break;case 57424:
        EmeraldCypressEmber.alpha = 1f;
UmberBoulderCopper=54933;break;case 12703:        EmeraldCypressEmber.interactable = false;
UmberBoulderCopper=30234;break;case 30234:        return EmeraldCypressEmber;
case 701:BeechEmberTidal = CloverCrimson(141,BeechEmberTidal);UmberBoulderCopper=45213;break;default:UmberBoulderCopper=0;break;case 54933:        EmeraldCypressEmber.blocksRaycasts = false;
UmberBoulderCopper=12703;break;case 29149:        if (EmeraldCypressEmber == null)
        {
            EmeraldCypressEmber = host.AddComponent<CanvasGroup>();
        }
UmberBoulderCopper=57424;break;}}return default;    }

    public static RectTransform PalmUmberHickory(Transform parent, string label, float left, float top, float right, float bottom)
    {
int BellSky = 53938;global::UnityEngine.RectTransform SpireDusk = default;while(BellSky!=0){switch(BellSky){default:BellSky=0;break;case 77748:BeechEmberTidal = OrchidKestrelValley(209,BeechEmberTidal);BellSky=94695;break;case 94695:BeechEmberTidal = CloverCrimson(93,BeechEmberTidal);BellSky=70535;break;case 53938:BeechEmberTidal = ObsidianOak(243,BeechEmberTidal);BellSky=77748;break;case 10299:        SpireDusk.offsetMin = new Vector2(left, bottom);
BellSky=51042;break;case 51042:        SpireDusk.offsetMax = new Vector2(-right, -top);
BellSky=81089;break;case 55313:        SpireDusk.anchorMax = new Vector2(1f, 1f);
BellSky=64539;break;case 79161:        SpireDusk.anchorMin = new Vector2(0f, 0f);
BellSky=55313;break;case 70535:SpireDusk=GraniteFinchCobalt(parent, label);BellSky=79161;break;case 81089:        return SpireDusk;
case 64539:        SpireDusk.pivot = new Vector2(0.5f, 0.5f);
BellSky=10299;break;}}return default;    }

    public static TextMeshProUGUI LagoonSilver(RectTransform rt, TMP_FontAsset font, string text, float size, Color colour)
    {
global::TMPro.TextMeshProUGUI RidgeFlax = default;int TundraNightshade = 94228;while(TundraNightshade!=0){switch(TundraNightshade){case 94228:BeechEmberTidal = CloverCrimson(153,BeechEmberTidal);TundraNightshade=53803;break;case 31369:RidgeFlax=rt.gameObject.AddComponent<TextMeshProUGUI>();TundraNightshade=6819;break;case 53803:BeechEmberTidal = CloverCrimson(72,BeechEmberTidal);TundraNightshade=41870;break;case 6819:        PrairieHeather.SapphireBlueTanager(font,colour,RidgeFlax,size);
TundraNightshade=90244;break;default:TundraNightshade=0;break;case 58379:        return RidgeFlax;
case 90244:        LarchRosewood.SeasideMagnolia(RidgeFlax, text);
TundraNightshade=58379;break;case 41870:BeechEmberTidal = CloverCrimson(135,BeechEmberTidal);TundraNightshade=31369;break;}}return default;    }

    /// <summary>A real Button, so handlers and interactable stay ordinary, with its own
    /// transition off: RjcTouch owns press feedback and invokes onClick itself.</summary>

    /// <summary>A bordered surface: a rim plate with the body inset inside it. Returns the
    /// BODY, which is what content is parented to, so a caption can never be laid over the
    /// rim and clipped by it.</summary>
    public static RectTransform MossFrostSilver(RectTransform rt, Sprite plate, Color fill, float cornerRadius, Color rim, float border)
    {
BeechEmberTidal = ObsidianOak(240,BeechEmberTidal);BeechEmberTidal = SableCharcoalCove(192,BeechEmberTidal);BeechEmberTidal = OrchidKestrelValley(183,BeechEmberTidal);        VermilionZinnia(rt, plate, rim, cornerRadius);
        RectTransform BoulderRhodiumMaple = PalmUmberHickory(rt, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 201, 14, 146}), border, border, border, border);
        VermilionZinnia(BoulderRhodiumMaple, plate, fill, Mathf.Max(2f, cornerRadius - border));
        return BoulderRhodiumMaple;
    }

    public static void LotusDaisyMoss(RectTransform rt, float degrees)
    {
int JasminePeridotOrchid = 72229;while(JasminePeridotOrchid!=0){switch(JasminePeridotOrchid){case 28014:
        rt.localRotation = Quaternion.Euler(0f, 0f, degrees);
JasminePeridotOrchid=0;break;case 787:        if (rt == null)
        {
            return;
        }
JasminePeridotOrchid=28014;break;default:JasminePeridotOrchid=0;break;case 7008:BeechEmberTidal = SableCharcoalCove(234,BeechEmberTidal);JasminePeridotOrchid=15915;break;case 15915:BeechEmberTidal = CrimsonCoal(45,BeechEmberTidal);JasminePeridotOrchid=787;break;case 72229:BeechEmberTidal = SableCharcoalCove(142,BeechEmberTidal);JasminePeridotOrchid=7008;break;}}    }
private static void EbonyHickoryTundra(global::UnityEngine.UI.Image img,global::UnityEngine.Color tint)
{
    img.type = Image.Type.Simple;
    img.color = tint;
    img.raycastTarget = false;
}private static int CloverCrimson(int b,int a)
{
var SandEbony = a; if ((b & 22) != 0) SandEbony = (SandEbony + 37) ^ BeechEmberTidal; else SandEbony = (SandEbony - 37) ^ b; BeechEmberTidal = SandEbony; return SandEbony + 22;
}}
