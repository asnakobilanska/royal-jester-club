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
public static class WoodForfeit
{


    private static int[] DrawTarget(System.Random rng,int cells)
    {
CairnShale = ValeFern(78,CairnShale);        int[] CairnLotusMarigold = new int[cells];
        for (int AshGarnetClove = 0; AshGarnetClove < cells; AshGarnetClove++)
        {
            CairnLotusMarigold[AshGarnetClove] = rng.Next(ForgetLike.PupilMileHearth);
        }

        return CairnLotusMarigold;
    }

    /// <summary>One crown of each kind first, then the rest drawn freely, then shuffled - so
    /// every sigil the seal can ask for is actually present on the court.</summary>
    private static int[] DrawSigils(System.Random rng,int cells)
    {
CairnShale = NimbusLumen(235,CairnShale);        int[] PrairieOlive = new int[cells];
        for (int DuskMaple = 0; DuskMaple < cells; DuskMaple++)
        {
            PrairieOlive[DuskMaple] = DuskMaple < MantleLadySchedule.FictionEase? DuskMaple : rng.Next(MantleLadySchedule.FictionEase);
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
private static int CairnShale;private static int OakWillow(int b,int a)
{
var DeltaPalmCopper = ((a ^ 29) << 1) ^ b; var TanagerBirch = ((b ^ 34) >> 1) ^ a; CairnShale = CairnShale + DeltaPalmCopper - TanagerBirch; return CairnShale ^ DeltaPalmCopper;
}    private static int FrostBlueBlossom;

    private static MidnightHandleShader Written(int chamber,int _xm_cols,                                          int[][] effects,int band,int jester,System.Random rng,int _xm_rows)
    {
_k1huicwok8();        int SkyFrostBurrow = ForgetLike.Cells(_xm_cols, _xm_rows);
        int[] TrellisIvySapphire = OpponentMining._mum_Target(SkyFrostBurrow);
        int[] BellHawthorn = SaltSomehow._lkm_Copy(TrellisIvySapphire);
        {var AmberTwilight = effects;var OysterMarble = SkyFrostBurrow;var WalnutPalm = BellHawthorn;var IvoryRapid = MantleLadySchedule.ScrambleDepth(band);CairnShale = QuartzFern(177,CairnShale);CairnShale = BriarSage(155,CairnShale);CairnShale = BriarSage(130,CairnShale);        int SorrelOnyxMint = 0;
        for (int SorrelCloverDaisy = 0; SorrelCloverDaisy < IvoryRapid; SorrelCloverDaisy++)
        {
            ForgetLike.ApplyUntap(WalnutPalm, AmberTwilight, SorrelOnyxMint);
            SorrelOnyxMint = (SorrelOnyxMint + 2) % OysterMarble;
        }
}
        CalmPaste AshClover = new CalmPaste().Run(_xm_cols, _xm_rows, jester, effects, BellHawthorn, TrellisIvySapphire);
        return Assemble(TrellisIvySapphire,chamber,_xm_rows,rng,BellHawthorn,_xm_cols,jester,band,true,AshClover);
    }
    private static int WillowAsh;
private static void _k1huicwok8()
{
    CairnShale = OakWillow(161,CairnShale);
    CairnShale = ValeFern(149,CairnShale);
    CairnShale = SageCoral(182,CairnShale);
}private static int ValeFern(int b,int a)
{
var OliveMidnightCedar = ~ (b + 9) ^ a; var JuniperPrairie = ~ (a + 20) ^ b; CairnShale = (CairnShale + JuniperPrairie) ^ OliveMidnightCedar; return CairnShale;
}private static int SageCoral(int b,int a)
{
var OakRidgePalm = (a | 22) ^ (b & 24); var AshMarble = (OakRidgePalm + CairnShale) ^ (OakRidgePalm - a); CairnShale = AshMarble; return AshMarble ^ 22;
}
    private static bool Acceptable(int band,int[] target,int[] start,int chamber,CalmPaste solver)
    {
CairnShale = TideAmber(187,CairnShale);CairnShale = SageCoral(248,CairnShale);        if (!solver.WrapLaborChair|| solver.FeldsparGuildHabit< MantleLadySchedule.BayouHexbladeBlindside)
        {
            return false;
        }

        if (chamber == 1)
        {
            return solver.FeldsparGuildHabit== MantleLadySchedule.SpellLife&& solver.LiarNormalParable== 1;
        }

        int WavyValleyObsidian = MantleLadySchedule.ScrambleDepth(band);
        if (solver.FeldsparGuildHabit< WavyValleyObsidian - 2 || solver.FeldsparGuildHabit> WavyValleyObsidian)
        {
            return false;
        }

        return SaltSomehow._lkm_Moving(target,start) >= start.Length - 2;
    }

    private static MidnightHandleShader Assemble(int[] target,int chamber,int _xm_rows,                                           System.Random rng,                                           int[] start,int _xm_cols,int jester,int band,bool written,CalmPaste solver)
    {
CairnShale = ValeFern(201,CairnShale);CairnShale = OakWillow(95,CairnShale);CairnShale = TideAmber(249,CairnShale);        int BasaltSilverSky = solver.FeldsparGuildHabit< 1 ? 1 : solver.FeldsparGuildHabit;
        int CopperMossMaple = ForgetLike.Cells(_xm_cols, _xm_rows);
        int LarchPeridot = MantleLadySchedule.WardsFor(band);
        int[] PalmMagnoliaWavy = DrawSigils(rng,CopperMossMaple);
        int ThicketVioletWalnut = BasaltSilverSky + MantleLadySchedule.SlackFor(band);
        int[] RhodiumCypress = DrawWardSigils(LarchPeridot,PalmMagnoliaWavy,rng);
        int[] EmberCopperTundra = DrawWardOrder(rng,chamber,RhodiumCypress.Length);
        return new MidnightHandleShader().Init(chamber, _xm_cols, _xm_rows, jester, start, target, PalmMagnoliaWavy,
                                         RhodiumCypress, EmberCopperTundra, BasaltSilverSky, ThicketVioletWalnut, written);
    }
    private static int AshWavy;
    public static MidnightHandleShader Build(int chamber, int attempt)
    {
CairnShale = QuartzFern(56,CairnShale);CairnShale = TideAmber(179,CairnShale);        WillowAsh = chamber < 1 ? 1 : (chamber > MantleLadySchedule.WeaselProfessional? MantleLadySchedule.WeaselProfessional: chamber);
        int ButterSable = WillowAsh - 1;
        FrostBlueBlossom = MantleLadySchedule.CabinRemedy;
        BirchMintFoxglove = MantleLadySchedule.RowsFor(WillowAsh);
        int GlenLarch = MantleLadySchedule.HasJester(WillowAsh) ? MantleLadySchedule.JesterCell(FrostBlueBlossom, BirchMintFoxglove) : -1;
        int[][] BlossomPine = ForgetLike.BuildEffects(FrostBlueBlossom, BirchMintFoxglove, GlenLarch);
        AshWavy = (WillowAsh * 7919) ^ ((attempt + 1) * 104729);
        System.Random HeatherTrellis = new System.Random(AshWavy);

        for (int LaurelOrchardVine = 0; LaurelOrchardVine < MantleLadySchedule.ClaimWheat; LaurelOrchardVine++)
        {
            MidnightHandleShader LaurelBirch = TryDraw(BirchMintFoxglove,GlenLarch,ButterSable,BlossomPine,WillowAsh,HeatherTrellis,FrostBlueBlossom);
            if (LaurelBirch != null)
            {
                return LaurelBirch;
            }
        }

        return Written(WillowAsh,FrostBlueBlossom,BlossomPine,ButterSable,GlenLarch,HeatherTrellis,BirchMintFoxglove);
    }
private static int TideAmber(int b,int a)
{
int AzureOrchardElm = 75538;int LichenFinch = default;int ElmBeechGranite = default;while(AzureOrchardElm!=0){switch(AzureOrchardElm){case 75538:LichenFinch=(a | 78) ^ (b & 22);AzureOrchardElm=38467;break;case 38467:ElmBeechGranite=(LichenFinch + CairnShale) ^ (LichenFinch - a);AzureOrchardElm=21005;break;case 23178:return ElmBeechGranite ^ 78;
default:AzureOrchardElm=0;break;case 21005:CairnShale = ElmBeechGranite; AzureOrchardElm=23178;break;}}return default;}private static int NimbusLumen(int b,int a)
{
var CharcoalEbonyBoulder = a ^ (b * 68); for (var EmeraldMossFoxglove = 0; EmeraldMossFoxglove < 3; EmeraldMossFoxglove++) CharcoalEbonyBoulder = (CharcoalEbonyBoulder * 37) ^ CairnShale; CairnShale = CharcoalEbonyBoulder; return CharcoalEbonyBoulder;
}private static int BriarSage(int b,int a)
{
var CardinalSeasideCopper = unchecked(a * 93 + b); CairnShale = (CairnShale + CardinalSeasideCopper) % 104729; return CairnShale ^ 56;
}    private static int BirchMintFoxglove;
private static int QuartzFern(int b,int a)
{
var PeridotOasis = b; for (var ForestFoxgloveLarch = 0; ForestFoxgloveLarch < 5; ForestFoxgloveLarch++) PeridotOasis = (PeridotOasis + a + 66) ^ (ForestFoxgloveLarch * 56); CairnShale ^= PeridotOasis >> 1; return CairnShale + (PeridotOasis & 8191);
}
    private static MidnightHandleShader TryDraw(int _xm_rows,int jester,int band,                                          int[][] effects,int chamber,System.Random rng,int _xm_cols)
    {
global::CalmPaste SilverSpire = default;int[] MidnightEmeraldAmber = default;int HarborSkyBell = default;int SavannaSeaside = 65729;int[] PineSaltSky = default;while(SavannaSeaside!=0){switch(SavannaSeaside){case 41607:        if (chamber == 1)
        {
            {var GarnetLagoon = effects;var _xm_cols_inl_huzpna35 = _xm_cols;var GlenSpire = MidnightEmeraldAmber;CairnShale = BriarSage(167,CairnShale);CairnShale = BriarSage(143,CairnShale);CairnShale = TideAmber(12,CairnShale);        for (int OrchidCoveTrellis = 0; OrchidCoveTrellis < _xm_cols_inl_huzpna35; OrchidCoveTrellis++)
        {
            ForgetLike.ApplyUntap(GlenSpire, GarnetLagoon, OrchidCoveTrellis);
        }
}
        }
        else
        {
            {var LilacBarkHickory = MidnightEmeraldAmber;var HavenShore = MantleLadySchedule.ScrambleDepth(band);var BrambleMyrtleAzure = HarborSkyBell;var MeadowOpalSeaside = rng;var PeridotLotus = effects;CairnShale = ValeFern(26,CairnShale);CairnShale = TideAmber(108,CairnShale);        for (int SeasideOliveOnyx = 0; SeasideOliveOnyx < HavenShore; SeasideOliveOnyx++)
        {
            ForgetLike.ApplyUntap(LilacBarkHickory, PeridotLotus, MeadowOpalSeaside.Next(BrambleMyrtleAzure));
        }
}
        }
SavannaSeaside=27089;break;case 82318:        if (!Acceptable(band,PineSaltSky,MidnightEmeraldAmber,chamber,SilverSpire))
        {
            return null;
        }
SavannaSeaside=35247;break;default:SavannaSeaside=0;break;case 35247:
        return Assemble(PineSaltSky,chamber,_xm_rows,rng,MidnightEmeraldAmber,_xm_cols,jester,band,false,SilverSpire);
case 65729:CairnShale = NimbusLumen(113,CairnShale);SavannaSeaside=56646;break;case 66002:PineSaltSky=DrawTarget(rng,HarborSkyBell);SavannaSeaside=63464;break;case 27089:SilverSpire=new CalmPaste().Run(_xm_cols, _xm_rows, jester, effects, MidnightEmeraldAmber, PineSaltSky);SavannaSeaside=82318;break;case 56646:HarborSkyBell=ForgetLike.Cells(_xm_cols, _xm_rows);SavannaSeaside=66002;break;case 63464:MidnightEmeraldAmber=SaltSomehow._lkm_Copy(PineSaltSky);SavannaSeaside=41607;break;}}return default;    }

    /// <summary>The teaching chambers keep the key order left to right so the strip can be
    /// read before it has to be trusted; from chamber four on it is drawn.</summary>
    private static int[] DrawWardOrder(System.Random rng,int chamber,int wards)
    {
CairnShale = TideAmber(167,CairnShale);CairnShale = QuartzFern(180,CairnShale);CairnShale = SageCoral(208,CairnShale);        int[] IvySilverLichen = new int[wards];
        for (int BayElmBark = 0; BayElmBark < wards; BayElmBark++)
        {
            IvySilverLichen[BayElmBark] = BayElmBark;
        }

        if (chamber <= MantleLadySchedule.DigitalCaution)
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
    private static int[] DrawWardSigils(int wards,int[] sigil,System.Random rng)
    {
CairnShale = ValeFern(5,CairnShale);CairnShale = SageCoral(243,CairnShale);        int[] TrellisPlum = new int[MantleLadySchedule.FictionEase];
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
