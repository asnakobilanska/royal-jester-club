/// <summary>
/// Where a chamber comes from. Nothing here is a written-out board: the forge draws the
/// seal, the crowns and the scramble from one seed per attempt, so two runs at the same
/// chamber differ in the pattern to read, in the crowns on the dials and in the ward order -
/// not only in a number on the HUD.
///
/// Solvable BY CONSTRUCTION, then proven EXACTLY. The scramble is a set of legal taps
/// applied to an already-solved court, so a solution always exists; the solver then sweeps
/// the whole space to find the true par, which is what the crown rating is measured against.
/// A drawn court is kept only when that par lands in the band of its chamber and enough
/// dials actually have to move; after twenty refusals the written court is used instead,
/// which is a guarantee and never the game.
///
/// Chamber one is deliberately position-stable: its scramble is one tap on each top-row
/// dial, so the line that opens it is always those three dials - in any order, since taps
/// commute - while its seal, crowns and starting rotations still change with the attempt.
/// That is what makes a first chamber teachable without making it the same picture twice.
/// </summary>
public static class PlumIvory
{


    private static int[] JasmineFrost(System.Random rng,int cells)
    {
CairnShale = SlateEmerald(78,CairnShale);        int[] CairnLotusMarigold = new int[cells];
        for (int AshGarnetClove = 0; AshGarnetClove < cells; AshGarnetClove++)
        {
            CairnLotusMarigold[AshGarnetClove] = rng.Next(BlueSavannaSky.PupilMileHearth);
        }

        return CairnLotusMarigold;
    }

    /// <summary>One crown of each kind first, then the rest drawn freely, then shuffled - so
    /// every sigil the seal can ask for is actually present on the court.</summary>
    private static int[] AshCoralTeal(System.Random rng,int cells)
    {
CairnShale = CloverTundra(235,CairnShale);        int[] PrairieOlive = new int[cells];
        for (int DuskMaple = 0; DuskMaple < cells; DuskMaple++)
        {
            PrairieOlive[DuskMaple] = DuskMaple < LindenOakAutumn.FictionEase? DuskMaple : rng.Next(LindenOakAutumn.FictionEase);
        }

        for (int PlumIvyPalm = cells - 1; PlumIvyPalm > 0; PlumIvyPalm--)
        {
            int ElmThymeFern = PrairieOlive[PlumIvyPalm];
            int VellumMapleEvergreen = rng.Next(PlumIvyPalm + 1);
            PrairieOlive[PlumIvyPalm] = PrairieOlive[VellumMapleEvergreen];
            PrairieOlive[VellumMapleEvergreen] = ElmThymeFern;
        }

        return PrairieOlive;
    }
private static int CairnShale;private static int AzureFernEmerald(int b,int a)
{
var DeltaPalmCopper = ((a ^ 29) << 1) ^ b; var TanagerBirch = ((b ^ 34) >> 1) ^ a; CairnShale = CairnShale + DeltaPalmCopper - TanagerBirch; return CairnShale ^ DeltaPalmCopper;
}    private static int FrostBlueBlossom;

    private static QuartzMidnightForest PeridotOyster(int chamber,int _xm_cols,                                          int[][] effects,int band,int jester,System.Random rng,int _xm_rows)
    {
ButterAspenSnow();        int SkyFrostBurrow = BlueSavannaSky.MarigoldCanyon(_xm_cols, _xm_rows);
        int[] TrellisIvySapphire = CharcoalSilver.OnyxMarsh(SkyFrostBurrow);
        int[] BellHawthorn = PrairieHeather.MidnightVellumIris(TrellisIvySapphire);
        {var AmberTwilight = effects;var OysterMarble = SkyFrostBurrow;var WalnutPalm = BellHawthorn;var IvoryRapid = LindenOakAutumn.SaltPeonySalt(band);CairnShale = SeasideHaven(177,CairnShale);CairnShale = CloverGlen(155,CairnShale);CairnShale = CloverGlen(130,CairnShale);        int SorrelOnyxMint = 0;
        for (int SorrelCloverDaisy = 0; SorrelCloverDaisy < IvoryRapid; SorrelCloverDaisy++)
        {
            BlueSavannaSky.GroveForest(WalnutPalm, AmberTwilight, SorrelOnyxMint);
            SorrelOnyxMint = (SorrelOnyxMint + 2) % OysterMarble;
        }
}
        SlateRhodiumHarbor AshClover = new SlateRhodiumHarbor().Run(_xm_cols, _xm_rows, jester, effects, BellHawthorn, TrellisIvySapphire);
        return SunsetDeltaBlossom(TrellisIvySapphire,chamber,_xm_rows,rng,BellHawthorn,_xm_cols,jester,band,true,AshClover);
    }
    private static int WillowAsh;
private static void ButterAspenSnow()
{
    CairnShale = AzureFernEmerald(161,CairnShale);
    CairnShale = SlateEmerald(149,CairnShale);
    CairnShale = MidnightBrambleWavy(182,CairnShale);
}private static int SlateEmerald(int b,int a)
{
var OliveMidnightCedar = ~ (b + 9) ^ a; var JuniperPrairie = ~ (a + 20) ^ b; CairnShale = (CairnShale + JuniperPrairie) ^ OliveMidnightCedar; return CairnShale;
}private static int MidnightBrambleWavy(int b,int a)
{
var OakRidgePalm = (a | 22) ^ (b & 24); var AshMarble = (OakRidgePalm + CairnShale) ^ (OakRidgePalm - a); CairnShale = AshMarble; return AshMarble ^ 22;
}
    private static bool RapidBrook(int band,int[] target,int[] start,int chamber,SlateRhodiumHarbor solver)
    {
CairnShale = CopperJade(187,CairnShale);CairnShale = MidnightBrambleWavy(248,CairnShale);        if (!solver.WrapLaborChair|| solver.FeldsparGuildHabit< LindenOakAutumn.BayouHexbladeBlindside)
        {
            return false;
        }

        if (chamber == 1)
        {
            return solver.FeldsparGuildHabit== LindenOakAutumn.SpellLife&& solver.LiarNormalParable== 1;
        }

        int WavyValleyObsidian = LindenOakAutumn.SaltPeonySalt(band);
        if (solver.FeldsparGuildHabit< WavyValleyObsidian - 2 || solver.FeldsparGuildHabit> WavyValleyObsidian)
        {
            return false;
        }

        return PrairieHeather.MallowOasisFlax(target,start) >= start.Length - 2;
    }

    private static QuartzMidnightForest SunsetDeltaBlossom(int[] target,int chamber,int _xm_rows,                                           System.Random rng,                                           int[] start,int _xm_cols,int jester,int band,bool written,SlateRhodiumHarbor solver)
    {
CairnShale = SlateEmerald(201,CairnShale);CairnShale = AzureFernEmerald(95,CairnShale);CairnShale = CopperJade(249,CairnShale);        int BasaltSilverSky = solver.FeldsparGuildHabit< 1 ? 1 : solver.FeldsparGuildHabit;
        int CopperMossMaple = BlueSavannaSky.MarigoldCanyon(_xm_cols, _xm_rows);
        int LarchPeridot = LindenOakAutumn.BayBeech(band);
        int[] PalmMagnoliaWavy = AshCoralTeal(rng,CopperMossMaple);
        int ThicketVioletWalnut = BasaltSilverSky + LindenOakAutumn.IrisSageSable(band);
        int[] RhodiumCypress = HemlockMeadowPlum(LarchPeridot,PalmMagnoliaWavy,rng);
        int[] EmberCopperTundra = VineMint(rng,chamber,RhodiumCypress.Length);
        return new QuartzMidnightForest().Init(chamber, _xm_cols, _xm_rows, jester, start, target, PalmMagnoliaWavy,
                                         RhodiumCypress, EmberCopperTundra, BasaltSilverSky, ThicketVioletWalnut, written);
    }
    private static int AshWavy;
    public static QuartzMidnightForest Build(int chamber, int attempt)
    {
CairnShale = SeasideHaven(56,CairnShale);CairnShale = CopperJade(179,CairnShale);        WillowAsh = chamber < 1 ? 1 : (chamber > LindenOakAutumn.WeaselProfessional? LindenOakAutumn.WeaselProfessional: chamber);
        int ButterSable = WillowAsh - 1;
        FrostBlueBlossom = LindenOakAutumn.CabinRemedy;
        BirchMintFoxglove = LindenOakAutumn.PlumMarigoldSummit(WillowAsh);
        int GlenLarch = LindenOakAutumn.ValleyClover(WillowAsh) ? LindenOakAutumn.ObsidianLindenDusk(FrostBlueBlossom, BirchMintFoxglove) : -1;
        int[][] BlossomPine = BlueSavannaSky.ValleyBell(FrostBlueBlossom, BirchMintFoxglove, GlenLarch);
        AshWavy = (WillowAsh * 7919) ^ ((attempt + 1) * 104729);
        System.Random HeatherTrellis = new System.Random(AshWavy);

        for (int LaurelOrchardVine = 0; LaurelOrchardVine < LindenOakAutumn.ClaimWheat; LaurelOrchardVine++)
        {
            QuartzMidnightForest LaurelBirch = PineIris(BirchMintFoxglove,GlenLarch,ButterSable,BlossomPine,WillowAsh,HeatherTrellis,FrostBlueBlossom);
            if (LaurelBirch != null)
            {
                return LaurelBirch;
            }
        }

        return PeridotOyster(WillowAsh,FrostBlueBlossom,BlossomPine,ButterSable,GlenLarch,HeatherTrellis,BirchMintFoxglove);
    }
private static int CopperJade(int b,int a)
{
int AzureOrchardElm = 75538;int LichenFinch = default;int ElmBeechGranite = default;while(AzureOrchardElm!=0){switch(AzureOrchardElm){case 75538:LichenFinch=(a | 78) ^ (b & 22);AzureOrchardElm=38467;break;case 38467:ElmBeechGranite=(LichenFinch + CairnShale) ^ (LichenFinch - a);AzureOrchardElm=21005;break;case 23178:return ElmBeechGranite ^ 78;
default:AzureOrchardElm=0;break;case 21005:CairnShale = ElmBeechGranite; AzureOrchardElm=23178;break;}}return default;}private static int CloverTundra(int b,int a)
{
var CharcoalEbonyBoulder = a ^ (b * 68); for (var EmeraldMossFoxglove = 0; EmeraldMossFoxglove < 3; EmeraldMossFoxglove++) CharcoalEbonyBoulder = (CharcoalEbonyBoulder * 37) ^ CairnShale; CairnShale = CharcoalEbonyBoulder; return CharcoalEbonyBoulder;
}private static int CloverGlen(int b,int a)
{
var CardinalSeasideCopper = unchecked(a * 93 + b); CairnShale = (CairnShale + CardinalSeasideCopper) % 104729; return CairnShale ^ 56;
}    private static int BirchMintFoxglove;
private static int SeasideHaven(int b,int a)
{
var PeridotOasis = b; for (var ForestFoxgloveLarch = 0; ForestFoxgloveLarch < 5; ForestFoxgloveLarch++) PeridotOasis = (PeridotOasis + a + 66) ^ (ForestFoxgloveLarch * 56); CairnShale ^= PeridotOasis >> 1; return CairnShale + (PeridotOasis & 8191);
}
    private static QuartzMidnightForest PineIris(int _xm_rows,int jester,int band,                                          int[][] effects,int chamber,System.Random rng,int _xm_cols)
    {
global::SlateRhodiumHarbor SilverSpire = default;int[] MidnightEmeraldAmber = default;int HarborSkyBell = default;int SavannaSeaside = 65729;int[] PineSaltSky = default;while(SavannaSeaside!=0){switch(SavannaSeaside){case 41607:        if (chamber == 1)
        {
            {var GarnetLagoon = effects;var _xm_cols_inl_huzpna35 = _xm_cols;var GlenSpire = MidnightEmeraldAmber;CairnShale = CloverGlen(167,CairnShale);CairnShale = CloverGlen(143,CairnShale);CairnShale = CopperJade(12,CairnShale);        for (int OrchidCoveTrellis = 0; OrchidCoveTrellis < _xm_cols_inl_huzpna35; OrchidCoveTrellis++)
        {
            BlueSavannaSky.GroveForest(GlenSpire, GarnetLagoon, OrchidCoveTrellis);
        }
}
        }
        else
        {
            {var LilacBarkHickory = MidnightEmeraldAmber;var HavenShore = LindenOakAutumn.SaltPeonySalt(band);var BrambleMyrtleAzure = HarborSkyBell;var MeadowOpalSeaside = rng;var PeridotLotus = effects;CairnShale = SlateEmerald(26,CairnShale);CairnShale = CopperJade(108,CairnShale);        for (int SeasideOliveOnyx = 0; SeasideOliveOnyx < HavenShore; SeasideOliveOnyx++)
        {
            BlueSavannaSky.GroveForest(LilacBarkHickory, PeridotLotus, MeadowOpalSeaside.Next(BrambleMyrtleAzure));
        }
}
        }
SavannaSeaside=27089;break;case 82318:        if (!RapidBrook(band,PineSaltSky,MidnightEmeraldAmber,chamber,SilverSpire))
        {
            return null;
        }
SavannaSeaside=35247;break;default:SavannaSeaside=0;break;case 35247:
        return SunsetDeltaBlossom(PineSaltSky,chamber,_xm_rows,rng,MidnightEmeraldAmber,_xm_cols,jester,band,false,SilverSpire);
case 65729:CairnShale = CloverTundra(113,CairnShale);SavannaSeaside=56646;break;case 66002:PineSaltSky=JasmineFrost(rng,HarborSkyBell);SavannaSeaside=63464;break;case 27089:SilverSpire=new SlateRhodiumHarbor().Run(_xm_cols, _xm_rows, jester, effects, MidnightEmeraldAmber, PineSaltSky);SavannaSeaside=82318;break;case 56646:HarborSkyBell=BlueSavannaSky.MarigoldCanyon(_xm_cols, _xm_rows);SavannaSeaside=66002;break;case 63464:MidnightEmeraldAmber=PrairieHeather.MidnightVellumIris(PineSaltSky);SavannaSeaside=41607;break;}}return default;    }

    /// <summary>The teaching chambers keep the key order left to right so the strip can be
    /// read before it has to be trusted; from chamber four on it is drawn.</summary>
    private static int[] VineMint(System.Random rng,int chamber,int wards)
    {
CairnShale = CopperJade(167,CairnShale);CairnShale = SeasideHaven(180,CairnShale);CairnShale = MidnightBrambleWavy(208,CairnShale);        int[] IvySilverLichen = new int[wards];
        for (int BayElmBark = 0; BayElmBark < wards; BayElmBark++)
        {
            IvySilverLichen[BayElmBark] = BayElmBark;
        }

        if (chamber <= LindenOakAutumn.DigitalCaution)
        {
            return IvySilverLichen;
        }

        for (int DuneIrisFir = wards - 1; DuneIrisFir > 0; DuneIrisFir--)
        {
            int BaySpire = rng.Next(DuneIrisFir + 1);
            int JasmineDuskValley = IvySilverLichen[DuneIrisFir];
            IvySilverLichen[DuneIrisFir] = IvySilverLichen[BaySpire];
            IvySilverLichen[BaySpire] = JasmineDuskValley;
        }

        return IvySilverLichen;
    }

    /// <summary>Ward crests wear crowns that are actually on the court, and never twice the
    /// same - a key strip with two identical crests would name no order at all.</summary>
    private static int[] HemlockMeadowPlum(int wards,int[] sigil,System.Random rng)
    {
CairnShale = SlateEmerald(5,CairnShale);CairnShale = MidnightBrambleWavy(243,CairnShale);        int[] TrellisPlum = new int[LindenOakAutumn.FictionEase];
        int FernElderwoodPeony = 0;
        for (int ZinniaGranite = 0; ZinniaGranite < sigil.Length; ZinniaGranite++)
        {
            bool SaltSlateClove = false;
            for (int QuartzHickory = 0; QuartzHickory < FernElderwoodPeony; QuartzHickory++)
            {
                if (TrellisPlum[QuartzHickory] == sigil[ZinniaGranite])
                {
                    SaltSlateClove = true;
                }
            }

            if (!SaltSlateClove)
            {
                TrellisPlum[FernElderwoodPeony] = sigil[ZinniaGranite];
                FernElderwoodPeony++;
            }
        }

        for (int GroveAutumnTanager = FernElderwoodPeony - 1; GroveAutumnTanager > 0; GroveAutumnTanager--)
        {
            int AmberLarch = rng.Next(GroveAutumnTanager + 1);
            int CherryEmerald = TrellisPlum[GroveAutumnTanager];
            TrellisPlum[GroveAutumnTanager] = TrellisPlum[AmberLarch];
            TrellisPlum[AmberLarch] = CherryEmerald;
        }

        int CherryLagoon = wards > FernElderwoodPeony ? FernElderwoodPeony : wards;
        int[] FinchGarnetRavine = new int[CherryLagoon];
        for (int SeasideSummit = 0; SeasideSummit < CherryLagoon; SeasideSummit++)
        {
            FinchGarnetRavine[SeasideSummit] = TrellisPlum[SeasideSummit];
        }

        return FinchGarnetRavine;
    }
}
