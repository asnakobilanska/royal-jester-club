using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// How the chamber ended, said in the words of this game rather than in "you win".
///
/// Three routes leave it and none of them is a dead end: the next chamber after a win, the
/// same one again, and the hall. A player who has just run out of moves is one tap from
/// another attempt, which is the whole reason a loss here is never a wall.
///
/// It is filled from the facts the app recorded BEFORE the panel was shown, so the card is
/// already correct on the very first frame anyone sees of it - including the first frame a
/// review capture takes.
/// </summary>
public sealed class BarkMallow : MonoBehaviour
{

    internal void GlenLarchBoulder()
    {
MintHollyMarsh = BreezeOasis(217,MintHollyMarsh);MintHollyMarsh = HavenSunsetAspen(238,MintHollyMarsh);        LotusRapidGranite CloverVineCairn = LotusRapidGranite.VictimWedge;
        RectTransform PeonyDusk = this.transform as RectTransform;
        if (PeonyDusk == null || CloverVineCairn == null)
        {
            return;
        }

        TealForestSage(CloverVineCairn,PeonyDusk);

        RectTransform CoralSeasideHolly = CrimsonMarshSky.EvergreenVellumAzure(PeonyDusk);
        TMP_FontAsset EbonySeaside = CloverVineCairn.VeteranLeftTogether;

        // One sheet carries the whole verdict - headline, rating and figures - so the top of
        // the screen reads as a card handed over rather than as four loose lines.
        RectTransform CoalCrest = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{211, 195, 24, 143, 144, 21, 130, 88, 108, 116, 6}), LindenOakAutumn.PrefixKnockStronghold, MidnightUmberOpal, WalnutTanager, HeatherTundra);
        PrairieHeather.FlaxSky(40f,CoalCrest);

        RectTransform AzureIvoryGrove = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 195, 11, 143, 144, 24, 145}), LindenOakAutumn.PrefixKnockStronghold, PrairieHeather.VellumZinniaFinch, 980f, 128f);
        this.AzureWillowCherry = CrimsonMarshSky.LagoonSilver(AzureIvoryGrove, EbonySeaside, "", LindenOakAutumn.MortarSpeciesNews, BoulderDawnOlive.RansomnoteRailRemote);

        RectTransform NightshadeMyrtle = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 207, 26, 152}), LindenOakAutumn.PrefixKnockStronghold, HavenShaleCharcoal, 720f, LagoonFir + 16f);
        this.IrisUmber = OrchardTrellisLichen.EmberLaurel(NightshadeMyrtle, 3, LagoonFir, 46f);

        RectTransform FinchMeadow = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 201, 14, 146}), LindenOakAutumn.PrefixKnockStronghold, HickoryIrisPrairie, 960f, 70f);
        this.ObsidianPeridotWalnut = CrimsonMarshSky.LagoonSilver(FinchMeadow, EbonySeaside, "", LindenOakAutumn.BossEnduranceFramerate, BoulderDawnOlive.AssistTap);

        RectTransform ValleyBeech = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 195, 25, 159}), LindenOakAutumn.PrefixKnockStronghold, RavineTanagerHemlock, 960f, 62f);
        this.CherryPalmWavy = CrimsonMarshSky.LagoonSilver(ValleyBeech, EbonySeaside, "", LindenOakAutumn.TeaWellProper, BoulderDawnOlive.InventorySit);

        RectTransform StoneDawnPlum = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 212, 3, 134, 152, 4, 143, 80, 104, 127}), LindenOakAutumn.PrefixKnockStronghold, CoralDew, PrairieHeather.BayOasisLotus, StoneQuartz);
        this.LilacVioletHeather = OrchardTrellisLichen.HavenJuniper(StoneDawnPlum, LindenOakAutumn.DeltaConduct, LindenOakAutumn.VialArtisanLife, 0, () => this.SummitSorrel());

        RectTransform MeadowSpruce = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{215, 195, 26, 135, 152, 15, 189, 126, 116}), LindenOakAutumn.PrefixKnockStronghold, CoralIvoryBay, PineTopazTanager, WillowBlueRhodium);
        this.PeachTidal = OrchardTrellisLichen.GraniteKestrelValley(MeadowSpruce, LindenOakAutumn.BogSend, LindenOakAutumn.VialArtisanLife, 0, () => this.MidnightPeonyRidge());

        RectTransform SlateGrove = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{200, 195, 4, 158, 178, 19, 143}), LindenOakAutumn.PrefixKnockStronghold, LindenUmberLilac, PineTopazTanager, WillowBlueRhodium);
        OrchardTrellisLichen.GraniteKestrelValley(SlateGrove, LindenOakAutumn.PrimeControlFeather, LindenOakAutumn.VialArtisanLife, 0, () => this.CrimsonShaleBrook());

        RectTransform CoveOakShore = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 199, 28, 132, 140, 4}), LindenOakAutumn.PrefixKnockStronghold, PineFern, 960f, 70f);
        this.AspenDeltaBay = CrimsonMarshSky.LagoonSilver(CoveOakShore, EbonySeaside, "", LindenOakAutumn.ChokeholdLoss, BoulderDawnOlive.RansomnoteRailRemote);

        RectTransform FoxgloveUmber = CrimsonMarshSky.ThicketWavy(CoralSeasideHolly, global::HawthornBeechSky.FlaxUmberJade(new byte[]{195, 201, 5, 159, 156, 4}), LindenOakAutumn.PrefixKnockStronghold, PrairieHeather.CoralOasis, 960f, 62f);
        this.CopperBarkBasalt = CrimsonMarshSky.LagoonSilver(FoxgloveUmber, EbonySeaside, "", LindenOakAutumn.TeaWellProper, BoulderDawnOlive.InventorySit);
    }
private static int MintHollyMarsh;
    /// <summary>Every caption that offers another attempt carries the word AGAIN, so the
    /// route back into the game is named the same way wherever it appears.</summary>
    private string SpringMagnoliaEmber(bool last,bool win)
    {
MintHollyMarsh = RhodiumIvyMint(19,MintHollyMarsh);        if (win && !last)
        {
            return LindenOakAutumn.DeltaConduct;
        }

        return win ? LindenOakAutumn.BogSend: LindenOakAutumn.AndroidNoise;
    }
    internal const float PineFern = 1756f;

    internal void CrimsonShaleBrook()
    {
int FernSpruce = 44774;global::ShaleMallow LagoonSpringSable = default;while(FernSpruce!=0){switch(FernSpruce){case 82146:LagoonSpringSable=ShaleMallow.WidthAtelier;FernSpruce=43036;break;case 44774:MintHollyMarsh = BreezeOasis(218,MintHollyMarsh);FernSpruce=95781;break;case 43036:        if (LagoonSpringSable == null)
        {
            return;
        }
FernSpruce=45764;break;case 95781:MintHollyMarsh = NettleOasisViolet(71,MintHollyMarsh);FernSpruce=26852;break;default:FernSpruce=0;break;case 45764:
        LagoonSpringSable.DuskElmMint();
FernSpruce=0;break;case 26852:MintHollyMarsh = MidnightCrimsonHawthorn(39,MintHollyMarsh);FernSpruce=82146;break;}}    }
    private CrimsonIvory LilacVioletHeather;
    internal const float MidnightUmberOpal = 672f;
    private const float CoralIvoryBay = 1412f;
    private const float WalnutTanager = 972f;
    private const float CoralDew = 1216f;
    private TextMeshProUGUI CherryPalmWavy;

    /// <summary>
    /// A win offers the next chamber first and the same one again below it; a loss offers
    /// the same chamber as the primary key, captioned TRY AGAIN, and hides the second key
    /// rather than showing two ways to do one thing.
    /// </summary>
    internal void Refresh()
    {
bool RidgeTundra = default;bool WalnutForestBell = default;global::ShaleMallow CloverOasisSummit = default;int BrambleCoal = 4235;while(BrambleCoal!=0){switch(BrambleCoal){case 67322:RidgeTundra=CloverOasisSummit.ShaderLighthouse;BrambleCoal=78317;break;case 57319:        LarchRosewood.SeasideMagnolia(this.AzureWillowCherry, RidgeTundra ? LindenOakAutumn.CoffeeSpoilsWail: LindenOakAutumn.UrgeWhole);
BrambleCoal=49645;break;case 1436:        LarchRosewood.SeasideMagnolia(this.CherryPalmWavy, LindenOakAutumn.IntendFullautoHeavy+ global::HawthornBeechSky.FlaxUmberJade(new byte[]{165}) + CloverOasisSummit.OnyxStruggleFigure.ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 228, 47, 184, 173, 86})
            + DuneBark.ClayBramble(CloverOasisSummit.OnyxStruggleFigure).ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 137, 74, 216}));
BrambleCoal=77212;break;case 7388:
        if (this.PeachTidal != null)
        {
            this.PeachTidal.SetActive(RidgeTundra && !WalnutForestBell);
        }
BrambleCoal=0;break;case 77212:        OrchardTrellisLichen.ValleyKestrelPlum(this.IrisUmber, CloverOasisSummit.ProfitLastStealth);
BrambleCoal=68544;break;default:BrambleCoal=0;break;case 24521:        LarchRosewood.SeasideMagnolia(this.ObsidianPeridotWalnut, RidgeTundra ? this.DawnSavannaSpire(CloverOasisSummit) : LindenOakAutumn.BarbStorefront);
BrambleCoal=1436;break;case 86370:        if (CloverOasisSummit == null)
        {
            return;
        }
BrambleCoal=67322;break;case 93706:
        if (this.LilacVioletHeather != null)
        {
            this.LilacVioletHeather.SeasideMagnolia(this.SpringMagnoliaEmber(WalnutForestBell,RidgeTundra));
        }
BrambleCoal=7388;break;case 69153:MintHollyMarsh = RhodiumIvyMint(139,MintHollyMarsh);BrambleCoal=8721;break;case 8721:CloverOasisSummit=ShaleMallow.WidthAtelier;BrambleCoal=86370;break;case 49645:        LarchRosewood.NightshadeSableCypress(this.AzureWillowCherry, RidgeTundra ? BoulderDawnOlive.RansomnoteRailRemote: BoulderDawnOlive.SoupAlarmShoulder);
BrambleCoal=24521;break;case 68544:        LarchRosewood.SeasideMagnolia(this.AspenDeltaBay, LindenOakAutumn.SoonQuestlineSurgery+ global::HawthornBeechSky.FlaxUmberJade(new byte[]{165}) + DuneBark.RushDecayrateAngler.ToString()
            + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 137, 74}) + DuneBark.YounglingFinger.ToString());
BrambleCoal=15801;break;case 78317:WalnutForestBell=CloverOasisSummit.OnyxStruggleFigure>= LindenOakAutumn.WeaselProfessional;BrambleCoal=57319;break;case 4235:MintHollyMarsh = BreezeOasis(22,MintHollyMarsh);BrambleCoal=69153;break;case 15801:        LarchRosewood.SeasideMagnolia(this.CopperBarkBasalt, RidgeTundra && !WalnutForestBell
            ? global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 238, 43, 166, 187, 51, 164, 59}) + CloverOasisSummit.CopperLedger.ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 239, 57, 203, 172, 56, 165, 94, 76, 74, 39, 159})
            : global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 238, 47, 203, 170, 55, 187, 94, 45, 69, 42, 154, 28, 164, 27, 9, 249, 102, 187, 235, 199, 51, 49, 59, 238, 131, 19, 119, 225, 227, 184, 254, 215, 255, 74, 191, 176, 59, 179}));
BrambleCoal=93706;break;}}    }
private static int HavenSunsetAspen(int b,int a)
{
var TrellisDaisyAsh = a & 1023; var SpireOpalMint = b & 1023; var CairnBramble = (TrellisDaisyAsh * 45) ^ (SpireOpalMint * 7); MintHollyMarsh += CairnBramble >> 2; return MintHollyMarsh ^ CairnBramble;
}    private CrimsonIvory PeachTidal;
    internal bool BrookGlenIvory;
    private const float StoneQuartz = 172f;
private static int BreezeOasis(int b,int a)
{
var FernLavenderOlive = a; for (var TealOnyx = 0; TealOnyx < 2; TealOnyx++) { var EbonyJuniper = FernLavenderOlive; FernLavenderOlive = b ^ 61 ^ MintHollyMarsh; b = EbonyJuniper + 44; } MintHollyMarsh = FernLavenderOlive + b; return MintHollyMarsh;
}    private TextMeshProUGUI CopperBarkBasalt;
    private const float WillowBlueRhodium = 136f;
    internal TextMeshProUGUI ObsidianPeridotWalnut;
    private TextMeshProUGUI AzureWillowCherry;

    private void MidnightPeonyRidge()
    {
MintHollyMarsh = HavenSunsetAspen(122,MintHollyMarsh);MintHollyMarsh = BreezeOasis(197,MintHollyMarsh);MintHollyMarsh = RhodiumIvyMint(103,MintHollyMarsh);        ShaleMallow AmberLinden = ShaleMallow.WidthAtelier;
        if (AmberLinden == null)
        {
            return;
        }

        AmberLinden.OrchidPeachGlen(AmberLinden.OnyxStruggleFigure);
    }
    private const float RavineTanagerHemlock = 920f;

    internal void BlossomEvergreenBay()
    {
MintHollyMarsh = BreezeOasis(222,MintHollyMarsh);MintHollyMarsh = MidnightCrimsonHawthorn(181,MintHollyMarsh);        if (this.BrookGlenIvory)
        {
            return;
        }

        this.BrookGlenIvory = true;
        this.GlenLarchBoulder();
    }
private static int NettleOasisViolet(int b,int a)
{
var PrairieGroveMaple = a; PrairieGroveMaple = (PrairieGroveMaple << 5) - PrairieGroveMaple + b + 35; MintHollyMarsh = MintHollyMarsh ^ (PrairieGroveMaple * 38); return MintHollyMarsh + (PrairieGroveMaple & 4095);
}    private const float HickoryIrisPrairie = 836f;
    private const float PineTopazTanager = 680f;

    /// <summary>The primary key: on to the next chamber after a win, back into the same one
    /// after a loss. Both are a fresh attempt, so both reforge the board.</summary>
    private void SummitSorrel()
    {
MintHollyMarsh = BreezeOasis(227,MintHollyMarsh);MintHollyMarsh = MidnightCrimsonHawthorn(52,MintHollyMarsh);        ShaleMallow OasisGrove = ShaleMallow.WidthAtelier;
        if (OasisGrove == null)
        {
            return;
        }

        OasisGrove.OrchidPeachGlen(OasisGrove.CopperLedger);
    }

    private string DawnSavannaSpire(ShaleMallow app)
    {
MintHollyMarsh = MidnightCrimsonHawthorn(76,MintHollyMarsh);MintHollyMarsh = HavenSunsetAspen(84,MintHollyMarsh);        return global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 233, 38, 189, 188, 50, 214, 82, 67, 38}) + app.VideoHighlineEmpire.ToString() + global::HawthornBeechSky.FlaxUmberJade(new byte[]{165, 235, 37, 189, 188, 37, 214, 54, 45}) + LindenOakAutumn.OutcomeRobot+ global::HawthornBeechSky.FlaxUmberJade(new byte[]{165}) + app.TidepoolCarp.ToString();
    }
    private const float HeatherTundra = 672f;
    private const float LagoonFir = 104f;
private static int RhodiumIvyMint(int b,int a)
{
var FlaxBayLagoon = b & 94; var IrisCloveButter = a | 1; MintHollyMarsh = (MintHollyMarsh ^ (IrisCloveButter * FlaxBayLagoon)) + 10; return MintHollyMarsh;
}private static int MidnightCrimsonHawthorn(int b,int a)
{
var DeltaGranite = a; DeltaGranite = (DeltaGranite << 5) - DeltaGranite + b + 76; MintHollyMarsh = MintHollyMarsh ^ (DeltaGranite * 45); return MintHollyMarsh + (DeltaGranite & 4095);
}    private const float LindenUmberLilac = 1572f;
    private const float HavenShaleCharcoal = 660f;

    private void OnEnable()
    {
MintHollyMarsh = BreezeOasis(17,MintHollyMarsh);MintHollyMarsh = RhodiumIvyMint(226,MintHollyMarsh);MintHollyMarsh = HavenSunsetAspen(216,MintHollyMarsh);        this.BlossomEvergreenBay();
        this.Refresh();
        {MintHollyMarsh = MidnightCrimsonHawthorn(161,MintHollyMarsh);        this.StopAllCoroutines();
        this.StartCoroutine(CrimsonMarshSky.BrookBirchCardinal(CrimsonMarshSky.MossBirchHoney(this.gameObject), LindenOakAutumn.YewProcess));
}
    }
    internal TextMeshProUGUI AspenDeltaBay;
    internal UnityEngine.UI.Image[] IrisUmber;
private void TealForestSage(global::LotusRapidGranite art,global::UnityEngine.RectTransform root)
{
    RectTransform VioletSeaside = CrimsonMarshSky.PalmUmberHickory(root, global::HawthornBeechSky.FlaxUmberJade(new byte[] { 215, 195, 25, 158, 149, 2, 180, 122, 110, 109, 6, 169, 62, 150 }), 0f, 0f, 0f, 0f);
    CrimsonMarshSky.AzureClove(VioletSeaside, art.MeleeYoungHire, Color.white);
    RectTransform MarbleLagoon = CrimsonMarshSky.PalmUmberHickory(root, global::HawthornBeechSky.FlaxUmberJade(new byte[] { 215, 195, 25, 158, 149, 2, 161, 122, 126, 110 }), 0f, 0f, 0f, 0f);
    CrimsonMarshSky.CopperCherry(MarbleLagoon, BoulderDawnOlive.BurrowBeech(BoulderDawnOlive.ApexFrogHelm, 0.74f));
}}
