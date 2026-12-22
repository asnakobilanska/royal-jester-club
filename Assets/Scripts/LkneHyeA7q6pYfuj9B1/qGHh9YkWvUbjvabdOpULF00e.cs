/// <summary>
/// The exact answer to "what is the fewest taps that opens this seal", and one tap sequence
/// that achieves it.
///
/// It can be exact because taps COMMUTE: every tap adds a fixed remainder to every dial, so a
/// solution is a COUNT of taps per dial and never an order. That reduces the whole puzzle to
/// a small system of equations over the quarter turns.
///
/// It is also fast, and that matters more than it looks. The obvious method - sweep every
/// vector in 0..3 per dial - is 262144 vectors on a nine-dial court, and the forge may draw
/// twenty courts before one lands in its band; that is a visible stall the moment a player
/// opens a late chamber. Instead the FIRST ROW is enumerated (64 ways on a three-wide court)
/// and every row below it is then FORCED: the equation of a dial names only itself and its
/// four orthogonal neighbours, so once the rows above a dial are fixed, the dial below it has
/// exactly one possible value. Each candidate is then verified against the real linkage, so
/// nothing is taken on trust. The whole solve is a few thousand operations.
///
/// The enumeration is complete: every solution has SOME first row, and the chase from that
/// row reproduces it, so the minimum found here is the true par and the count is the true
/// number of best lines.
/// </summary>
public sealed class SlateRhodiumHarbor
{

    public bool WrapLaborChair    {
        get { ElderwoodPlum = MarshGranite(18,ElderwoodPlum);return this.FeldsparGuildHabit>= 0; }
    }
private static int SpireMyrtle(int b,int a)
{
int CypressMyrtle = default;int SummitZinniaHarbor = default;int CairnPineFlax = default;int HarborIris = 73455;while(HarborIris!=0){switch(HarborIris){case 77208:return ElderwoodPlum & 536870911;
default:HarborIris=0;break;case 73455:CairnPineFlax=a + b;HarborIris=5483;break;case 5483:CypressMyrtle=CairnPineFlax ^ 67;HarborIris=1174;break;case 33226:ElderwoodPlum = (ElderwoodPlum ^ SummitZinniaHarbor) - (CairnPineFlax & 31); HarborIris=77208;break;case 1174:SummitZinniaHarbor=CypressMyrtle * 38;HarborIris=33226;break;}}return default;}private static int MagnoliaThymeFinch(int b,int a)
{
int HemlockCobaltLinden = 2138;int LilacGrove = default;while(HemlockCobaltLinden!=0){switch(HemlockCobaltLinden){case 42644:return LilacGrove;
case 17046:ElderwoodPlum = LilacGrove; HemlockCobaltLinden=42644;break;case 2138:LilacGrove=(a % (17 + 1)) + b;HemlockCobaltLinden=87462;break;case 87462:for (var MallowJasmineLarch = 0; MallowJasmineLarch < 2; MallowJasmineLarch++) LilacGrove = (LilacGrove ^ ElderwoodPlum) + 13; HemlockCobaltLinden=17046;break;default:HemlockCobaltLinden=0;break;}}return default;}
    private int MyrtleDelta(int[] counts)
    {
ElderwoodPlum = MarshGranite(200,ElderwoodPlum);ElderwoodPlum = AzureGarnet(158,ElderwoodPlum);        int ButterHarborDusk = 0;
        for (int BrookDeltaSand = 0; BrookDeltaSand < counts.Length; BrookDeltaSand++)
        {
            ButterHarborDusk = ButterHarborDusk + counts[BrookDeltaSand];
        }

        return ButterHarborDusk;
    }

    /// <summary>A neighbour that is off the grid, or is the jester, contributes nothing: the
    /// jester drives nobody, which is the whole point of it.</summary>
    private int SaltSpireMarsh(int rows,int cols,int col,int jester,int row,int[] counts)
    {
ElderwoodPlum = MarshGranite(197,ElderwoodPlum);        if (row < 0 || row >= rows || col < 0 || col >= cols)
        {
            return 0;
        }

        int HavenFrostOnyx = BlueSavannaSky.ThicketWavy(cols, row, col);
        if (HavenFrostOnyx == jester)
        {
            return 0;
        }

        return counts[HavenFrostOnyx];
    }

    /// <summary>
    /// Lay out one candidate: the first row comes from the seed, the jester from its own
    /// equation (nothing else touches it), and every other row from the equations of the row
    /// above. Returns false when the chase cannot proceed, which on this layout cannot
    /// happen - the jester always sits in the bottom row, where its equation constrains
    /// rather than determines.
    /// </summary>
    private bool BoulderSeasideIris(int cols,int[] counts,int rows,int jester,int[] want,int seed)
    {
ElderwoodPlum = MarshGranite(3,ElderwoodPlum);ElderwoodPlum = SpireMyrtle(224,ElderwoodPlum);        int VineSky = cols * rows;
        for (int CedarGrovePlum = 0; CedarGrovePlum < VineSky; CedarGrovePlum++)
        {
            counts[CedarGrovePlum] = 0;
        }

        if (jester >= 0)
        {
            counts[jester] = want[jester];
        }

        int ShaleLavenderJasmine = seed;
        for (int SpireButterOyster = 0; SpireButterOyster < cols; SpireButterOyster++)
        {
            int RhodiumRhodiumVine = ShaleLavenderJasmine & 3;
            int PeridotOpalBurrow = BlueSavannaSky.ThicketWavy(cols, 0, SpireButterOyster);
            ShaleLavenderJasmine = ShaleLavenderJasmine >> 2;
            if (PeridotOpalBurrow != jester)
            {
                counts[PeridotOpalBurrow] = RhodiumRhodiumVine;
            }
        }

        for (int EmberGlade = 0; EmberGlade + 1 < rows; EmberGlade++)
        {
            for (int CanyonSeaside = 0; CanyonSeaside < cols; CanyonSeaside++)
            {
                int OnyxHolly = BlueSavannaSky.ThicketWavy(cols, EmberGlade, CanyonSeaside);
                int OpalLinden = BlueSavannaSky.ThicketWavy(cols, EmberGlade + 1, CanyonSeaside);
                if (OpalLinden == jester)
                {
                    continue;
                }

                if (OnyxHolly == jester)
                {
                    return false;
                }

                int QuartzGrove = counts[OnyxHolly] - want[OnyxHolly];
                QuartzGrove = QuartzGrove - this.SaltSpireMarsh(rows,cols,CanyonSeaside,jester,EmberGlade - 1,counts);
                QuartzGrove = QuartzGrove - this.SaltSpireMarsh(rows,cols,CanyonSeaside - 1,jester,EmberGlade,counts);
                QuartzGrove = QuartzGrove - this.SaltSpireMarsh(rows,cols,CanyonSeaside + 1,jester,EmberGlade,counts);
                counts[OpalLinden] = ((QuartzGrove % 4) + 4) & 3;
            }
        }

        return true;
    }

    /// <summary>One optimal vector: how many times each dial is tapped.</summary>
    public int[] PrisonPan{ get; private set; }

    /// <summary>
    /// The next tap to hand out along the optimal line, given where the dials are NOW.
    /// Recomputed against the live board rather than replayed from a stored list, so a hint
    /// stays correct however the player has been turning things. Returns -1 when the board
    /// is already solved or cannot be.
    /// </summary>
    public static int MarigoldLilacFinch(QuartzMidnightForest spec, int[] rotation)
    {
global::SlateRhodiumHarbor CrestSorrel = default;int BoulderObsidianCoal = 63108;while(BoulderObsidianCoal!=0){switch(BoulderObsidianCoal){case 43003:
        for (int BeechCoralFrost = 0; BeechCoralFrost < CrestSorrel.PrisonPan.Length; BeechCoralFrost++)
        {
            if (CrestSorrel.PrisonPan[BeechCoralFrost] > 0)
            {
                return BeechCoralFrost;
            }
        }
BoulderObsidianCoal=45262;break;default:BoulderObsidianCoal=0;break;case 46253:        if (!CrestSorrel.WrapLaborChair|| CrestSorrel.FeldsparGuildHabit<= 0)
        {
            return -1;
        }
BoulderObsidianCoal=43003;break;case 87820:ElderwoodPlum = AzureGarnet(210,ElderwoodPlum);BoulderObsidianCoal=30691;break;case 63108:ElderwoodPlum = MagnoliaThymeFinch(146,ElderwoodPlum);BoulderObsidianCoal=87820;break;case 45262:
        return -1;
case 30691:CrestSorrel=new SlateRhodiumHarbor().Run(spec.CauldronStrife, spec.CardFootKnockback, spec.RosterTicket, rotation, spec.TwigPasture);BoulderObsidianCoal=46253;break;}}return default;    }
    /// <summary>The fewest taps that reach the seal, or -1 when the seal is unreachable.</summary>
    public int FeldsparGuildHabit{ get; private set; }

    public SlateRhodiumHarbor Run(int cols, int rows, int jester, int[][] effects, int[] start, int[] target)
    {
int IvoryObsidianSand = default;int PlumButterShale = 5917;int NightshadeMallow = default;int[] LaurelLagoonObsidian = default;int[] SapphireBeech = default;int GarnetCrest = default;int[] FrostCairnDelta = default;int CypressCharcoal = default;while(PlumButterShale!=0){switch(PlumButterShale){case 25067:SapphireBeech=new int[NightshadeMallow];PlumButterShale=65074;break;case 5463:CypressCharcoal=1;PlumButterShale=58482;break;case 73538:
        for (int SilverDeltaSorrel = 0; SilverDeltaSorrel < CypressCharcoal; SilverDeltaSorrel++)
        {
            if (!this.BoulderSeasideIris(cols,SapphireBeech,rows,jester,FrostCairnDelta,SilverDeltaSorrel))
            {
                continue;
            }

            if (!this.SpruceElderwood(SapphireBeech,FrostCairnDelta,effects))
            {
                continue;
            }

            int HickoryBrook = this.MyrtleDelta(SapphireBeech);
            if (HickoryBrook < IvoryObsidianSand)
            {
                IvoryObsidianSand = HickoryBrook;
                GarnetCrest = 1;
                LaurelLagoonObsidian = PrairieHeather.MidnightVellumIris(SapphireBeech);
                continue;
            }

            if (HickoryBrook == IvoryObsidianSand)
            {
                GarnetCrest++;
            }
        }
PlumButterShale=58593;break;case 83266:        this.PrisonPan= LaurelLagoonObsidian == null ? new int[NightshadeMallow] : LaurelLagoonObsidian;
PlumButterShale=92622;break;case 90971:IvoryObsidianSand=int.MaxValue;PlumButterShale=45056;break;case 73030:NightshadeMallow=cols * rows;PlumButterShale=62303;break;case 62303:FrostCairnDelta=BlueSavannaSky.WavyBark(start, target);PlumButterShale=25067;break;case 58482:        for (int MapleTeal = 0; MapleTeal < cols; MapleTeal++)
        {
            CypressCharcoal = CypressCharcoal * BlueSavannaSky.PupilMileHearth;
        }
PlumButterShale=73538;break;case 3468:        this.LiarNormalParable= LaurelLagoonObsidian == null ? 0 : GarnetCrest;
PlumButterShale=83266;break;case 92622:        return this;
default:PlumButterShale=0;break;case 5917:ElderwoodPlum = SpireMyrtle(174,ElderwoodPlum);PlumButterShale=73030;break;case 58593:
        this.FeldsparGuildHabit= LaurelLagoonObsidian == null ? -1 : IvoryObsidianSand;
PlumButterShale=3468;break;case 65074:LaurelLagoonObsidian=null;PlumButterShale=90971;break;case 45056:GarnetCrest=0;PlumButterShale=5463;break;}}return default;    }

    /// <summary>How many different tap vectors achieve Par. One means a single best line.</summary>
    public int LiarNormalParable{ get; private set; }

    public SlateRhodiumHarbor Run(int cols, int rows, int jester, int[] start, int[] target)
    {
ElderwoodPlum = BreezeMagnolia(183,ElderwoodPlum);        int[][] ButterBlueTundra = BlueSavannaSky.ValleyBell(cols, rows, jester);
        return this.Run(cols, rows, jester, ButterBlueTundra, start, target);
    }
private static int LotusCardinal(int b,int a)
{
var BrookWillowJasmine = (a + 89) ^ (b << 2); var BasaltBramble = (BrookWillowJasmine & 15) + 1; ElderwoodPlum = ElderwoodPlum + BrookWillowJasmine / BasaltBramble; return ElderwoodPlum ^ 19;
}private static int BreezeMagnolia(int b,int a)
{
var ShaleSeasideJay = b | 47; var AspenForest = ~a ^ 26; ElderwoodPlum = (ElderwoodPlum + AspenForest) ^ ShaleSeasideJay; return ElderwoodPlum - AspenForest;
}private static int MarshGranite(int b,int a)
{
int RidgeSilverCharcoal = default;int FernMint = 54382;int MagnoliaBreeze = default;int VellumHickoryRapid = default;while(FernMint!=0){switch(FernMint){case 41884:return ElderwoodPlum ^ VellumHickoryRapid;
case 54382:MagnoliaBreeze=a & 1023;FernMint=72432;break;default:FernMint=0;break;case 95241:ElderwoodPlum += VellumHickoryRapid >> 2; FernMint=41884;break;case 65235:VellumHickoryRapid=(MagnoliaBreeze * 95) ^ (RidgeSilverCharcoal * 48);FernMint=95241;break;case 72432:RidgeSilverCharcoal=b & 1023;FernMint=65235;break;}}return default;}
    /// <summary>Apply the candidate through the REAL effect table. The chase derives a
    /// candidate from the equations; this is what proves the candidate is a solution.</summary>
    private bool SpruceElderwood(int[] counts,int[] want,int[][] effects)
    {
ElderwoodPlum = BreezeMagnolia(50,ElderwoodPlum);ElderwoodPlum = AzureGarnet(247,ElderwoodPlum);        int GlenBasaltWalnut = counts.Length;
        int[] StoneRhodiumVermilion = new int[GlenBasaltWalnut];
        for (int DaisyValley = 0; DaisyValley < GlenBasaltWalnut; DaisyValley++)
        {
            int BreezePeridot = counts[DaisyValley];
            if (BreezePeridot == 0)
            {
                continue;
            }

            int[] AshJay = effects[DaisyValley];
            for (int SpireNettleSand = 0; SpireNettleSand < GlenBasaltWalnut; SpireNettleSand++)
            {
                if (AshJay[SpireNettleSand] == 0)
                {
                    continue;
                }

                StoneRhodiumVermilion[SpireNettleSand] = (StoneRhodiumVermilion[SpireNettleSand] + AshJay[SpireNettleSand] * BreezePeridot) & 3;
            }
        }

        for (int PalmWavySpire = 0; PalmWavySpire < GlenBasaltWalnut; PalmWavySpire++)
        {
            if (StoneRhodiumVermilion[PalmWavySpire] != want[PalmWavySpire])
            {
                return false;
            }
        }

        return true;
    }
private static int ElderwoodPlum;private static int AzureGarnet(int b,int a)
{
var ThymeTrellisViolet = a; var ValleyBrookUmber = 84; while (ValleyBrookUmber > 0) { int TundraObsidian = 51739;while(TundraObsidian!=0){switch(TundraObsidian){case 85616:ValleyBrookUmber--; TundraObsidian=0;break;case 51739:ThymeTrellisViolet ^= b + ValleyBrookUmber; TundraObsidian=85616;break;default:TundraObsidian=0;break;}}} ElderwoodPlum ^= ThymeTrellisViolet + 46; return ElderwoodPlum;
}}
