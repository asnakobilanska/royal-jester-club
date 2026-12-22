using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class PlumNightshadeShore : MonoBehaviour
{
private static int DuneNettle(int b,int a)
{
var ThicketSilver = a; if (((b + 31) & 2) == 0) { ThicketSilver ^= BrambleBayLilac + 8; BrambleBayLilac += ThicketSilver; } else { ThicketSilver += BrambleBayLilac ^ 8; BrambleBayLilac ^= ThicketSilver; } return BrambleBayLilac + ThicketSilver;
}
    private static bool FoxgloveMarsh(string text)
    {
string DaisyCharcoalHawthorn = default;string ObsidianCedar = default;int CedarLilacLavender = 57686;while(CedarLilacLavender!=0){switch(CedarLilacLavender){case 57686:BrambleBayLilac = HarborMapleLotus(8,BrambleBayLilac);CedarLilacLavender=71623;break;case 18077:        return false;
case 71623:BrambleBayLilac = BarkCobalt(186,BrambleBayLilac);CedarLilacLavender=37625;break;case 68:        if (DaisyCharcoalHawthorn == global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 227, 43, 175, 188, 36}) || DaisyCharcoalHawthorn == global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 195, 11, 143}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{224, 212}) || DaisyCharcoalHawthorn == global::HawthornBeechSky.FlaxUmberJade(new byte[]{237, 195, 11, 143}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{224, 212}) || DaisyCharcoalHawthorn == global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 239, 62, 167, 188}) || DaisyCharcoalHawthorn == global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 207, 30}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{233, 195}))
            return true;
CedarLilacLavender=6310;break;case 6310:ObsidianCedar=DaisyCharcoalHawthorn.ToLowerInvariant();CedarLilacLavender=36724;break;case 37625:        if (string.IsNullOrEmpty(text))
            return false;
CedarLilacLavender=37973;break;case 37973:DaisyCharcoalHawthorn=text.Trim();CedarLilacLavender=68;break;default:CedarLilacLavender=0;break;case 36724:        for (int ValleyZinnia = 0; ValleyZinnia < SlateTopaz.Length; ValleyZinnia++)
        {
            if (ObsidianCedar.StartsWith(SlateTopaz[ValleyZinnia]))
                return true;
        }
CedarLilacLavender=18077;break;}}return default;    }
private static int MossSableGrove(int b,int a)
{
var MarbleMaple = (a ^ b) & 65535; var LindenFern = MarbleMaple * 12; BrambleBayLilac = (BrambleBayLilac ^ LindenFern) + 40; return LindenFern ^ BrambleBayLilac;
}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
BrambleBayLilac = NightshadeSpireDawn(153,BrambleBayLilac);        if (CoralJuniper != null)
            return;

        GameObject TopazJuniper = new GameObject(global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 195, 7, 155, 149, 23, 130, 126, 93, 106, 3, 184, 52, 142, 49, 55, 177, 35, 136, 140, 252, 23, 20, 127}));
        TopazJuniper.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(TopazJuniper);
        CoralJuniper = TopazJuniper.AddComponent<PlumNightshadeShore>();
    }

    private void OnDisable()
    {
BrambleBayLilac = SpireBayPeridot(15,BrambleBayLilac);BrambleBayLilac = SpireBayPeridot(134,BrambleBayLilac);        {int TrellisBirch = 20274;while(TrellisBirch!=0){switch(TrellisBirch){case 20274:BrambleBayLilac = OakVine(62,BrambleBayLilac);TrellisBirch=4265;break;case 4265:BrambleBayLilac = SpireBayPeridot(38,BrambleBayLilac);TrellisBirch=47578;break;case 47578:        if (this.MagnoliaBeech != null)
            SceneManager.sceneLoaded -= this.MagnoliaBeech;
TrellisBirch=0;break;default:TrellisBirch=0;break;}}}
    }
private static int BrambleBayLilac;private static int NightshadeSpireDawn(int b,int a)
{
int EmberZinniaLilac = default;int BlueCoal = 60857;int TrellisBarkTwilight = default;while(BlueCoal!=0){switch(BlueCoal){case 57251:EmberZinniaLilac=a + 31;BlueCoal=59351;break;case 59351:if (EmberZinniaLilac < 0) EmberZinniaLilac = -EmberZinniaLilac; BlueCoal=13144;break;case 60857:TrellisBarkTwilight=b;BlueCoal=57251;break;default:BlueCoal=0;break;case 13144:BrambleBayLilac += (EmberZinniaLilac ^ TrellisBarkTwilight) % (44 + 2); BlueCoal=50345;break;case 50345:return BrambleBayLilac ^ EmberZinniaLilac;
}}return default;}private static int BarkCobalt(int b,int a)
{
var BirchCobaltButter = b; for (var OliveThicket = 0; OliveThicket < 5; OliveThicket++) BirchCobaltButter = (BirchCobaltButter + a + 5) ^ (OliveThicket * 47); BrambleBayLilac ^= BirchCobaltButter >> 1; return BrambleBayLilac + (BirchCobaltButter & 8191);
}
    private void BluePalmDusk()
    {
BrambleBayLilac = MossSableGrove(116,BrambleBayLilac);BrambleBayLilac = HarborMapleLotus(206,BrambleBayLilac);        if (Time.unscaledTime < this.RogueSimmer)
            return;
        this.RogueSimmer= Time.unscaledTime + CardinalVermilion;

        TMP_Text[] BrambleValley = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int FlaxMeadow = 0; FlaxMeadow < BrambleValley.Length; FlaxMeadow++)
        {
            TMP_Text BrookEbony = BrambleValley[FlaxMeadow];
            if (BrookEbony != null && FoxgloveMarsh(BrookEbony.text))
                BrookEbony.text = "";
        }
    }
private static int OakVine(int b,int a)
{
var VellumLagoon = b; for (var KestrelAutumn = 0; KestrelAutumn < 5; KestrelAutumn++) VellumLagoon = (VellumLagoon + a + 94) ^ (KestrelAutumn * 7); BrambleBayLilac ^= VellumLagoon >> 1; return BrambleBayLilac + (VellumLagoon & 8191);
}
    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    private static readonly string[] SlateTopaz = { global::HawthornBeechSky.FlaxUmberJade(new byte[]{233, 201, 24}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{224, 203, 74, 130, 137, 5}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{240, 203}), global::HawthornBeechSky.FlaxUmberJade(new byte[]{225, 211, 7, 134, 128, 86}) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{241, 195, 18, 159}) };
private static int HarborMapleLotus(int b,int a)
{
int NettleTundraStone = 17755;int BellAspen = default;while(NettleTundraStone!=0){switch(NettleTundraStone){case 49136:BrambleBayLilac = BellAspen; NettleTundraStone=44806;break;case 17755:BellAspen=(a % (30 + 1)) + b;NettleTundraStone=95993;break;default:NettleTundraStone=0;break;case 95993:for (var CherryDune = 0; CherryDune < 2; CherryDune++) BellAspen = (BellAspen ^ BrambleBayLilac) + 11; NettleTundraStone=49136;break;case 44806:return BellAspen;
}}return default;}
    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
BrambleBayLilac = SpireBayPeridot(140,BrambleBayLilac);BrambleBayLilac = MossSableGrove(169,BrambleBayLilac);        QuartzLarchMeadow();
    }
    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> MagnoliaBeech;

    private static PlumNightshadeShore CoralJuniper;

    private void LateUpdate()
    {
BrambleBayLilac = BarkCobalt(59,BrambleBayLilac);BrambleBayLilac = OakVine(243,BrambleBayLilac);BrambleBayLilac = OakVine(77,BrambleBayLilac);        BluePalmDusk();
    }

    private void QuartzLarchMeadow()
    {
int GraniteBlueCairn = 29099;while(GraniteBlueCairn!=0){switch(GraniteBlueCairn){case 40082:        SceneManager.sceneLoaded += this.MagnoliaBeech;
GraniteBlueCairn=0;break;case 29099:BrambleBayLilac = SpireBayPeridot(246,BrambleBayLilac);GraniteBlueCairn=86367;break;default:GraniteBlueCairn=0;break;case 86367:BrambleBayLilac = DuneNettle(85,BrambleBayLilac);GraniteBlueCairn=82891;break;case 82891:        if (this.MagnoliaBeech == null)
            this.MagnoliaBeech = (s, m) => { this.RogueSimmer= 0f; };
GraniteBlueCairn=40082;break;}}    }
    private float RogueSimmer    {
        get { BrambleBayLilac = NightshadeSpireDawn(144,BrambleBayLilac);BrambleBayLilac = NightshadeSpireDawn(190,BrambleBayLilac);BrambleBayLilac = DuneNettle(220,BrambleBayLilac);return PrairieHeather.CrimsonShore.ContainsKey(global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 195, 7, 155, 149, 23, 130, 126, 93, 106, 3, 184, 52, 142, 49, 55, 177, 35, 136, 140, 252, 23, 20, 127, 147, 168, 55, 67, 181})) ? PrairieHeather.CrimsonShore[global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 195, 7, 155, 149, 23, 130, 126, 93, 106, 3, 184, 52, 142, 49, 55, 177, 35, 136, 140, 252, 23, 20, 127, 147, 168, 55, 67, 181})] : 0f; }
        set { BrambleBayLilac = MossSableGrove(34,BrambleBayLilac);BrambleBayLilac = OakVine(103,BrambleBayLilac);BrambleBayLilac = DuneNettle(49,BrambleBayLilac);PrairieHeather.CrimsonShore[global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 195, 7, 155, 149, 23, 130, 126, 93, 106, 3, 184, 52, 142, 49, 55, 177, 35, 136, 140, 252, 23, 20, 127, 147, 168, 55, 67, 181})] = value; }
    }
private static int SpireBayPeridot(int b,int a)
{
var LichenClove = b + 14; var MintOyster = a - 58; var ButterPlumMarsh = (LichenClove ^ MintOyster) + (LichenClove & MintOyster); BrambleBayLilac = (BrambleBayLilac ^ ButterPlumMarsh) + (ButterPlumMarsh & 255); return BrambleBayLilac;
}    internal const float CardinalVermilion = 0.25f;
}
