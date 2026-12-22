using TMPro;
using UnityEngine;

/// <summary>
/// The Royal Hall: the screen the app settles on, and the one route into everything else.
///
/// It is rebuilt from scratch every time it is shown rather than updated in place, because
/// the facts it reads - Court Favor, how many chambers are open - change while the player is
/// somewhere else. Rebuilding is cheap here and it removes a whole class of screen that
/// still shows last session's numbers.
///
/// The primary key says PLAY and the three secondary keys say what they open in the words a
/// player would use; each one reaches its screen in a single tap from here.
/// </summary>
public sealed class CureTrueshotSalt : MonoBehaviour
{
private static int PineObsidianViolet;private static int CloverVale(int b,int a)
{
var CopperKestrelNettle = (a ^ b) & 65535; var CrestCairnKestrel = CopperKestrelNettle * 14; PineObsidianViolet = (PineObsidianViolet ^ CrestCairnKestrel) + 19; return CrestCairnKestrel ^ PineObsidianViolet;
}    private const float JadeFlax = 1180f;
    private const float TundraPine = 1416f;
    private const float SandClover = 1216f;
private static int HazeTamarBasin(int b,int a)
{
var CherryOpal = b | 25; var SlateAmberTundra = ~a ^ 63; PineObsidianViolet = (PineObsidianViolet + SlateAmberTundra) ^ CherryOpal; return PineObsidianViolet - SlateAmberTundra;
}    private const float PeridotNettle = 1568f;
    private TextMeshProUGUI AspenDeltaBay;
    private const float SapphireMyrtleRavine = 866f;
    private RectTransform EmberMagnolia;
    private UnityEngine.UI.Image[] IrisUmber;
private static int HazeTideVerde(int b,int a)
{
var NightshadeMallowAspen = ~ (a + 16) ^ b; var LaurelCardinalWillow = ~ (b + 50) ^ a; PineObsidianViolet = (PineObsidianViolet + NightshadeMallowAspen) ^ LaurelCardinalWillow; return PineObsidianViolet;
}private static int FlintKelp(int b,int a)
{
var CrimsonBaySpruce = a - b; if (CrimsonBaySpruce < 0) CrimsonBaySpruce = -CrimsonBaySpruce; CrimsonBaySpruce += 36; PineObsidianViolet = (PineObsidianViolet * 3 + CrimsonBaySpruce) ^ 26; return PineObsidianViolet & 268435455;
}
    private void OnSettings()
    {
PineObsidianViolet = FlintKelp(176,PineObsidianViolet);PineObsidianViolet = ThornUmbra(149,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(240,PineObsidianViolet);        MarginJuiceMane BlossomLagoonJasmine = MarginJuiceMane.WidthAtelier;
        if (BlossomLagoonJasmine == null)
        {
            return;
        }

        BlossomLagoonJasmine.OpenSettings();
    }
private void _jcql5tjops(global::DealerLikelyGravitywell art,global::UnityEngine.RectTransform root)
{
    RectTransform QuartzHemlockHickory = PainFjord.Stretch(root, global::RolequeueLump.DcxP(new byte[] { 205, 199, 6, 135, 187, 23, 149, 112, 105, 116, 13, 171 }), 0f, 0f, 0f, 0f);
    PainFjord.Backdrop(QuartzHemlockHickory, art.CampaignHut, Color.white);
    // A much lighter wash than the splash carries, so the two screens can never be
    // mistaken for one another by a frame comparison or by a person.
    RectTransform IvyDeltaThicket = PainFjord.Stretch(root, global::RolequeueLump.DcxP(new byte[] { 205, 199, 6, 135, 174, 23, 133, 115 }), 0f, 0f, 0f, 0f);
    PainFjord.Fill(IvyDeltaThicket, BoarhideSerpent.WithAlpha(BoarhideSerpent.ApexFrogHelm, 0.52f));
}    private const float LagoonFir = 64f;
    private const float GlenMyrtle = 1650f;

    private int LatestOpened(int unlocked,int opened)
    {
PineObsidianViolet = VineIvory(83,PineObsidianViolet);        if (opened <= 0)
        {
            return 1;
        }

        return unlocked > 1 ? unlocked - 1 : 1;
    }
    private const float CairnSable = 440f;

    private void BuildHall()
    {
PineObsidianViolet = VineIvory(239,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(101,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(213,PineObsidianViolet);        DealerLikelyGravitywell BoulderMagnoliaSnow = DealerLikelyGravitywell.VictimWedge;
        RectTransform LarchKestrelCypress = this.transform as RectTransform;
        if (LarchKestrelCypress == null || BoulderMagnoliaSnow == null)
        {
            return;
        }

        _jcql5tjops(BoulderMagnoliaSnow,LarchKestrelCypress);

        RectTransform VioletHickory = PainFjord.Frame(LarchKestrelCypress);
        this.EmberMagnolia = VioletHickory;
        TMP_FontAsset CoalZinniaZinnia = BoulderMagnoliaSnow.VeteranLeftTogether;

        {var CharcoalViolet = CoalZinniaZinnia;var SageShale = VioletHickory;PineObsidianViolet = DeltaThorn(240,PineObsidianViolet);        RectTransform BarkHarborBrook = PainFjord.At(SageShale, global::RolequeueLump.DcxP(new byte[]{195, 199, 28, 132, 140, 4, 181, 115, 100, 118}), MantleLadySchedule.PrefixKnockStronghold, RavineBrook, SaltSomehow.BrambleBell, SaltSomehow.CopperBark);
        DealerLikelyGravitywell ForestPrairie = DealerLikelyGravitywell.VictimWedge;
        RectTransform DeltaWavy = SaltSomehow._lkm_Card(30f,BarkHarborBrook);

        RectTransform SilverLaurelCoal = PainFjord.Node(DeltaWavy, global::RolequeueLump.DcxP(new byte[]{198, 212, 5, 156, 151}));
        SilverLaurelCoal.anchorMin = new Vector2(0f, 0.5f);
        SilverLaurelCoal.anchorMax = new Vector2(0f, 0.5f);
        SilverLaurelCoal.pivot = new Vector2(0.5f, 0.5f);
        SilverLaurelCoal.sizeDelta = new Vector2(66f, 66f);
        SilverLaurelCoal.anchoredPosition = new Vector2(62f, 0f);
        PainFjord.Picture(SilverLaurelCoal, ForestPrairie == null ? null : ForestPrairie.Crown(0), BoarhideSerpent.FamiliarDryad);

        RectTransform SaltSaltSummit = PainFjord.Node(DeltaWavy, global::RolequeueLump.DcxP(new byte[]{198, 201, 31, 133, 141}));
        SaltSaltSummit.anchorMin = new Vector2(0f, 0f);
        SaltSaltSummit.anchorMax = new Vector2(1f, 1f);
        SaltSaltSummit.offsetMin = new Vector2(118f, 10f);
        SaltSaltSummit.offsetMax = new Vector2(-24f, -10f);
        this.AspenDeltaBay = PainFjord.Label(SaltSaltSummit, CharcoalViolet, "", MantleLadySchedule.BossEnduranceFramerate, BoarhideSerpent.RansomnoteRailRemote);
        SugarFeedBlast.Align(this.AspenDeltaBay, TextAlignmentOptions.Left);
}

        RectTransform BrookBayBlue = PainFjord.At(VioletHickory, global::RolequeueLump.DcxP(new byte[]{199, 212, 11, 133, 157, 59, 151, 105, 102}), MantleLadySchedule.PrefixKnockStronghold, DaisyBlossom, CairnSable, CairnSable);
        PainFjord.Picture(BrookBayBlue, BoulderMagnoliaSnow.SoreCarapace, Color.white);

        RectTransform TanagerHemlockBlossom = PainFjord.At(VioletHickory, global::RolequeueLump.DcxP(new byte[]{202, 196, 0, 142, 154, 2, 159, 109, 104}), MantleLadySchedule.PrefixKnockStronghold, SapphireMyrtleRavine, 920f, 62f);
        PainFjord.Label(TanagerHemlockBlossom, CoalZinniaZinnia, MantleLadySchedule.KnifeBrush, MantleLadySchedule.BossEnduranceFramerate, BoarhideSerpent.AssistTap);

        RectTransform AshBreezeLaurel = PainFjord.At(VioletHickory, global::RolequeueLump.DcxP(new byte[]{213, 212, 5, 140, 139, 19, 133, 104}), MantleLadySchedule.PrefixKnockStronghold, SaltSomehow.PeridotThicketWavy, 920f, 72f);
        this.BoulderTanagerBell = PainFjord.Label(AshBreezeLaurel, CoalZinniaZinnia, "", MantleLadySchedule.ChokeholdLoss, BoarhideSerpent.RansomnoteRailRemote);

        this.BuildSheet(CoalZinniaZinnia,VioletHickory);
    }
    private const float GarnetLilacCrimson = 470f;
private static int DeltaThorn(int b,int a)
{
var OpalRhodiumThicket = (b ^ 47) | 1; var SableOysterPrairie = (a ^ 51) + 1; PineObsidianViolet = PineObsidianViolet ^ (SableOysterPrairie * OpalRhodiumThicket % 100003); return PineObsidianViolet + SableOysterPrairie;
}
    private void BuildSheet(TMP_FontAsset font,RectTransform frame)
    {
PineObsidianViolet = HazeTamarBasin(164,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(103,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(243,PineObsidianViolet);        DealerLikelyGravitywell CanyonPeachTidal = DealerLikelyGravitywell.VictimWedge;
        RectTransform AmberOrchard = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{205, 199, 6, 135, 170, 30, 147, 126, 121}), MantleLadySchedule.PrefixKnockStronghold, GlenMyrtle, MantleLadySchedule.AntiHyperspace, JadeFlax);
        PainFjord.Plate(AmberOrchard, CanyonPeachTidal == null ? null : CanyonPeachTidal.RamClearance, BoarhideSerpent.WithAlpha(BoarhideSerpent.MinimapPerigee, 0.96f), 48f);
        PainFjord.TopRule(AmberOrchard, BoarhideSerpent.FamiliarDryad, 6f);

        RectTransform MagnoliaSpire = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{213, 202, 11, 146, 178, 19, 143}), MantleLadySchedule.PrefixKnockStronghold, SandClover, MintElderwood, SaltSomehow.DuskOnyxShore);
        DrainResident.Gold(MagnoliaSpire, MantleLadySchedule.SettlementArena, MantleLadySchedule.NapeFlowerCorral, 0, () => this.OnPlay());

        RectTransform WalnutRidgeTrellis = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{198, 206, 11, 134, 155, 19, 132, 104, 70, 99, 27}), MantleLadySchedule.PrefixKnockStronghold, TundraPine, HollyPeach, WillowBlueRhodium);
        DrainResident.Stone(WalnutRidgeTrellis, MantleLadySchedule.ShovelTiara, MantleLadySchedule.VialArtisanLife, 0, () => this.OnChambers());

        RectTransform BeechRavine = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{205, 201, 29, 191, 150, 61, 147, 98}), MantleLadySchedule.PrefixKnockStronghold- 247f, PeridotNettle, GarnetLilacCrimson, WillowBlueRhodium);
        DrainResident.Stone(BeechRavine, MantleLadySchedule.MailLightningCornerkick, MantleLadySchedule.BossEnduranceFramerate, 0, () => this.OnHowTo());

        RectTransform LotusIvyFir = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{214, 195, 30, 159, 144, 24, 145, 104, 70, 99, 27}), MantleLadySchedule.PrefixKnockStronghold+ 247f, PeridotNettle, GarnetLilacCrimson, WillowBlueRhodium);
        DrainResident.Stone(LotusIvyFir, MantleLadySchedule.PrettyKingdom, MantleLadySchedule.BossEnduranceFramerate, 0, () => this.OnSettings());

        RectTransform WillowMagnolia = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{195, 199, 28, 132, 140, 4, 166, 114, 125, 117}), MantleLadySchedule.PrefixKnockStronghold, HavenShaleCharcoal, 720f, LagoonFir + 12f);
        this.IrisUmber = DrainResident.CrownPips(WillowMagnolia, 3, LagoonFir, 34f);

        RectTransform SpruceLavender = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{195, 199, 28, 132, 140, 4, 186, 122, 111, 99, 14}), MantleLadySchedule.PrefixKnockStronghold, TundraCairn, 920f, 56f);
        PainFjord.Label(SpruceLavender, font, MantleLadySchedule.SoonQuestlineSurgery, MantleLadySchedule.TeaWellProper, BoarhideSerpent.AssistTap);

        RectTransform ValleyHawthornWillow = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{205, 199, 6, 135, 177, 31, 152, 111}), MantleLadySchedule.PrefixKnockStronghold, RapidBurrow, 960f, 60f);
        PainFjord.Label(ValleyHawthornWillow, font, MantleLadySchedule.FictionWhippedNumerous, MantleLadySchedule.TeaWellProper, BoarhideSerpent.InventorySit);
    }

    private void OnChambers()
    {
PineObsidianViolet = HazeTamarBasin(75,PineObsidianViolet);PineObsidianViolet = VineIvory(51,PineObsidianViolet);PineObsidianViolet = DeltaThorn(78,PineObsidianViolet);        MarginJuiceMane LaurelRosewoodTwilight = MarginJuiceMane.WidthAtelier;
        if (LaurelRosewoodTwilight == null)
        {
            return;
        }

        LaurelRosewoodTwilight.OpenChambers();
    }
    private const float HollyPeach = 964f;

    private void EnsureBuilt()
    {
PineObsidianViolet = HazeTideVerde(64,PineObsidianViolet);        if (this.BrookGlenIvory)
        {
            return;
        }

        this.BrookGlenIvory = true;
        this.BuildHall();
    }
    private TextMeshProUGUI BoulderTanagerBell;

    private void OnHowTo()
    {
PineObsidianViolet = ThornUmbra(33,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(88,PineObsidianViolet);PineObsidianViolet = CloverVale(211,PineObsidianViolet);        MarginJuiceMane BreezeMint = MarginJuiceMane.WidthAtelier;
        if (BreezeMint == null)
        {
            return;
        }

        BreezeMint.OpenHowTo();
    }
    private const float MintElderwood = 720f;

    private void OnPlay()
    {
PineObsidianViolet = HazeTamarBasin(129,PineObsidianViolet);PineObsidianViolet = HazeTamarBasin(146,PineObsidianViolet);PineObsidianViolet = DeltaThorn(172,PineObsidianViolet);        MarginJuiceMane TwilightVioletCanyon = MarginJuiceMane.WidthAtelier;
        if (TwilightVioletCanyon == null)
        {
            return;
        }

        TwilightVioletCanyon.OpenChamber(LeaderLobby.GillTankGroom);
    }

    private bool BrookGlenIvory;
    private const float TundraCairn = 1872f;
private static int VineIvory(int b,int a)
{
var SorrelOrchardMint = a ^ (b << 3) ^ 35; if (SorrelOrchardMint < 0) SorrelOrchardMint = -SorrelOrchardMint + 48; PineObsidianViolet = (PineObsidianViolet * 5 + SorrelOrchardMint) ^ 48; return PineObsidianViolet;
}    private const float RavineBrook = 190f;

    private void OnEnable()
    {
PineObsidianViolet = HazeTideVerde(61,PineObsidianViolet);PineObsidianViolet = HazeTideVerde(114,PineObsidianViolet);        this.EnsureBuilt();
        {PineObsidianViolet = CloverVale(37,PineObsidianViolet);PineObsidianViolet = ThornUmbra(37,PineObsidianViolet);        int VellumTopazFir = LeaderLobby.TypicalHerbHornet;
        int CoalWillowFir = LeaderLobby.GillTankGroom;
        SugarFeedBlast.SetText(this.AspenDeltaBay, LeaderLobby.RushDecayrateAngler.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 137, 74}) + LeaderLobby.YounglingFinger.ToString());
        SugarFeedBlast.SetText(this.BoulderTanagerBell, MantleLadySchedule.IntendFullautoHeavy+ global::RolequeueLump.DcxP(new byte[]{165}) + CoalWillowFir.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 243, 36, 167, 182, 53, 189, 94, 73, 38, 79, 251})
            + SugarFeedBlast.OutOf(VellumTopazFir, MantleLadySchedule.WeaselProfessional) + global::RolequeueLump.DcxP(new byte[]{165, 233, 58, 174, 183, 51, 178}));
        DrainResident.PaintPips(this.IrisUmber, LeaderLobby.Crowns(this.LatestOpened(CoalWillowFir,VellumTopazFir)));
}
        this.PlayIntro();
    }
    private const float WillowBlueRhodium = 128f;
private static int ThornUmbra(int b,int a)
{
var JadeCoalBark = (a & 255) << 8 | (b & 255); PineObsidianViolet = PineObsidianViolet ^ JadeCoalBark ^ 76; return (PineObsidianViolet * 34) & 16777215;
}    private const float HavenShaleCharcoal = 1784f;

    private void PlayIntro()
    {
PineObsidianViolet = CloverVale(129,PineObsidianViolet);PineObsidianViolet = DeltaThorn(94,PineObsidianViolet);        if (this.EmberMagnolia == null)
        {
            return;
        }

        this.StopAllCoroutines();
        this.StartCoroutine(PainFjord.FadeIn(PainFjord.Group(this.gameObject), MantleLadySchedule.YewProcess));
    }
    private const float DaisyBlossom = 548f;
    private const float RapidBurrow = 1988f;
}
