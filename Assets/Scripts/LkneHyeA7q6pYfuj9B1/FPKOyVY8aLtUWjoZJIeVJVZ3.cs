using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive a single panel - which chamber to open
/// next, and how the last one ended - because the result card has to be correct on the very
/// first frame anyone sees of it, which means it must be filled before it is shown.
/// </summary>
public sealed class ShaleMallow : MonoBehaviour
{

    public int VideoHighlineEmpire{ get; private set; }

    private void OnEnable()
    {
int TealOliveAsh = 16771;while(TealOliveAsh!=0){switch(TealOliveAsh){default:TealOliveAsh=0;break;case 16771:OnyxLavender = AshNightshadePeach(35,OnyxLavender);TealOliveAsh=45257;break;case 45257:OnyxLavender = ZinniaOrchardSorrel(64,OnyxLavender);TealOliveAsh=27216;break;case 88436:        {OnyxLavender = ZinniaOrchardSorrel(124,OnyxLavender);OnyxLavender = ShaleBayButter(103,OnyxLavender);WidthAtelier= this;
        this.SpineInterpolation= 1;
}
TealOliveAsh=0;break;case 27216:OnyxLavender = ShaleBayButter(248,OnyxLavender);TealOliveAsh=88436;break;}}    }

    public void CloveLaurel()
    {
int ZinniaViolet = 54716;while(ZinniaViolet!=0){switch(ZinniaViolet){default:ZinniaViolet=0;break;case 87430:OnyxLavender = EvergreenCairn(237,OnyxLavender);ZinniaViolet=14721;break;case 14721:        this.HavenCrest(this.BirchHoney);
ZinniaViolet=0;break;case 54716:OnyxLavender = AshNightshadePeach(128,OnyxLavender);ZinniaViolet=87430;break;}}    }
    [SerializeField] private GameObject CopperSilver;
    [SerializeField] private GameObject CypressDaisy;
    [SerializeField] private GameObject LaurelHickory;

    private void Update()
    {
int FrostBarkAsh = 90114;while(FrostBarkAsh!=0){switch(FrostBarkAsh){case 32207:        this.CanyonShaleClove();
FrostBarkAsh=0;break;default:FrostBarkAsh=0;break;case 90114:OnyxLavender = AshNightshadePeach(18,OnyxLavender);FrostBarkAsh=32207;break;}}    }

    /// <summary>
    /// Enter a chamber. The court panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that the one card every winning player reaches, "next chamber", would be
    /// dead.
    /// </summary>
    public void OrchidPeachGlen(int chamber)
    {
OnyxLavender = CloverIvy(30,OnyxLavender);OnyxLavender = ShaleBayButter(220,OnyxLavender);        this.SpineInterpolation= Mathf.Clamp(chamber, 1, LindenOakAutumn.WeaselProfessional);
        this.FrigateMint= this.FrigateMint+ 1;
        this.QuartzRidgeGlade();
        this.HavenCrest(this.LaurelHickory);
    }
    [SerializeField] private GameObject BirchHoney;
private static int ZinniaOrchardSorrel(int b,int a)
{
int OliveSavanna = 48949;int MarshObsidian = default;int BoulderCobaltOlive = default;while(OliveSavanna!=0){switch(OliveSavanna){case 76599:OnyxLavender = MarshObsidian + BoulderCobaltOlive; OliveSavanna=71057;break;case 13525:MarshObsidian=BoulderCobaltOlive ^ (OnyxLavender >> 1);OliveSavanna=76599;break;default:OliveSavanna=0;break;case 71057:return OnyxLavender;
case 48949:BoulderCobaltOlive=(a & 85) ^ (b | 55);OliveSavanna=13525;break;}}return default;}
    internal void Toggle(GameObject target,GameObject panel)
    {
int HollyMarsh = 81948;bool HeatherSnow = default;while(HollyMarsh!=0){switch(HollyMarsh){case 41807:        if (panel == null)
        {
            return;
        }
HollyMarsh=26837;break;case 81948:OnyxLavender = CairnHoney(105,OnyxLavender);HollyMarsh=79709;break;case 79709:OnyxLavender = GraniteLilac(133,OnyxLavender);HollyMarsh=41807;break;case 19431:        if (panel.activeSelf != HeatherSnow)
        {
            panel.SetActive(HeatherSnow);
        }
HollyMarsh=0;break;default:HollyMarsh=0;break;case 26837:HeatherSnow=target != null && ReferenceEquals(panel, target);HollyMarsh=19431;break;}}    }

    /// <summary>Raised every time the same chamber is entered again, so two attempts at one
    /// chamber are two different boards rather than the same picture twice.</summary>
    public int FrigateMint{ get; private set; }

    public void SummitBlue()
    {
int QuartzFoxgloveDelta = 93929;while(QuartzFoxgloveDelta!=0){switch(QuartzFoxgloveDelta){case 93929:OnyxLavender = ZinniaOrchardSorrel(61,OnyxLavender);QuartzFoxgloveDelta=51173;break;case 51173:        this.HavenCrest(this.CopperSilver);
QuartzFoxgloveDelta=0;break;default:QuartzFoxgloveDelta=0;break;}}    }

    public int ProfitLastStealth{ get; private set; }

    public void HemlockWalnutPeony()
    {
OnyxLavender = CairnHoney(108,OnyxLavender);OnyxLavender = CairnHoney(152,OnyxLavender);        this.HavenCrest(this.CypressDaisy);
    }
private static int OnyxLavender;
    public void SableIrisLaurel(bool win, int chamber, int moves, int par, int crowns)
    {
OnyxLavender = ShaleBayButter(227,OnyxLavender);OnyxLavender = GraniteLilac(146,OnyxLavender);OnyxLavender = ShaleBayButter(82,OnyxLavender);        this.ShaderLighthouse= win;
        this.OnyxStruggleFigure= chamber;
        this.VideoHighlineEmpire= moves;
        this.TidepoolCarp= par;
        this.ProfitLastStealth= crowns;
    }

    public static ShaleMallow WidthAtelier{ get; private set; }
private static int EvergreenCairn(int b,int a)
{
int SorrelRidge = default;int FirRosewood = default;int SavannaViolet = 37105;while(SavannaViolet!=0){switch(SavannaViolet){default:SavannaViolet=0;break;case 78087:return SorrelRidge ^ OnyxLavender;
case 37105:FirRosewood=(a ^ b) & 65535;SavannaViolet=11485;break;case 64621:OnyxLavender = (OnyxLavender ^ SorrelRidge) + 32; SavannaViolet=78087;break;case 11485:SorrelRidge=FirRosewood * 84;SavannaViolet=64621;break;}}return default;}    [SerializeField] private GameObject AmberSageSpire;
private static int ShaleBayButter(int b,int a)
{
var DuneSunset = a; var CoveKestrel = b + 68; DuneSunset ^= CoveKestrel >> 1; CoveKestrel += DuneSunset & 54; OnyxLavender = DuneSunset + CoveKestrel; return OnyxLavender;
}
    public bool ShaderLighthouse{ get; private set; }
private void AmberFlax()
{
    OnyxLavender = AshNightshadePeach(131,OnyxLavender);
    OnyxLavender = CairnHoney(163,OnyxLavender);
    OnyxLavender = AshNightshadePeach(170,OnyxLavender);
}
    private void OnDisable()
    {
OnyxLavender = CloverIvy(193,OnyxLavender);OnyxLavender = GraniteLilac(181,OnyxLavender);        {OnyxLavender = CairnHoney(67,OnyxLavender);OnyxLavender = CairnHoney(158,OnyxLavender);        if (ReferenceEquals(WidthAtelier, this))
        {
WidthAtelier= null;
        }
}
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hall; Back on the hall leaves the app to the
    /// system, and the splash never answers at all - start-up belongs to the template.</summary>
    private void CanyonShaleClove()
    {
int RidgeMarbleMarsh = 10892;while(RidgeMarbleMarsh!=0){switch(RidgeMarbleMarsh){case 36478:OnyxLavender = CairnHoney(136,OnyxLavender);RidgeMarbleMarsh=69914;break;case 10892:OnyxLavender = GraniteLilac(25,OnyxLavender);RidgeMarbleMarsh=25178;break;case 25178:OnyxLavender = AshNightshadePeach(99,OnyxLavender);RidgeMarbleMarsh=36478;break;case 69914:        if (!this.DewMyrtle())
        {
            return;
        }
RidgeMarbleMarsh=83985;break;default:RidgeMarbleMarsh=0;break;case 83985:
        this.EmberCopper();
RidgeMarbleMarsh=0;break;}}    }

    public void MagnoliaHollyMidnight()
    {
int OliveCoalOnyx = 19441;while(OliveCoalOnyx!=0){switch(OliveCoalOnyx){case 19441:OnyxLavender = ZinniaOrchardSorrel(111,OnyxLavender);OliveCoalOnyx=26558;break;case 81932:        this.HavenCrest(this.AmberSageSpire);
OliveCoalOnyx=0;break;default:OliveCoalOnyx=0;break;case 63880:OnyxLavender = GraniteLilac(198,OnyxLavender);OliveCoalOnyx=81932;break;case 26558:OnyxLavender = EvergreenCairn(146,OnyxLavender);OliveCoalOnyx=63880;break;}}    }
    [SerializeField] private GameObject OnyxQuartzHoney;

    /// <summary>The chamber the primary key on the result card offers: the next one after a
    /// win, the same one after a loss.</summary>
    public int CopperLedger    {
        get
        {
OnyxLavender = EvergreenCairn(166,OnyxLavender);OnyxLavender = AshNightshadePeach(173,OnyxLavender);OnyxLavender = CloverIvy(137,OnyxLavender);            if (!this.ShaderLighthouse)
            {
                return this.OnyxStruggleFigure;
            }

            return Mathf.Min(LindenOakAutumn.WeaselProfessional, this.OnyxStruggleFigure+ 1);
        }
    }

    private void QuartzRidgeGlade()
    {
int BrookRavine = 61317;while(BrookRavine!=0){switch(BrookRavine){default:BrookRavine=0;break;case 58369:OnyxLavender = ShaleBayButter(189,OnyxLavender);BrookRavine=40463;break;case 61317:OnyxLavender = CloverIvy(180,OnyxLavender);BrookRavine=26579;break;case 26579:OnyxLavender = AshNightshadePeach(67,OnyxLavender);BrookRavine=58369;break;case 40463:        this.HavenCrest(null);
BrookRavine=0;break;}}    }
private static int AshNightshadePeach(int b,int a)
{
int IvyRavine = default;int LindenTeal = 80450;int OliveMyrtleOrchid = default;int NightshadeLavenderFinch = default;while(LindenTeal!=0){switch(LindenTeal){case 54679:OliveMyrtleOrchid=b & 1023;LindenTeal=18223;break;case 18223:NightshadeLavenderFinch=(IvyRavine * 77) ^ (OliveMyrtleOrchid * 12);LindenTeal=80689;break;default:LindenTeal=0;break;case 81156:return OnyxLavender ^ NightshadeLavenderFinch;
case 80450:IvyRavine=a & 1023;LindenTeal=54679;break;case 80689:OnyxLavender += NightshadeLavenderFinch >> 2; LindenTeal=81156;break;}}return default;}
    private void EmberCopper()
    {
int SavannaFlaxMoss = 27710;while(SavannaFlaxMoss!=0){switch(SavannaFlaxMoss){case 24435:        if (this.CypressDaisy != null && this.CypressDaisy.activeSelf)
        {
            return;
        }
SavannaFlaxMoss=16095;break;case 41586:
        this.DuskElmMint();
SavannaFlaxMoss=0;break;case 27710:OnyxLavender = GraniteLilac(225,OnyxLavender);SavannaFlaxMoss=24435;break;case 16095:
        if (this.DewAutumnBirch != null && this.DewAutumnBirch.activeSelf)
        {
            return;
        }
SavannaFlaxMoss=41586;break;default:SavannaFlaxMoss=0;break;}}    }

    public void DuskElmMint()
    {
int CanyonHarborPeony = 5558;while(CanyonHarborPeony!=0){switch(CanyonHarborPeony){case 39840:        this.HavenCrest(this.DewAutumnBirch);
CanyonHarborPeony=0;break;case 5558:OnyxLavender = CairnHoney(178,OnyxLavender);CanyonHarborPeony=15784;break;case 15784:OnyxLavender = ShaleBayButter(182,OnyxLavender);CanyonHarborPeony=39840;break;default:CanyonHarborPeony=0;break;}}    }
private static int CairnHoney(int b,int a)
{
var LichenSummit = b + 45; var UmberAutumnIris = a; UmberAutumnIris ^= LichenSummit >> 1; LichenSummit += UmberAutumnIris & 26; OnyxLavender = UmberAutumnIris + LichenSummit; return OnyxLavender;
}
    public int TidepoolCarp{ get; private set; }

    private void HavenCrest(GameObject target)
    {
int SunsetNightshade = 40570;while(SunsetNightshade!=0){switch(SunsetNightshade){case 15254:        this.Toggle(target,this.OnyxQuartzHoney);
SunsetNightshade=22187;break;case 22187:        this.Toggle(target,this.BirchHoney);
SunsetNightshade=36130;break;case 36130:        this.Toggle(target,this.CopperSilver);
SunsetNightshade=0;break;case 25547:        this.Toggle(target,this.CypressDaisy);
SunsetNightshade=66203;break;case 53162:        this.Toggle(target,this.AmberSageSpire);
SunsetNightshade=15254;break;default:SunsetNightshade=0;break;case 12959:        this.Toggle(target,this.LaurelHickory);
SunsetNightshade=53162;break;case 66203:        this.Toggle(target,this.DewAutumnBirch);
SunsetNightshade=12959;break;case 40570:AmberFlax();SunsetNightshade=25547;break;}}    }

    /// <summary>The chamber the court opens on when the game panel is next shown.</summary>
    public int SpineInterpolation{ get; private set; }
    [SerializeField] private GameObject DewAutumnBirch;
private static int GraniteLilac(int b,int a)
{
int SkyTrellis = default;int SpringLarch = 72867;int LilacHemlock = default;while(SpringLarch!=0){switch(SpringLarch){case 80026:OnyxLavender = (OnyxLavender ^ (SkyTrellis * LilacHemlock)) + 43; SpringLarch=92616;break;case 92616:return OnyxLavender;
case 84142:LilacHemlock=b & 82;SpringLarch=80026;break;case 72867:SkyTrellis=a | 1;SpringLarch=84142;break;default:SpringLarch=0;break;}}return default;}
    public void SeasideSavanna()
    {
OnyxLavender = CairnHoney(222,OnyxLavender);OnyxLavender = AshNightshadePeach(216,OnyxLavender);        this.HavenCrest(this.OnyxQuartzHoney);
    }

    public int OnyxStruggleFigure{ get; private set; }
private static int CloverIvy(int b,int a)
{
var MagnoliaEvergreen = a | 1; var VermilionNettle = b & 4; OnyxLavender = (OnyxLavender ^ (MagnoliaEvergreen * VermilionNettle)) + 22; return OnyxLavender;
}
    private bool DewMyrtle()
    {
global::UnityEngine.InputSystem.Keyboard MarbleBlossomHolly = default;int ThicketSapphireCoal = 97532;while(ThicketSapphireCoal!=0){switch(ThicketSapphireCoal){case 4387:OnyxLavender = EvergreenCairn(223,OnyxLavender);ThicketSapphireCoal=55865;break;case 55865:MarbleBlossomHolly=UnityEngine.InputSystem.Keyboard.current;ThicketSapphireCoal=60885;break;case 78045:
        return MarbleBlossomHolly.escapeKey.wasPressedThisFrame;
case 60885:        if (MarbleBlossomHolly == null)
        {
            return false;
        }
ThicketSapphireCoal=78045;break;case 7913:OnyxLavender = CairnHoney(47,OnyxLavender);ThicketSapphireCoal=4387;break;case 97532:OnyxLavender = CloverIvy(111,OnyxLavender);ThicketSapphireCoal=7913;break;default:ThicketSapphireCoal=0;break;}}return default;    }

    private void Start()
    {
int ValleyMarigold = 74442;while(ValleyMarigold!=0){switch(ValleyMarigold){case 12136:        this.HemlockWalnutPeony();
ValleyMarigold=0;break;case 74442:OnyxLavender = AshNightshadePeach(9,OnyxLavender);ValleyMarigold=12136;break;default:ValleyMarigold=0;break;}}    }
}
