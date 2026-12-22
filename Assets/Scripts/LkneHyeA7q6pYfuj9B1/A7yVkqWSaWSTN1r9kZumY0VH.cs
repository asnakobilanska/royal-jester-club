using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
public sealed class SableOyster : MonoBehaviour
{
private static int PineObsidianViolet;private static int MeadowRapidGlen(int b,int a)
{
var CopperKestrelNettle = (a ^ b) & 65535; var CrestCairnKestrel = CopperKestrelNettle * 14; PineObsidianViolet = (PineObsidianViolet ^ CrestCairnKestrel) + 19; return CrestCairnKestrel ^ PineObsidianViolet;
}    internal const float JadeFlax = 1180f;
    internal const float TundraPine = 1416f;
    private const float SandClover = 1216f;
private static int AzureOysterGranite(int b,int a)
{
var CherryOpal = b | 25; var SlateAmberTundra = ~a ^ 63; PineObsidianViolet = (PineObsidianViolet + SlateAmberTundra) ^ CherryOpal; return PineObsidianViolet - SlateAmberTundra;
}    private const float PeridotNettle = 1568f;
    internal TextMeshProUGUI AspenDeltaBay;
    private const float SapphireMyrtleRavine = 866f;
    internal RectTransform EmberMagnolia;
    internal UnityEngine.UI.Image[] IrisUmber;
private static int CherryPeonyRosewood(int b,int a)
{
var NightshadeMallowAspen = ~ (a + 16) ^ b; var LaurelCardinalWillow = ~ (b + 50) ^ a; PineObsidianViolet = (PineObsidianViolet + NightshadeMallowAspen) ^ LaurelCardinalWillow; return PineObsidianViolet;
}private static int OasisFinch(int b,int a)
{
var CrimsonBaySpruce = a - b; if (CrimsonBaySpruce < 0) CrimsonBaySpruce = -CrimsonBaySpruce; CrimsonBaySpruce += 36; PineObsidianViolet = (PineObsidianViolet * 3 + CrimsonBaySpruce) ^ 26; return PineObsidianViolet & 268435455;
}
    private void HemlockStone()
    {
PineObsidianViolet = OasisFinch(176,PineObsidianViolet);PineObsidianViolet = ShaleCoveFrost(149,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(240,PineObsidianViolet);        ShaleMallow BlossomLagoonJasmine = ShaleMallow.WidthAtelier;
        if (BlossomLagoonJasmine == null)
        {
            return;
        }

        BlossomLagoonJasmine.SummitBlue();
    }
private void LarchQuartzUmber(global::LotusRapidGranite art,global::UnityEngine.RectTransform root)
{
    RectTransform QuartzHemlockHickory = CrimsonMarshSky.PalmUmberHickory(root, global::HawthornBeechSky.FlaxUmberJade(new byte[] { 205, 199, 6, 135, 187, 23, 149, 112, 105, 116, 13, 171 }), 0f, 0f, 0f, 0f);
    CrimsonMarshSky.AzureClove(QuartzHemlockHickory, art.CampaignHut, Color.white);
    // A much lighter wash than the splash carries, so the two screens can never be
    // mistaken for one another by a frame comparison or by a person.
    RectTransform IvyDeltaThicket = CrimsonMarshSky.PalmUmberHickory(root, global::HawthornBeechSky.FlaxUmberJade(new byte[] { 205, 199, 6, 135, 174, 23, 133, 115 }), 0f, 0f, 0f, 0f);
    CrimsonMarshSky.CopperCherry(IvyDeltaThicket, BoulderDawnOlive.BurrowBeech(BoulderDawnOlive.ApexFrogHelm, 0.52f));
}    private const float LagoonFir = 64f;
    private const float GlenMyrtle = 1650f;

    private int CloverHickory(int unlocked,int opened)
    {
PineObsidianViolet = SapphireBeechCharcoal(83,PineObsidianViolet);        if (opened <= 0)
        {
            return 1;
        }

        return unlocked > 1 ? unlocked - 1 : 1;
    }
    private const float CairnSable = 440f;

    private void OasisRidgeCrimson()
    {
PineObsidianViolet = SapphireBeechCharcoal(239,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(101,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(213,PineObsidianViolet);        LotusRapidGranite BoulderMagnoliaSnow = LotusRapidGranite.VictimWedge;
        RectTransform LarchKestrelCypress = this.transform as RectTransform;
        if (LarchKestrelCypress == null || BoulderMagnoliaSnow == null)
        {
            return;
        }

        LarchQuartzUmber(BoulderMagnoliaSnow,LarchKestrelCypress);

        RectTransform VioletHickory = CrimsonMarshSky.EvergreenVellumAzure(LarchKestrelCypress);
        this.EmberMagnolia = VioletHickory;
        TMP_FontAsset CoalZinniaZinnia = BoulderMagnoliaSnow.VeteranLeftTogether;

        {var CharcoalViolet = CoalZinniaZinnia;var SageShale = VioletHickory;PineObsidianViolet = TealCardinalViolet(240,PineObsidianViolet);        RectTransform BarkHarborBrook = CrimsonMarshSky.ThicketWavy(SageShale, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 199, 28, 132, 140, 4, 181, 115, 100, 118}), LindenOakAutumn.PrefixKnockStronghold, RavineBrook, PrairieHeather.BrambleBell, PrairieHeather.CopperBark);
        LotusRapidGranite ForestPrairie = LotusRapidGranite.VictimWedge;
        RectTransform DeltaWavy = PrairieHeather.FlaxSky(30f,BarkHarborBrook);

        RectTransform SilverLaurelCoal = CrimsonMarshSky.GraniteFinchCobalt(DeltaWavy, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 5, 156, 151}));
        SilverLaurelCoal.anchorMin = new Vector2(0f, 0.5f);
        SilverLaurelCoal.anchorMax = new Vector2(0f, 0.5f);
        SilverLaurelCoal.pivot = new Vector2(0.5f, 0.5f);
        SilverLaurelCoal.sizeDelta = new Vector2(66f, 66f);
        SilverLaurelCoal.anchoredPosition = new Vector2(62f, 0f);
        CrimsonMarshSky.HollyStoneBay(SilverLaurelCoal, ForestPrairie == null ? null : ForestPrairie.DeltaMaple(0), BoulderDawnOlive.FamiliarDryad);

        RectTransform SaltSaltSummit = CrimsonMarshSky.GraniteFinchCobalt(DeltaWavy, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 201, 31, 133, 141}));
        SaltSaltSummit.anchorMin = new Vector2(0f, 0f);
        SaltSaltSummit.anchorMax = new Vector2(1f, 1f);
        SaltSaltSummit.offsetMin = new Vector2(118f, 10f);
        SaltSaltSummit.offsetMax = new Vector2(-24f, -10f);
        this.AspenDeltaBay = CrimsonMarshSky.LagoonSilver(SaltSaltSummit, CharcoalViolet, "", LindenOakAutumn.BossEnduranceFramerate, BoulderDawnOlive.RansomnoteRailRemote);
        LarchRosewood.DaisyFinchObsidian(this.AspenDeltaBay, TextAlignmentOptions.Left);
}

        RectTransform BrookBayBlue = CrimsonMarshSky.ThicketWavy(VioletHickory, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 212, 11, 133, 157, 59, 151, 105, 102}), LindenOakAutumn.PrefixKnockStronghold, DaisyBlossom, CairnSable, CairnSable);
        CrimsonMarshSky.HollyStoneBay(BrookBayBlue, BoulderMagnoliaSnow.SoreCarapace, Color.white);

        RectTransform TanagerHemlockBlossom = CrimsonMarshSky.ThicketWavy(VioletHickory, global::HawthornBeechSky.FlaxUmberJade(new byte[]{202, 196, 0, 142, 154, 2, 159, 109, 104}), LindenOakAutumn.PrefixKnockStronghold, SapphireMyrtleRavine, 920f, 62f);
        CrimsonMarshSky.LagoonSilver(TanagerHemlockBlossom, CoalZinniaZinnia, LindenOakAutumn.KnifeBrush, LindenOakAutumn.BossEnduranceFramerate, BoulderDawnOlive.AssistTap);

        RectTransform AshBreezeLaurel = CrimsonMarshSky.ThicketWavy(VioletHickory, global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 212, 5, 140, 139, 19, 133, 104}), LindenOakAutumn.PrefixKnockStronghold, PrairieHeather.PeridotThicketWavy, 920f, 72f);
        this.BoulderTanagerBell = CrimsonMarshSky.LagoonSilver(AshBreezeLaurel, CoalZinniaZinnia, "", LindenOakAutumn.ChokeholdLoss, BoulderDawnOlive.RansomnoteRailRemote);

        this.EvergreenDaisyKestrel(CoalZinniaZinnia,VioletHickory);
    }
    private const float GarnetLilacCrimson = 470f;
private static int TealCardinalViolet(int b,int a)
{
var OpalRhodiumThicket = (b ^ 47) | 1; var SableOysterPrairie = (a ^ 51) + 1; PineObsidianViolet = PineObsidianViolet ^ (SableOysterPrairie * OpalRhodiumThicket % 100003); return PineObsidianViolet + SableOysterPrairie;
}
    private void EvergreenDaisyKestrel(TMP_FontAsset font,RectTransform frame)
    {
PineObsidianViolet = AzureOysterGranite(164,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(103,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(243,PineObsidianViolet);        LotusRapidGranite CanyonPeachTidal = LotusRapidGranite.VictimWedge;
        RectTransform AmberOrchard = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 199, 6, 135, 170, 30, 147, 126, 121}), LindenOakAutumn.PrefixKnockStronghold, GlenMyrtle, LindenOakAutumn.AntiHyperspace, JadeFlax);
        CrimsonMarshSky.VermilionZinnia(AmberOrchard, CanyonPeachTidal == null ? null : CanyonPeachTidal.RamClearance, BoulderDawnOlive.BurrowBeech(BoulderDawnOlive.MinimapPerigee, 0.96f), 48f);
        CrimsonMarshSky.BayClove(AmberOrchard, BoulderDawnOlive.FamiliarDryad, 6f);

        RectTransform MagnoliaSpire = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 202, 11, 146, 178, 19, 143}), LindenOakAutumn.PrefixKnockStronghold, SandClover, MintElderwood, PrairieHeather.DuskOnyxShore);
        OrchardTrellisLichen.HavenJuniper(MagnoliaSpire, LindenOakAutumn.SettlementArena, LindenOakAutumn.NapeFlowerCorral, 0, () => this.LichenJayHemlock());

        RectTransform WalnutRidgeTrellis = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 206, 11, 134, 155, 19, 132, 104, 70, 99, 27}), LindenOakAutumn.PrefixKnockStronghold, TundraPine, HollyPeach, WillowBlueRhodium);
        OrchardTrellisLichen.GraniteKestrelValley(WalnutRidgeTrellis, LindenOakAutumn.ShovelTiara, LindenOakAutumn.VialArtisanLife, 0, () => this.BlueSilver());

        RectTransform BeechRavine = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 201, 29, 191, 150, 61, 147, 98}), LindenOakAutumn.PrefixKnockStronghold- 247f, PeridotNettle, GarnetLilacCrimson, WillowBlueRhodium);
        OrchardTrellisLichen.GraniteKestrelValley(BeechRavine, LindenOakAutumn.MailLightningCornerkick, LindenOakAutumn.BossEnduranceFramerate, 0, () => this.PalmShoreBay());

        RectTransform LotusIvyFir = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 195, 30, 159, 144, 24, 145, 104, 70, 99, 27}), LindenOakAutumn.PrefixKnockStronghold+ 247f, PeridotNettle, GarnetLilacCrimson, WillowBlueRhodium);
        OrchardTrellisLichen.GraniteKestrelValley(LotusIvyFir, LindenOakAutumn.PrettyKingdom, LindenOakAutumn.BossEnduranceFramerate, 0, () => this.HemlockStone());

        RectTransform WillowMagnolia = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 199, 28, 132, 140, 4, 166, 114, 125, 117}), LindenOakAutumn.PrefixKnockStronghold, HavenShaleCharcoal, 720f, LagoonFir + 12f);
        this.IrisUmber = OrchardTrellisLichen.EmberLaurel(WillowMagnolia, 3, LagoonFir, 34f);

        RectTransform SpruceLavender = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 199, 28, 132, 140, 4, 186, 122, 111, 99, 14}), LindenOakAutumn.PrefixKnockStronghold, TundraCairn, 920f, 56f);
        CrimsonMarshSky.LagoonSilver(SpruceLavender, font, LindenOakAutumn.SoonQuestlineSurgery, LindenOakAutumn.TeaWellProper, BoulderDawnOlive.AssistTap);

        RectTransform ValleyHawthornWillow = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 199, 6, 135, 177, 31, 152, 111}), LindenOakAutumn.PrefixKnockStronghold, RapidBurrow, 960f, 60f);
        CrimsonMarshSky.LagoonSilver(ValleyHawthornWillow, font, LindenOakAutumn.FictionWhippedNumerous, LindenOakAutumn.TeaWellProper, BoulderDawnOlive.InventorySit);
    }

    private void BlueSilver()
    {
PineObsidianViolet = AzureOysterGranite(75,PineObsidianViolet);PineObsidianViolet = SapphireBeechCharcoal(51,PineObsidianViolet);PineObsidianViolet = TealCardinalViolet(78,PineObsidianViolet);        ShaleMallow LaurelRosewoodTwilight = ShaleMallow.WidthAtelier;
        if (LaurelRosewoodTwilight == null)
        {
            return;
        }

        LaurelRosewoodTwilight.SeasideSavanna();
    }
    private const float HollyPeach = 964f;

    internal void BlossomEvergreenBay()
    {
PineObsidianViolet = CherryPeonyRosewood(64,PineObsidianViolet);        if (this.BrookGlenIvory)
        {
            return;
        }

        this.BrookGlenIvory = true;
        this.OasisRidgeCrimson();
    }
    internal TextMeshProUGUI BoulderTanagerBell;

    private void PalmShoreBay()
    {
PineObsidianViolet = ShaleCoveFrost(33,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(88,PineObsidianViolet);PineObsidianViolet = MeadowRapidGlen(211,PineObsidianViolet);        ShaleMallow BreezeMint = ShaleMallow.WidthAtelier;
        if (BreezeMint == null)
        {
            return;
        }

        BreezeMint.CloveLaurel();
    }
    private const float MintElderwood = 720f;

    private void LichenJayHemlock()
    {
PineObsidianViolet = AzureOysterGranite(129,PineObsidianViolet);PineObsidianViolet = AzureOysterGranite(146,PineObsidianViolet);PineObsidianViolet = TealCardinalViolet(172,PineObsidianViolet);        ShaleMallow TwilightVioletCanyon = ShaleMallow.WidthAtelier;
        if (TwilightVioletCanyon == null)
        {
            return;
        }

        TwilightVioletCanyon.OrchidPeachGlen(DuneBark.GillTankGroom);
    }

    internal bool BrookGlenIvory;
    private const float TundraCairn = 1872f;
private static int SapphireBeechCharcoal(int b,int a)
{
var SorrelOrchardMint = a ^ (b << 3) ^ 35; if (SorrelOrchardMint < 0) SorrelOrchardMint = -SorrelOrchardMint + 48; PineObsidianViolet = (PineObsidianViolet * 5 + SorrelOrchardMint) ^ 48; return PineObsidianViolet;
}    private const float RavineBrook = 190f;

    private void OnEnable()
    {
PineObsidianViolet = CherryPeonyRosewood(61,PineObsidianViolet);PineObsidianViolet = CherryPeonyRosewood(114,PineObsidianViolet);        this.BlossomEvergreenBay();
        {PineObsidianViolet = MeadowRapidGlen(37,PineObsidianViolet);PineObsidianViolet = ShaleCoveFrost(37,PineObsidianViolet);        int VellumTopazFir = DuneBark.TypicalHerbHornet;
        int CoalWillowFir = DuneBark.GillTankGroom;
        LarchRosewood.SeasideMagnolia(this.AspenDeltaBay, DuneBark.RushDecayrateAngler.ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 137, 74}) + DuneBark.YounglingFinger.ToString());
        LarchRosewood.SeasideMagnolia(this.BoulderTanagerBell, LindenOakAutumn.IntendFullautoHeavy+ global::HawthornBeechSky.FlaxUmberJade(new byte[]{165}) + CoalWillowFir.ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 243, 36, 167, 182, 53, 189, 94, 73, 38, 79, 251})
            + LarchRosewood.CloverOrchidHawthorn(VellumTopazFir, LindenOakAutumn.WeaselProfessional) + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 233, 58, 174, 183, 51, 178}));
        OrchardTrellisLichen.ValleyKestrelPlum(this.IrisUmber, DuneBark.ClayBramble(this.CloverHickory(CoalWillowFir,VellumTopazFir)));
}
        this.PineJayOyster();
    }
    private const float WillowBlueRhodium = 128f;
private static int ShaleCoveFrost(int b,int a)
{
var JadeCoalBark = (a & 255) << 8 | (b & 255); PineObsidianViolet = PineObsidianViolet ^ JadeCoalBark ^ 76; return (PineObsidianViolet * 34) & 16777215;
}    private const float HavenShaleCharcoal = 1784f;

    internal void PineJayOyster()
    {
PineObsidianViolet = MeadowRapidGlen(129,PineObsidianViolet);PineObsidianViolet = TealCardinalViolet(94,PineObsidianViolet);        if (this.EmberMagnolia == null)
        {
            return;
        }

        this.StopAllCoroutines();
        this.StartCoroutine(CrimsonMarshSky.BrookBirchCardinal(CrimsonMarshSky.MossBirchHoney(this.gameObject), LindenOakAutumn.YewProcess));
    }
    private const float DaisyBlossom = 548f;
    private const float RapidBurrow = 1988f;
}
