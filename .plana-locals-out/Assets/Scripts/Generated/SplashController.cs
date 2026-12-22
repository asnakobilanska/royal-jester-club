using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The 120 second clock is a BACKSTOP, never a minimum. Whichever comes first - the template
/// reporting done, or the backstop firing the template timeout - ends the card on that same
/// frame; on a healthy boot it is on screen for a second or two. The clock runs on UNSCALED
/// time, so a paused timescale can neither stretch nor freeze it.
///
/// The lamp row repaints a large area on a short cycle on purpose. The review capture
/// decides "loading has finished" when the frame stops changing, sampled on a coarse grid; a
/// card that only creeps a thin bar is declared settled while it is still the splash, and
/// every later frame then comes back one screen behind. Three wide lamps swapping between
/// gilt and tarnish move enough of that grid for the capture to wait for the real hall.
/// </summary>
public sealed class StickDebuff : MonoBehaviour
{
private static int LimeAspen(int b,int a)
{
int MarbleCherry = default;int DuneTrellisSlate = 94362;while(DuneTrellisSlate!=0){switch(DuneTrellisSlate){case 10474:CoveCrest = MarbleCherry; DuneTrellisSlate=25530;break;case 51749:if ((b & 42) != 0) MarbleCherry = (MarbleCherry + 56) ^ CoveCrest; else MarbleCherry = (MarbleCherry - 56) ^ b; DuneTrellisSlate=10474;break;case 25530:return MarbleCherry + 42;
default:DuneTrellisSlate=0;break;case 94362:MarbleCherry=a;DuneTrellisSlate=51749;break;}}return default;}
    private void LogHandOver()
    {
int HickoryLichen = 40732;while(HickoryLichen!=0){switch(HickoryLichen){default:HickoryLichen=0;break;case 17237:CoveCrest = SageRiver(13,CoveCrest);HickoryLichen=81461;break;case 88317:CoveCrest = LimeAspen(48,CoveCrest);HickoryLichen=17237;break;case 81461:        {
            {CoveCrest = YarnOnyx(201,CoveCrest);CoveCrest = MicaLumen(53,CoveCrest);CoveCrest = ValePikeOnyx(55,CoveCrest);    {
        Debug.Log(global::RolequeueLump.DcxP(new byte[]{222, 213, 26, 135, 152, 5, 158, 70, 45, 110, 3, 181, 53, 198, 49, 45, 176, 52, 218, 170, 253, 86}) + this.SpringBreeze.ToString(global::RolequeueLump.DcxP(new byte[]{181, 136, 90})) + global::RolequeueLump.DcxP(new byte[]{246, 134, 8, 138, 154, 29, 133, 111, 98, 118, 95}) + this.HemlockPrairie);
    }
}
        }
HickoryLichen=0;break;case 40732:CoveCrest = QuartzFernDune(46,CoveCrest);HickoryLichen=88317;break;}}    }
    private float BoulderTanagerBell;
    private const float CopperOnyx = 1636f;

    private void TickLamps()
    {
_xz0qpomrsw();        if (this.PastePrimeGhost)
        {
            return;
        }

        this.MontageBountyNode+= Time.unscaledDeltaTime;
        if (this.MontageBountyNode< ClayEbony)
        {
            return;
        }

        this.MontageBountyNode= 0f;
        this.UmberFoxglove = (this.UmberFoxglove + 1) % RapidFern;
        this.PaintLamps();
    }
    private const float BrambleMallow = 836f;
    private const float SeasideMarigoldUmber = 860f;
private static int CliffAmberCoral(int b,int a)
{
var HollyOrchardRavine = (a | 39) ^ (b & 58); var TwilightSkyThicket = (HollyOrchardRavine + CoveCrest) ^ (HollyOrchardRavine - a); CoveCrest = TwilightSkyThicket; return TwilightSkyThicket ^ 39;
}    private bool HemlockPrairie;
private static int YarnOnyx(int b,int a)
{
var MeadowDewThyme = b + 66; var ElmStone = a; ElmStone ^= MeadowDewThyme >> 1; MeadowDewThyme += ElmStone & 44; CoveCrest = ElmStone + MeadowDewThyme; return CoveCrest;
}
    // -- lifecycle ----------------------------------------------------------

    private void OnEnable()
    {
CoveCrest = MicaLumen(108,CoveCrest);CoveCrest = ValePikeOnyx(10,CoveCrest);CoveCrest = SageRiver(153,CoveCrest);        {int OpalMarigoldDawn = 53383;while(OpalMarigoldDawn!=0){switch(OpalMarigoldDawn){case 53383:CoveCrest = CliffAmberCoral(182,CoveCrest);OpalMarigoldDawn=90622;break;case 90622:CoveCrest = MicaLumen(120,CoveCrest);OpalMarigoldDawn=83241;break;default:OpalMarigoldDawn=0;break;case 4656:        EbonyMyrtle = this;
OpalMarigoldDawn=0;break;case 83241:CoveCrest = LimeAspen(158,CoveCrest);OpalMarigoldDawn=4656;break;}}}
    }
    private const float BeechBasaltThicket = 11f;
    private readonly Image[] BayOakEmerald = new Image[LindenSaltThicket];

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the 120 second window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
int BlueAmberMint = 21604;while(BlueAmberMint!=0){switch(BlueAmberMint){case 21604:CoveCrest = QuartzFernDune(41,CoveCrest);BlueAmberMint=73022;break;case 43906:        if (EbonyMyrtle == null)
        {
            return;
        }
BlueAmberMint=20029;break;default:BlueAmberMint=0;break;case 73022:CoveCrest = SageRiver(241,CoveCrest);BlueAmberMint=43906;break;case 20029:
        EbonyMyrtle.CompleteSplash();
BlueAmberMint=0;break;}}    }
    private bool MyrtleValleyMarsh;
    private float MontageBountyNode    {
        get { CoveCrest = YarnOnyx(212,CoveCrest);CoveCrest = MicaLumen(146,CoveCrest);return SaltSomehow.CrimsonShore.ContainsKey(global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 42, 155, 166, 249, 53, 10, 116, 222, 173})) ? SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 42, 155, 166, 249, 53, 10, 116, 222, 173})] : 0f; }
        set { CoveCrest = QuartzFernDune(236,CoveCrest);CoveCrest = YarnOnyx(47,CoveCrest);CoveCrest = MicaLumen(57,CoveCrest);SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 42, 155, 166, 249, 53, 10, 116, 222, 173})] = value; }
    }

    // -- the card -----------------------------------------------------------

    private void EnsureBuilt()
    {
CoveCrest = YarnOnyx(17,CoveCrest);CoveCrest = CoralVale(170,CoveCrest);        if (this.BrookGlenIvory)
        {
            return;
        }

        this.BrookGlenIvory = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintLamps();
    }
    private const float RapidEmberCoral = 1932f;
private static int CoralVale(int b,int a)
{
var NightshadeEvergreenJasmine = (a + 52) ^ (b - 38); var LilacEmberCoral = (NightshadeEvergreenJasmine << 2) ^ (NightshadeEvergreenJasmine >> 1); CoveCrest += LilacEmberCoral & 65535; return CoveCrest ^ NightshadeEvergreenJasmine;
}
    private bool BrookGlenIvory;
    private const int LindenSaltThicket = 8;
private static int QuartzFernDune(int b,int a)
{
var CoalOrchard = unchecked(a * a + b * 40); var OliveWillow = unchecked(CoalOrchard ^ (CoalOrchard >> 4) ^ 42); CoveCrest = CoveCrest + OliveWillow; return CoveCrest;
}
    private void PaintProgress()
    {
CoveCrest = LimeAspen(146,CoveCrest);CoveCrest = LimeAspen(40,CoveCrest);CoveCrest = ValePikeOnyx(120,CoveCrest);        float ClayBreezeCairn = this.BoulderTanagerBell * LindenSaltThicket;
        for (int JayDaisy = 0; JayDaisy < LindenSaltThicket; JayDaisy++)
        {
            if (this.BayOakEmerald[JayDaisy] == null)
            {
                continue;
            }

            this.BayOakEmerald[JayDaisy].color = JayDaisy < ClayBreezeCairn ? BoarhideSerpent.FamiliarDryad: BoarhideSerpent.HumerusTenet;
        }

        if (this.WillowFrostOpal != null)
        {
            SugarFeedBlast.SetText(this.WillowFrostOpal, Mathf.RoundToInt(this.BoulderTanagerBell * 100f).ToString() + global::RolequeueLump.DcxP(new byte[]{160}));
        }
    }

    private void SetPaused(bool value)
    {
int HeatherIvoryPine = 2213;while(HeatherIvoryPine!=0){switch(HeatherIvoryPine){default:HeatherIvoryPine=0;break;case 82716:CoveCrest = ValePikeOnyx(122,CoveCrest);HeatherIvoryPine=9423;break;case 24138:        this.MyrtleValleyMarsh = value;
HeatherIvoryPine=0;break;case 2213:CoveCrest = MicaLumen(81,CoveCrest);HeatherIvoryPine=82716;break;case 9423:CoveCrest = QuartzFernDune(120,CoveCrest);HeatherIvoryPine=24138;break;}}    }

    // -- the template contract ----------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
int TwilightGlade = 85726;while(TwilightGlade!=0){switch(TwilightGlade){default:TwilightGlade=0;break;case 34191:
        EbonyMyrtle.SetPaused(true);
TwilightGlade=0;break;case 85726:CoveCrest = ValePikeOnyx(105,CoveCrest);TwilightGlade=89930;break;case 89930:CoveCrest = LimeAspen(248,CoveCrest);TwilightGlade=6260;break;case 6260:        if (EbonyMyrtle == null)
        {
            return;
        }
TwilightGlade=34191;break;}}    }
private static int MicaLumen(int b,int a)
{
var ButterBlossomAsh = a * 58 - b * 28; var RhodiumVinePrairie = ButterBlossomAsh ^ (ButterBlossomAsh >> 8); CoveCrest = (CoveCrest + RhodiumVinePrairie) & 268435455; return CoveCrest ^ 58;
}    private const float HeatherTundra = 392f;

    private void BuildShell()
    {
CoveCrest = ValePikeOnyx(12,CoveCrest);CoveCrest = SageRiver(59,CoveCrest);        DealerLikelyGravitywell GrovePrairieElderwood = DealerLikelyGravitywell.VictimWedge;
        RectTransform ZinniaHoneySeaside = this.transform as RectTransform;
        if (ZinniaHoneySeaside == null || GrovePrairieElderwood == null)
        {
            return;
        }

        RectTransform PlumZinnia = PainFjord.Stretch(ZinniaHoneySeaside, global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 180, 122, 110, 109, 6, 169, 62, 150}), 0f, 0f, 0f, 0f);
        PainFjord.Backdrop(PlumZinnia, GrovePrairieElderwood.WindwalkerStalk, Color.white);

        // A heavy wash is what makes this read as a different frame from the hall, which
        // washes its own art at a fraction of this.
        RectTransform ForestTeal = PainFjord.Stretch(ZinniaHoneySeaside, global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 161, 122, 126, 110}), 0f, 0f, 0f, 0f);
        PainFjord.Fill(ForestTeal, BoarhideSerpent.WithAlpha(BoarhideSerpent.ApexFrogHelm, 0.89f));
        TMP_FontAsset BarkSnowGrove = GrovePrairieElderwood.VeteranLeftTogether;

        RectTransform BurrowSunsetRavine = PainFjord.Frame(ZinniaHoneySeaside);

        this.RapidHawthornAsh = PainFjord.At(BurrowSunsetRavine, global::RolequeueLump.DcxP(new byte[]{199, 212, 11, 133, 157, 59, 151, 105, 102}), MantleLadySchedule.PrefixKnockStronghold, DaisyBlossom, CairnSable, CairnSable);
        PainFjord.Picture(this.RapidHawthornAsh, GrovePrairieElderwood.SoreCarapace, Color.white);

        // Two rules under the mark: they give the upper half an edge to sit on, and they are
        // the simplest thing that stops a brand card reading as one object in a void.
        RectTransform AmberBasalt = PainFjord.At(BurrowSunsetRavine, global::RolequeueLump.DcxP(new byte[]{215, 211, 6, 142, 174, 31, 146, 126}), MantleLadySchedule.PrefixKnockStronghold, OliveSeaside, 760f, 6f);
        PainFjord.Fill(AmberBasalt, BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0.75f));
        RectTransform DewTealJade = PainFjord.At(BurrowSunsetRavine, global::RolequeueLump.DcxP(new byte[]{215, 211, 6, 142, 173, 30, 159, 117}), MantleLadySchedule.PrefixKnockStronghold, OliveSeaside + 26f, 400f, 3f);
        PainFjord.Fill(DewTealJade, BoarhideSerpent.WithAlpha(BoarhideSerpent.RansomnoteRailRemote, 0.45f));

        {var SnowSaltHaven = BurrowSunsetRavine;CoveCrest = SageRiver(243,CoveCrest);CoveCrest = ValePikeOnyx(120,CoveCrest);        DealerLikelyGravitywell UmberElderwood = DealerLikelyGravitywell.VictimWedge;

        float JuniperEmber = -AshSavannaRidge;
        RectTransform WalnutSage = PainFjord.At(SnowSaltHaven, global::RolequeueLump.DcxP(new byte[]{201, 199, 7, 155, 186, 23, 132, 127}), MantleLadySchedule.PrefixKnockStronghold, MidnightUmberOpal, WalnutTanager, HeatherTundra);
        RectTransform ElderwoodMapleNettle = DrainResident.Well(WalnutSage, 34f);
        for (int SpruceZinniaClove = 0; SpruceZinniaClove < RapidFern; SpruceZinniaClove++)
        {
            RectTransform VellumCloveHeather = PainFjord.Local(ElderwoodMapleNettle, global::RolequeueLump.DcxP(new byte[]{201, 199, 7, 155}) + SpruceZinniaClove.ToString(), 0f, JuniperEmber + AshSavannaRidge * SpruceZinniaClove, BrambleMallow, CedarKestrelObsidian);
            this.BaySage[SpruceZinniaClove] = PainFjord.Plate(VellumCloveHeather, UmberElderwood == null ? null : UmberElderwood.RamClearance, BoarhideSerpent.HumerusTenet, CedarKestrelObsidian * 0.5f);
        }
}
        {global::UnityEngine.RectTransform SpruceBurrowMint = default;float DuneDawnThicket = default;global::UnityEngine.RectTransform BrookDuskGranite = default;global::DealerLikelyGravitywell BirchHawthornLilac = default;global::TMPro.TMP_FontAsset MarigoldLotus = default;global::UnityEngine.RectTransform MarshBayHickory = default;int FlaxVine = 88043;float OysterQuartzSable = default;global::UnityEngine.RectTransform BarkIvory = default;global::UnityEngine.RectTransform SaltMagnoliaEmber = default;float KestrelFernViolet = default;while(FlaxVine!=0){switch(FlaxVine){case 39337:        this.WillowFrostOpal = PainFjord.Label(BarkIvory, MarigoldLotus, global::RolequeueLump.DcxP(new byte[]{181, 131}), MantleLadySchedule.MortarSpeciesNews, BoarhideSerpent.FamiliarDryad);
FlaxVine=0;break;case 75798:SpruceBurrowMint=PainFjord.At(BrookDuskGranite, global::RolequeueLump.DcxP(new byte[]{201, 201, 11, 143, 144, 24, 145, 87, 108, 100, 7, 183}), MantleLadySchedule.PrefixKnockStronghold, CopperOnyx, 900f, 76f);FlaxVine=20039;break;case 7909:KestrelFernViolet=SeasideMarigoldUmber - 36f;FlaxVine=75767;break;case 31021:BirchHawthornLilac=DealerLikelyGravitywell.VictimWedge;FlaxVine=75798;break;case 20039:        PainFjord.Label(SpruceBurrowMint, MarigoldLotus, MantleLadySchedule.WorkerArmor, MantleLadySchedule.ChokeholdLoss, BoarhideSerpent.RansomnoteRailRemote);
FlaxVine=67298;break;case 88043:BrookDuskGranite=BurrowSunsetRavine;FlaxVine=15263;break;case 51395:CoveCrest = CoralVale(122,CoveCrest);FlaxVine=31021;break;case 34850:CoveCrest = ValePikeOnyx(164,CoveCrest);FlaxVine=51395;break;case 49399:SaltMagnoliaEmber=DrainResident.Well(MarshBayHickory, 24f);FlaxVine=7909;break;case 22521:        for (int SpireBrookQuartz = 0; SpireBrookQuartz < LindenSaltThicket; SpireBrookQuartz++)
        {
            RectTransform LarchCoal = PainFjord.Local(SaltMagnoliaEmber, global::RolequeueLump.DcxP(new byte[]{214, 195, 13}) + SpireBrookQuartz.ToString(),
                OysterQuartzSable + (DuneDawnThicket + BeechBasaltThicket) * SpireBrookQuartz, 0f, DuneDawnThicket, MarshJasmineThyme - 28f);
            this.BayOakEmerald[SpireBrookQuartz] = PainFjord.Plate(LarchCoal, BirchHawthornLilac == null ? null : BirchHawthornLilac.RamClearance, BoarhideSerpent.HumerusTenet, 12f);
        }
FlaxVine=466;break;case 466:BarkIvory=PainFjord.At(BrookDuskGranite, global::RolequeueLump.DcxP(new byte[]{213, 195, 24, 136, 156, 24, 130}), MantleLadySchedule.PrefixKnockStronghold, RapidEmberCoral, 700f, 80f);FlaxVine=39337;break;default:FlaxVine=0;break;case 75767:DuneDawnThicket=(KestrelFernViolet - BeechBasaltThicket * (LindenSaltThicket - 1)) / LindenSaltThicket;FlaxVine=63768;break;case 15263:MarigoldLotus=BarkSnowGrove;FlaxVine=43186;break;case 43186:CoveCrest = YarnOnyx(92,CoveCrest);FlaxVine=34850;break;case 67298:MarshBayHickory=PainFjord.At(BrookDuskGranite, global::RolequeueLump.DcxP(new byte[]{199, 199, 24}), MantleLadySchedule.PrefixKnockStronghold, CharcoalPeridot, SeasideMarigoldUmber, MarshJasmineThyme);FlaxVine=49399;break;case 63768:OysterQuartzSable=-(KestrelFernViolet - DuneDawnThicket) * 0.5f;FlaxVine=22521;break;}}}
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
CoveCrest = ValePikeOnyx(206,CoveCrest);        if (EbonyMyrtle == null)
        {
            return;
        }

        EbonyMyrtle.SetPaused(false);
    }

    private void CompleteSplash()
    {
CoveCrest = CoralVale(161,CoveCrest);        if (this.PastePrimeGhost|| this.TopazSunset)
        {
            return;
        }

        this.TopazSunset = true;
        this.DifferBroadhead= 0f;
        this.BoulderTanagerBell = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank splash forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
CoveCrest = SageRiver(203,CoveCrest);CoveCrest = YarnOnyx(169,CoveCrest);CoveCrest = ValePikeOnyx(117,CoveCrest);        yield return new WaitForSecondsRealtime(MantleLadySchedule.WhetherYouth);
        this.HemlockPrairie = true;
        if (this.PastePrimeGhost|| this.TopazSunset)
        {
            yield break;
        }

        OpponentMining TealWillowSky = OpponentMining.BeastPick;
        if (TealWillowSky != null)
        {
            System.Action LichenGladeElm = TealWillowSky.TakaKnotPress;
            if (LichenGladeElm != null)
            {
                LichenGladeElm();
            }
        }

        if (!this.PastePrimeGhost&& !this.TopazSunset)
        {
            this.CompleteSplash();
        }
    }
    private const float AshSavannaRidge = 112f;
private static int ValePikeOnyx(int b,int a)
{
var RapidLagoon = a & 1023; var MarigoldSage = b & 1023; var FirHollyMoss = (RapidLagoon * 35) ^ (MarigoldSage * 20); CoveCrest += FirHollyMoss >> 2; return CoveCrest ^ FirHollyMoss;
}
    private void DropInstance()
    {
CoveCrest = QuartzFernDune(9,CoveCrest);CoveCrest = SageRiver(66,CoveCrest);        if (ReferenceEquals(EbonyMyrtle, this))
        {
            EbonyMyrtle = null;
        }
    }
    private const float DaisyBlossom = 760f;
    private const float WalnutTanager = 940f;
    private const float OliveSeaside = 1046f;
    private const float ClayEbony = 0.7f;

    private void Start()
    {
CoveCrest = QuartzFernDune(48,CoveCrest);CoveCrest = CoralVale(48,CoveCrest);        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    // -- ticks --------------------------------------------------------------

    private void TickProgress()
    {
CoveCrest = LimeAspen(151,CoveCrest);CoveCrest = YarnOnyx(32,CoveCrest);CoveCrest = SageRiver(8,CoveCrest);        if (this.PastePrimeGhost|| this.TopazSunset || this.MyrtleValleyMarsh)
        {
            return;
        }

        this.SpringBreeze += Time.unscaledDeltaTime;
        this.BoulderTanagerBell = this.PacedProgress(this.SpringBreeze);
        this.PaintProgress();
    }

    private static StickDebuff EbonyMyrtle;
    private TextMeshProUGUI WillowFrostOpal;
    private const float CedarKestrelObsidian = 88f;
    private const int RapidFern = 3;
    private const float CharcoalPeridot = 1800f;

    private void PaintLamps()
    {
CoveCrest = YarnOnyx(221,CoveCrest);CoveCrest = CliffAmberCoral(205,CoveCrest);        for (int ButterFinchCobalt = 0; ButterFinchCobalt < RapidFern; ButterFinchCobalt++)
        {
            if (this.BaySage[ButterFinchCobalt] == null)
            {
                continue;
            }

            this.BaySage[ButterFinchCobalt].color = ButterFinchCobalt == this.UmberFoxglove ? BoarhideSerpent.FamiliarDryad: BoarhideSerpent.HumerusTenet;
        }

        if (this.RapidHawthornAsh != null)
        {
float RhodiumDusk = default;int SapphireDew = 90152;while(SapphireDew!=0){switch(SapphireDew){default:SapphireDew=0;break;case 90152:RhodiumDusk=this.UmberFoxglove == 1 ? 1.04f : 1f;SapphireDew=86610;break;case 86610:            this.RapidHawthornAsh.localScale = Vector3.one * RhodiumDusk;
SapphireDew=0;break;}}        }
    }

    private void OnDisable()
    {
CoveCrest = QuartzFernDune(60,CoveCrest);        this.DropInstance();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
CoveCrest = CliffAmberCoral(114,CoveCrest);CoveCrest = ValePikeOnyx(16,CoveCrest);        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= MantleLadySchedule.WhetherYouth)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }
private static int SageRiver(int b,int a)
{
int NettleCrestMarigold = 65977;int SpringEbony = default;int CloverRapid = default;int LarchTidal = default;while(NettleCrestMarigold!=0){switch(NettleCrestMarigold){case 24891:CloverRapid=(LarchTidal ^ SpringEbony) + (LarchTidal & SpringEbony);NettleCrestMarigold=48650;break;case 68165:return CoveCrest;
case 48650:CoveCrest = (CoveCrest ^ CloverRapid) + (CloverRapid & 255); NettleCrestMarigold=68165;break;case 65977:LarchTidal=b + 51;NettleCrestMarigold=91282;break;case 91282:SpringEbony=a - 22;NettleCrestMarigold=24891;break;default:NettleCrestMarigold=0;break;}}return default;}    private bool TopazSunset;
    private const float MarshJasmineThyme = 72f;
    private const float CairnSable = 430f;
private void _xz0qpomrsw()
{
    CoveCrest = ValePikeOnyx(49,CoveCrest);
    CoveCrest = YarnOnyx(135,CoveCrest);
    CoveCrest = CoralVale(217,CoveCrest);
}    private float SpringBreeze;
    private float DifferBroadhead    {
        get { CoveCrest = CliffAmberCoral(187,CoveCrest);CoveCrest = CliffAmberCoral(129,CoveCrest);return SaltSomehow.CrimsonShore.ContainsKey(global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 32, 147, 165, 224, 5, 14, 88, 209, 169, 49, 80})) ? SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 32, 147, 165, 224, 5, 14, 88, 209, 169, 49, 80})] : 0f; }
        set { CoveCrest = LimeAspen(116,CoveCrest);SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 32, 147, 165, 224, 5, 14, 88, 209, 169, 49, 80})] = value; }
    }

    private void Update()
    {
CoveCrest = YarnOnyx(242,CoveCrest);CoveCrest = CoralVale(148,CoveCrest);CoveCrest = ValePikeOnyx(43,CoveCrest);        this.TickProgress();
        this.TickLamps();
        this.TickFinish();
    }

    private readonly Image[] BaySage = new Image[RapidFern];
    private bool PastePrimeGhost    {
        get { int PlumOyster = 26531;while(PlumOyster!=0){switch(PlumOyster){case 26531:CoveCrest = ValePikeOnyx(194,CoveCrest);PlumOyster=67467;break;default:PlumOyster=0;break;case 12909:return SaltSomehow.LotusMarshOrchard.ContainsKey(global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 37, 149, 166, 249, 26, 3, 111, 216, 162})) ? SaltSomehow.LotusMarshOrchard[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 37, 149, 166, 249, 26, 3, 111, 216, 162})] : false; case 67467:CoveCrest = SageRiver(122,CoveCrest);PlumOyster=12909;break;}}return default;}
        set { CoveCrest = MicaLumen(169,CoveCrest);CoveCrest = CoralVale(208,CoveCrest);SaltSomehow.LotusMarshOrchard[global::RolequeueLump.DcxP(new byte[]{214, 214, 6, 138, 138, 30, 181, 116, 99, 114, 16, 180, 61, 138, 59, 41, 251, 37, 149, 166, 249, 26, 3, 111, 216, 162})] = value; }
    }
    private const float MidnightUmberOpal = 1330f;
private static int CoveCrest;    private const float EvergreenEbonyFinch = 0.3f;

    private void HandOver()
    {
int BellMaple = 49938;global::MarginJuiceMane DaisyGlade = default;while(BellMaple!=0){switch(BellMaple){case 96619:        if (DaisyGlade == null)
        {
            return;
        }
BellMaple=42683;break;case 67919:        this.PastePrimeGhost= true;
BellMaple=11072;break;default:BellMaple=0;break;case 49938:CoveCrest = YarnOnyx(146,CoveCrest);BellMaple=67919;break;case 16124:DaisyGlade=MarginJuiceMane.WidthAtelier;BellMaple=96619;break;case 11072:        this.LogHandOver();
BellMaple=16124;break;case 42683:
        DaisyGlade.OpenMenu();
BellMaple=0;break;}}    }

    private void TickFinish()
    {
CoveCrest = MicaLumen(3,CoveCrest);        if (!this.TopazSunset || this.PastePrimeGhost)
        {
            return;
        }

        this.DifferBroadhead+= Time.unscaledDeltaTime;
        if (this.DifferBroadhead< EvergreenEbonyFinch)
        {
            return;
        }

        this.HandOver();
    }
    private RectTransform RapidHawthornAsh;
    private int UmberFoxglove;
}
