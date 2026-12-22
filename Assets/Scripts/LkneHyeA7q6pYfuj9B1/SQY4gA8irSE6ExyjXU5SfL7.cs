using TMPro;
using UnityEngine;

/// <summary>
/// Four rules, one card each, every one carrying a small diagram built from the SAME pieces
/// the chamber is drawn from - the dial plate, the crown sigils, a ward crest.
///
/// The linkage is the one thing a player cannot guess, so the second card shows it rather
/// than describing it: three plates with the middle one marked, and the arrows the real
/// board draws when a dial is held. A rule page made of different-looking parts teaches the
/// wrong board.
/// </summary>
public sealed class ElmLilacClove : MonoBehaviour
{
private static int MintLaurelClover(int b,int a)
{
var CoalGraniteFrost = b; for (var ObsidianHarborCobalt = 0; ObsidianHarborCobalt < 5; ObsidianHarborCobalt++) CoalGraniteFrost = (CoalGraniteFrost + a + 47) ^ (ObsidianHarborCobalt * 25); MossHemlockSeaside ^= CoalGraniteFrost >> 1; return MossHemlockSeaside + (CoalGraniteFrost & 8191);
}private static int MossHemlockSeaside;
    internal bool BrookGlenIvory;
    internal const float AutumnAutumnPlum = 316f;

    internal void GlenLarchBoulder(RectTransform frame,string title,string lines,int index)
    {
MossHemlockSeaside = ThymeOrchid(40,MossHemlockSeaside);MossHemlockSeaside = AutumnSilver(57,MossHemlockSeaside);MossHemlockSeaside = SandCharcoalBark(112,MossHemlockSeaside);        LotusRapidGranite LindenShaleMarble = LotusRapidGranite.VictimWedge;
        float LarchLichenCobalt = AutumnAutumnPlum + (HeatherTundra + SapphireShale) * index + HeatherTundra * 0.5f;
        RectTransform HeatherBrook = CrimsonMarshSky.ThicketWavy(frame, global::HawthornBeechSky.FlaxUmberJade(new byte[]{215, 211, 6, 142}) + index.ToString(), LindenOakAutumn.PrefixKnockStronghold, LarchLichenCobalt, LindenOakAutumn.NametagAuthor, HeatherTundra);
        TMP_FontAsset CardinalAutumnQuartz = LindenShaleMarble == null ? null : LindenShaleMarble.VeteranLeftTogether;
        RectTransform DawnButter = PrairieHeather.FlaxSky(32f,HeatherBrook);

        RectTransform TidalAzure = CrimsonMarshSky.GraniteFinchCobalt(DawnButter, global::HawthornBeechSky.FlaxUmberJade(new byte[]{193, 207, 11, 140, 139, 23, 155}));
        TidalAzure.anchorMin = new Vector2(0f, 0.5f);
        TidalAzure.anchorMax = new Vector2(0f, 0.5f);
        TidalAzure.pivot = new Vector2(0.5f, 0.5f);
        TidalAzure.sizeDelta = new Vector2(VermilionLinden, VermilionLinden);
        TidalAzure.anchoredPosition = new Vector2(VermilionLinden * 0.5f + 30f, 0f);
        this.BrookMyrtleUmber(index,TidalAzure);

        float SilverSpruceSummit = VermilionLinden + 60f;
        RectTransform TopazGladeUmber = CrimsonMarshSky.GraniteFinchCobalt(DawnButter, global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 207, 30, 135, 156}));
        TopazGladeUmber.anchorMin = new Vector2(0f, 0.52f);
        EbonyWalnutWillow(TopazGladeUmber,SilverSpruceSummit);
        TextMeshProUGUI HavenSableBay = CrimsonMarshSky.LagoonSilver(TopazGladeUmber, CardinalAutumnQuartz, title, LindenOakAutumn.ChokeholdLoss+ 6f, BoulderDawnOlive.RansomnoteRailRemote);
        LarchRosewood.DaisyFinchObsidian(HavenSableBay, TextAlignmentOptions.Left);

        RectTransform KestrelKestrel = CrimsonMarshSky.GraniteFinchCobalt(DawnButter, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 201, 14, 146}));
        KestrelKestrel.anchorMin = new Vector2(0f, 0f);
        KestrelKestrel.anchorMax = new Vector2(1f, 0.52f);
        KestrelKestrel.offsetMin = new Vector2(SilverSpruceSummit, 26f);
        KestrelKestrel.offsetMax = new Vector2(-34f, 0f);
        TextMeshProUGUI GarnetCherryLilac = CrimsonMarshSky.LagoonSilver(KestrelKestrel, CardinalAutumnQuartz, lines, LindenOakAutumn.TeaWellProper+ 4f, BoulderDawnOlive.AssistTap);
        LarchRosewood.DaisyFinchObsidian(GarnetCherryLilac, TextAlignmentOptions.Left);
    }

    internal void BlossomEvergreenBay()
    {
int MallowJayBell = 50605;while(MallowJayBell!=0){switch(MallowJayBell){case 74147:
        this.BrookGlenIvory = true;
MallowJayBell=53972;break;case 23161:        if (this.BrookGlenIvory)
        {
            return;
        }
MallowJayBell=74147;break;default:MallowJayBell=0;break;case 50605:MossHemlockSeaside = SandCharcoalBark(72,MossHemlockSeaside);MallowJayBell=26076;break;case 8058:MossHemlockSeaside = ThymeOrchid(94,MossHemlockSeaside);MallowJayBell=23161;break;case 26076:MossHemlockSeaside = MintLaurelClover(71,MossHemlockSeaside);MallowJayBell=8058;break;case 53972:        this.OnyxShaleIvy();
MallowJayBell=0;break;}}    }
private static int AutumnSilver(int b,int a)
{
var BurrowEvergreen = a; var HickoryAmber = 18; while (HickoryAmber > 0) { BurrowEvergreen ^= b + HickoryAmber; HickoryAmber--; } MossHemlockSeaside ^= BurrowEvergreen + 14; return MossHemlockSeaside;
}private void EbonyWalnutWillow(global::UnityEngine.RectTransform titleRect,float textLeft)
{
    titleRect.anchorMax = new Vector2(1f, 1f);
    titleRect.offsetMin = new Vector2(textLeft, 0f);
    titleRect.offsetMax = new Vector2(-34f, -26f);
}
    private void OnEnable()
    {
MossHemlockSeaside = SandCharcoalBark(69,MossHemlockSeaside);MossHemlockSeaside = ThymeOrchid(142,MossHemlockSeaside);        this.BlossomEvergreenBay();
        {MossHemlockSeaside = ThymeOrchid(175,MossHemlockSeaside);MossHemlockSeaside = TanagerMarbleMyrtle(147,MossHemlockSeaside);        this.StopAllCoroutines();
        this.StartCoroutine(CrimsonMarshSky.BrookBirchCardinal(CrimsonMarshSky.MossBirchHoney(this.gameObject), LindenOakAutumn.YewProcess));
}
    }
private static int TanagerMarbleMyrtle(int b,int a)
{
int MarigoldPlum = 77799;int RidgePeach = default;int SandSummitTanager = default;while(MarigoldPlum!=0){switch(MarigoldPlum){case 90471:return MossHemlockSeaside;
case 77799:SandSummitTanager=(a ^ 96) | 1;MarigoldPlum=59330;break;case 1625:for (var RavineVellum = 0; RavineVellum < 3; RavineVellum++) RidgePeach = (RidgePeach + SandSummitTanager) ^ (b + RavineVellum * 42); MarigoldPlum=38848;break;default:MarigoldPlum=0;break;case 59330:RidgePeach=0;MarigoldPlum=1625;break;case 38848:MossHemlockSeaside ^= RidgePeach; MarigoldPlum=90471;break;}}return default;}    internal const float HoneyBellTidal = 136f;

    internal void CrimsonShaleBrook()
    {
MossHemlockSeaside = AutumnSilver(250,MossHemlockSeaside);        ShaleMallow SableMossLichen = ShaleMallow.WidthAtelier;
        if (SableMossLichen == null)
        {
            return;
        }

        SableMossLichen.DuskElmMint();
    }
    private const float SapphireShale = 34f;
    private const float VermilionLinden = 230f;
    private const float HeatherTundra = 376f;

    /// <summary>Each diagram is drawn from the pieces the real chamber uses, at the angles
    /// the rule is about - a picture of the actual board rather than an illustration of
    /// one.</summary>
    private void BrookMyrtleUmber(int index,RectTransform host)
    {
MossHemlockSeaside = SandCharcoalBark(88,MossHemlockSeaside);MossHemlockSeaside = ThymeOrchid(204,MossHemlockSeaside);MossHemlockSeaside = SandCharcoalBark(178,MossHemlockSeaside);        if (index == 0)
        {
            {var WalnutEvergreen = host;MossHemlockSeaside = ThymeOrchid(245,MossHemlockSeaside);MossHemlockSeaside = TanagerMarbleMyrtle(139,MossHemlockSeaside);        RectTransform IvoryBurrow = CrimsonMarshSky.PalmUmberHickory(WalnutEvergreen, global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 195, 11, 135}), 8f, 46f, 8f, 46f);
        LotusRapidGranite BirchPeach = LotusRapidGranite.VictimWedge;
        RectTransform DewSilverOlive = OrchardTrellisLichen.BurrowTundra(IvoryBurrow, 18f);
        for (int SavannaObsidianVine = 0; SavannaObsidianVine < 2; SavannaObsidianVine++)
        {
int HollyOlive = 73621;global::UnityEngine.RectTransform HeatherCobalt = default;while(HollyOlive!=0){switch(HollyOlive){default:HollyOlive=0;break;case 79677:            CrimsonMarshSky.LotusDaisyMoss(HeatherCobalt, SavannaObsidianVine == 0 ? 0f : -90f);
HollyOlive=0;break;case 73621:HeatherCobalt=CrimsonMarshSky.ElderwoodFoxgloveDaisy(DewSilverOlive, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 5, 156, 151}) + SavannaObsidianVine.ToString(), -44f + 88f * SavannaObsidianVine, 0f, 72f, 72f);HollyOlive=13937;break;case 13937:            CrimsonMarshSky.HollyStoneBay(HeatherCobalt, BirchPeach == null ? null : BirchPeach.DeltaMaple(SavannaObsidianVine), BoulderDawnOlive.FamiliarDryad);
HollyOlive=79677;break;}}        }
}
            return;
        }

        if (index == 1)
        {
            {var BirchFoxgloveValley = host;MossHemlockSeaside = AutumnSilver(102,MossHemlockSeaside);        LotusRapidGranite SapphireSunset = LotusRapidGranite.VictimWedge;
        for (int ObsidianDuneObsidian = 0; ObsidianDuneObsidian < 3; ObsidianDuneObsidian++)
        {
global::UnityEngine.RectTransform HickoryButter = default;global::UnityEngine.RectTransform CloveRapid = default;int MagnoliaBirchLilac = 22323;while(MagnoliaBirchLilac!=0){switch(MagnoliaBirchLilac){case 62440:            CrimsonMarshSky.VermilionZinnia(HickoryButter, SapphireSunset == null ? null : SapphireSunset.RamClearance, ObsidianDuneObsidian == 1 ? BoulderDawnOlive.FamiliarDryad: BoulderDawnOlive.HumerusTenet, 34f);
MagnoliaBirchLilac=308;break;case 54060:            CrimsonMarshSky.HollyStoneBay(CloveRapid, SapphireSunset == null ? null : SapphireSunset.DeltaMaple(ObsidianDuneObsidian + 1), ObsidianDuneObsidian == 1 ? BoulderDawnOlive.ApexFrogHelm: BoulderDawnOlive.GazetteerSpiderGenuine);
MagnoliaBirchLilac=39202;break;case 308:CloveRapid=CrimsonMarshSky.PalmUmberHickory(HickoryButter, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 5, 156, 151}), 12f, 12f, 12f, 12f);MagnoliaBirchLilac=54060;break;case 39202:            CrimsonMarshSky.LotusDaisyMoss(HickoryButter, ObsidianDuneObsidian == 1 ? 24f : -24f);
MagnoliaBirchLilac=0;break;default:MagnoliaBirchLilac=0;break;case 22323:HickoryButter=CrimsonMarshSky.ElderwoodFoxgloveDaisy(BirchFoxgloveValley, global::HawthornBeechSky.FlaxUmberJade(new byte[]{193, 207, 11, 135}) + ObsidianDuneObsidian.ToString(), -74f + 74f * ObsidianDuneObsidian, 0f, 68f, 68f);MagnoliaBirchLilac=62440;break;}}        }
}
            return;
        }

        if (index == 2)
        {
            {global::LotusRapidGranite KestrelIvoryMarigold = default;int HoneySableOak = 43014;global::UnityEngine.RectTransform PlumIris = default;while(HoneySableOak!=0){switch(HoneySableOak){default:HoneySableOak=0;break;case 43014:PlumIris=host;HoneySableOak=96150;break;case 96150:MossHemlockSeaside = ThymeOrchid(127,MossHemlockSeaside);HoneySableOak=67660;break;case 54919:        for (int MarigoldMapleAmber = 0; MarigoldMapleAmber < 4; MarigoldMapleAmber++)
        {
            RectTransform SavannaSummit = CrimsonMarshSky.ElderwoodFoxgloveDaisy(PlumIris, global::HawthornBeechSky.FlaxUmberJade(new byte[]{200, 199, 24, 128}) + MarigoldMapleAmber.ToString(), -72f + 48f * MarigoldMapleAmber, 0f, 34f, 76f);
            CrimsonMarshSky.VermilionZinnia(SavannaSummit, KestrelIvoryMarigold == null ? null : KestrelIvoryMarigold.RamClearance, MarigoldMapleAmber < 3 ? BoulderDawnOlive.FamiliarDryad: BoulderDawnOlive.HumerusTenet, 14f);
        }
HoneySableOak=0;break;case 67660:KestrelIvoryMarigold=LotusRapidGranite.VictimWedge;HoneySableOak=54919;break;}}}
            return;
        }

        {var HeatherTopaz = host;MossHemlockSeaside = ThymeOrchid(124,MossHemlockSeaside);MossHemlockSeaside = ThymeOrchid(129,MossHemlockSeaside);MossHemlockSeaside = MintLaurelClover(177,MossHemlockSeaside);        LotusRapidGranite AshTopazJasmine = LotusRapidGranite.VictimWedge;
        TMP_FontAsset EvergreenThyme = AshTopazJasmine == null ? null : AshTopazJasmine.VeteranLeftTogether;
        for (int FoxgloveTrellisAutumn = 0; FoxgloveTrellisAutumn < 2; FoxgloveTrellisAutumn++)
        {
global::UnityEngine.RectTransform DeltaStone = default;global::UnityEngine.RectTransform PrairieFinch = default;global::UnityEngine.RectTransform TopazMagnoliaGlade = default;int OysterDune = 59172;while(OysterDune!=0){switch(OysterDune){case 93956:            CrimsonMarshSky.LagoonSilver(PrairieFinch, EvergreenThyme, (FoxgloveTrellisAutumn + 1).ToString(), LindenOakAutumn.TeaWellProper, BoulderDawnOlive.AssistTap);
OysterDune=0;break;case 59172:DeltaStone=CrimsonMarshSky.ElderwoodFoxgloveDaisy(HeatherTopaz, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 15, 152, 141}) + FoxgloveTrellisAutumn.ToString(), -52f + 104f * FoxgloveTrellisAutumn, -18f, 86f, 86f);OysterDune=53014;break;default:OysterDune=0;break;case 66060:TopazMagnoliaGlade=CrimsonMarshSky.PalmUmberHickory(DeltaStone, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 5, 156, 151}), 14f, 14f, 14f, 14f);OysterDune=11641;break;case 11641:            CrimsonMarshSky.HollyStoneBay(TopazMagnoliaGlade, AshTopazJasmine == null ? null : AshTopazJasmine.DeltaMaple(FoxgloveTrellisAutumn + 3), FoxgloveTrellisAutumn == 0 ? BoulderDawnOlive.ApexFrogHelm: BoulderDawnOlive.GazetteerSpiderGenuine);
OysterDune=37332;break;case 37332:PrairieFinch=CrimsonMarshSky.ElderwoodFoxgloveDaisy(HeatherTopaz, global::HawthornBeechSky.FlaxUmberJade(new byte[]{202, 212, 14, 130, 151, 23, 154}) + FoxgloveTrellisAutumn.ToString(), -52f + 104f * FoxgloveTrellisAutumn, 62f, 86f, 46f);OysterDune=93956;break;case 53014:            CrimsonMarshSky.VermilionZinnia(DeltaStone, AshTopazJasmine == null ? null : AshTopazJasmine.RamClearance, FoxgloveTrellisAutumn == 0 ? BoulderDawnOlive.FamiliarDryad: BoulderDawnOlive.HumerusTenet, 18f);
OysterDune=66060;break;}}        }
}
    }
    private const float KestrelAspen = 680f;

    internal void OnyxShaleIvy()
    {
int ShaleCrimson = 73901;global::UnityEngine.RectTransform GladeRosewood = default;global::UnityEngine.RectTransform SavannaNightshade = default;global::LotusRapidGranite CrestRhodium = default;global::UnityEngine.RectTransform BoulderObsidianAspen = default;global::UnityEngine.RectTransform CoveGlenEmerald = default;global::UnityEngine.RectTransform MidnightCoalGarnet = default;while(ShaleCrimson!=0){switch(ShaleCrimson){case 41133:MidnightCoalGarnet=CrimsonMarshSky.PalmUmberHickory(CoveGlenEmerald, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 201, 29, 191, 150, 33, 151, 104, 101}), 0f, 0f, 0f, 0f);ShaleCrimson=87262;break;case 8138:        CrimsonMarshSky.AzureClove(BoulderObsidianAspen, CrestRhodium.MeleeYoungHire, Color.white);
ShaleCrimson=41133;break;case 10823:SavannaNightshade=CrimsonMarshSky.EvergreenVellumAzure(CoveGlenEmerald);ShaleCrimson=52156;break;case 31691:        OrchardTrellisLichen.GraniteKestrelValley(GladeRosewood, LindenOakAutumn.PrimeControlFeather, LindenOakAutumn.VialArtisanLife, 0, () => this.CrimsonShaleBrook());
ShaleCrimson=0;break;case 87262:        CrimsonMarshSky.CopperCherry(MidnightCoalGarnet, BoulderDawnOlive.BurrowBeech(BoulderDawnOlive.ApexFrogHelm, 0.82f));
ShaleCrimson=10823;break;case 24420:CrestRhodium=LotusRapidGranite.VictimWedge;ShaleCrimson=30461;break;case 95531:GladeRosewood=CrimsonMarshSky.ThicketWavy(SavannaNightshade, global::HawthornBeechSky.FlaxUmberJade(new byte[]{200, 195, 4, 158, 178, 19, 143}), LindenOakAutumn.PrefixKnockStronghold, LindenOakAutumn.CairnSpireVermilion(HoneyBellTidal), KestrelAspen, HoneyBellTidal);ShaleCrimson=31691;break;case 30461:        if (CoveGlenEmerald == null || CrestRhodium == null)
        {
            return;
        }
ShaleCrimson=59348;break;case 10897:        this.GlenLarchBoulder(SavannaNightshade,global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 242, 56, 162, 178, 51, 214, 82, 67, 38, 41, 158, 8, 198, 17, 9, 145, 3, 168}),            LarchRosewood.HeatherSavannaThicket(global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 238, 47, 203, 178, 51, 175, 59, 94, 82, 48, 146, 1, 198, 16, 26, 152, 3, 169, 235, 221, 62, 35, 59, 242, 148, 22, 126, 147, 136}), global::HawthornBeechSky.FlaxUmberJade(new byte[]{196, 134, 61, 185, 182, 56, 177, 59, 94, 82, 48, 146, 26, 163, 126, 24, 154, 21, 174, 152, 169, 55, 70, 86, 242, 144, 23})),3);
ShaleCrimson=95531;break;case 81949:        this.GlenLarchBoulder(SavannaNightshade,global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 246, 47, 165, 189, 86, 187, 84, 91, 67, 49, 251, 6, 175, 13, 30, 153, 31}),            LarchRosewood.HeatherSavannaThicket(global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 231, 56, 203, 176, 37, 214, 79, 69, 67, 66, 139, 20, 180, 24, 30, 150, 18, 218, 152, 198, 58, 48, 94, 147}), global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 238, 47, 203, 187, 35, 178, 92, 72, 82, 66, 146, 2, 198, 14, 26, 135, 102, 170, 135, 220, 37, 70, 72, 241, 135, 17, 112})),2);
ShaleCrimson=10897;break;case 73901:MossHemlockSeaside = SandCharcoalBark(214,MossHemlockSeaside);ShaleCrimson=98529;break;case 98529:CoveGlenEmerald=this.transform as RectTransform;ShaleCrimson=24420;break;case 52156:        OrchardTrellisLichen.TwilightGarnetOyster(SavannaNightshade, LindenOakAutumn.MailLightningCornerkick, LindenOakAutumn.VictoryFloe);
ShaleCrimson=55029;break;case 55029:
        this.GlenLarchBoulder(SavannaNightshade,global::HawthornBeechSky.FlaxUmberJade(new byte[]{215, 227, 43, 175, 217, 34, 190, 94, 45, 85, 39, 154, 29}),            LarchRosewood.HeatherSavannaThicket(global::HawthornBeechSky.FlaxUmberJade(new byte[]{209, 238, 47, 203, 169, 58, 183, 79, 72, 38, 35, 153, 30, 176, 27, 123, 129, 14, 191, 235, 205, 57, 41, 73, 157, 149, 26, 116, 150, 245, 206, 239, 205, 227, 74, 170, 183, 49, 186, 94}), global::HawthornBeechSky.FlaxUmberJade(new byte[]{192, 240, 47, 185, 160, 86, 181, 73, 66, 81, 44, 251, 28, 179, 13, 15, 245, 0, 179, 133, 192, 37, 46, 59, 252, 146})),0);
ShaleCrimson=10959;break;case 10959:        this.GlenLarchBoulder(SavannaNightshade,global::HawthornBeechSky.FlaxUmberJade(new byte[]{200, 239, 36, 175, 217, 34, 190, 94, 45, 74, 43, 149, 26, 167, 25, 30}),            LarchRosewood.HeatherSavannaThicket(global::HawthornBeechSky.FlaxUmberJade(new byte[]{196, 134, 62, 170, 169, 38, 179, 95, 45, 66, 43, 154, 29, 198, 10, 14, 135, 8, 169, 235, 219, 63, 33, 83, 233, 230, 127}), global::HawthornBeechSky.FlaxUmberJade(new byte[]{204, 242, 57, 203, 183, 51, 191, 92, 69, 68, 45, 142, 3, 181, 126, 15, 128, 20, 180, 235, 197, 51, 32, 79})),1);
ShaleCrimson=81949;break;default:ShaleCrimson=0;break;case 59348:BoulderObsidianAspen=CrimsonMarshSky.PalmUmberHickory(CoveGlenEmerald, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 201, 29, 191, 150, 52, 151, 120, 102, 98, 16, 180, 33}), 0f, 0f, 0f, 0f);ShaleCrimson=8138;break;}}    }
private static int SandCharcoalBark(int b,int a)
{
var ShaleElderwoodCoal = (a & 30) ^ (b | 19); var IrisNightshade = ShaleElderwoodCoal ^ (MossHemlockSeaside >> 1); MossHemlockSeaside = IrisNightshade + ShaleElderwoodCoal; return MossHemlockSeaside;
}private static int ThymeOrchid(int b,int a)
{
var SkyHickory = a; for (var PlumEvergreenPlum = 0; PlumEvergreenPlum < 2; PlumEvergreenPlum++) { var GlenSummit = SkyHickory; SkyHickory = b ^ 76 ^ MossHemlockSeaside; b = GlenSummit + 20; } MossHemlockSeaside = SkyHickory + b; return MossHemlockSeaside;
}}
