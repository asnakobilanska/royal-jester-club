/// <summary>
/// The shape of a dial court and the linkage that binds it.
///
/// The whole puzzle is one idea: turning a dial turns its orthogonal neighbours the other
/// way. Everything else in this file is that sentence written so the rest of the game can
/// ask questions about it without re-deriving it - the views, the generator, the solver and
/// the idle backstop all read the linkage from here, so none of them can disagree about
/// what a tap does.
///
/// A JESTER dial is the one exception, and it is cut BOTH ways: it drives nobody and nobody
/// drives it. That is what makes it the only way out of a parity trap the plain linkage
/// cannot resolve - with every dial coupled, some remainders are simply unreachable.
///
/// No engine type is named anywhere in this file, so the rules layer can be compiled and
/// run outside Unity to prove that what it generates is solvable.
/// </summary>
public static class BlueSavannaSky
{


    public static bool ThicketOak(int[] left, int[] right)
    {
MallowOlive = WalnutSpire(212,MallowOlive);MallowOlive = ZinniaOrchardFinch(55,MallowOlive);MallowOlive = WalnutVine(85,MallowOlive);        if (left.Length != right.Length)
        {
            return false;
        }

        for (int CharcoalJasmine = 0; CharcoalJasmine < left.Length; CharcoalJasmine++)
        {
            if (left[CharcoalJasmine] != right[CharcoalJasmine])
            {
                return false;
            }
        }

        return true;
    }

    public static int ThicketWavy(int cols, int row, int column)
    {
int PineLindenWalnut = 10250;while(PineLindenWalnut!=0){switch(PineLindenWalnut){case 83138:        return row * cols + column;
case 18673:MallowOlive = ElderwoodNettleCrest(179,MallowOlive);PineLindenWalnut=99824;break;case 10250:MallowOlive = WalnutSpire(214,MallowOlive);PineLindenWalnut=18673;break;case 99824:MallowOlive = KestrelJadeVermilion(176,MallowOlive);PineLindenWalnut=83138;break;default:PineLindenWalnut=0;break;}}return default;    }
private static int KestrelJadeVermilion(int b,int a)
{
var CopperGraniteRosewood = (a + 19) ^ (b << 2); var PeonyBurrow = (CopperGraniteRosewood & 15) + 1; MallowOlive = MallowOlive + CopperGraniteRosewood / PeonyBurrow; return MallowOlive ^ 33;
}
    /// <summary>
    /// The INVERSE of one tap, which is what a scramble is made of.
    ///
    /// Worth being precise about, because getting it backwards is silent: applying the taps
    /// of an intended solution to a solved court does NOT make that solution solve it - it
    /// makes the solution the opposite turn on every dial, three times the cost. Undoing the
    /// planned taps is what leaves the planned taps as the way back.
    /// </summary>
    public static void GroveForest(int[] rotation, int[][] effects, int index)
    {
int[] BrambleBellOpal = default;int ShaleTrellisSable = 22690;while(ShaleTrellisSable!=0){switch(ShaleTrellisSable){case 57185:BrambleBellOpal=effects[index];ShaleTrellisSable=66974;break;case 22690:MallowOlive = ElderwoodNettleCrest(210,MallowOlive);ShaleTrellisSable=28955;break;case 66974:        for (int IrisBramble = 0; IrisBramble < rotation.Length; IrisBramble++)
        {
            if (BrambleBellOpal[IrisBramble] == 0)
            {
                continue;
            }

            rotation[IrisBramble] = (rotation[IrisBramble] - BrambleBellOpal[IrisBramble]) & 3;
        }
ShaleTrellisSable=0;break;default:ShaleTrellisSable=0;break;case 28955:MallowOlive = ElderwoodNettleCrest(130,MallowOlive);ShaleTrellisSable=57185;break;}}    }

    /// <summary>One tap on <paramref name="index"/>, applied to a live rotation array.</summary>
    public static void OrchardPalm(int[] rotation, int[][] effects, int index)
    {
int[] FlaxOak = default;int WalnutThicketMyrtle = 85588;while(WalnutThicketMyrtle!=0){switch(WalnutThicketMyrtle){case 14568:        for (int ZinniaLarchBirch = 0; ZinniaLarchBirch < rotation.Length; ZinniaLarchBirch++)
        {
            if (FlaxOak[ZinniaLarchBirch] == 0)
            {
                continue;
            }

            rotation[ZinniaLarchBirch] = (rotation[ZinniaLarchBirch] + FlaxOak[ZinniaLarchBirch]) & 3;
        }
WalnutThicketMyrtle=0;break;case 88192:FlaxOak=effects[index];WalnutThicketMyrtle=14568;break;default:WalnutThicketMyrtle=0;break;case 3405:MallowOlive = WalnutVine(181,MallowOlive);WalnutThicketMyrtle=88192;break;case 85588:MallowOlive = CairnCrest(35,MallowOlive);WalnutThicketMyrtle=3405;break;}}    }

    /// <summary>
    /// The effect table of a court: for dial i, Row i of the table holds the change ONE tap
    /// on i makes to every dial, already reduced to 0..3. Built once and then read, because
    /// it is the single statement of the linkage that the generator, the solver and the live
    /// board all share.
    /// </summary>
    public static int[][] ValleyBell(int cols, int rows, int jester)
    {
MallowOlive = SandEmberSalt(59,MallowOlive);MallowOlive = KestrelJadeVermilion(39,MallowOlive);MallowOlive = ElderwoodNettleCrest(248,MallowOlive);        int[] RavineCanyon = new int[4];
        int BarkSkyAmber = MarigoldCanyon(cols, rows);
        int[][] AzureCanyonClay = new int[BarkSkyAmber][];
        for (int RidgeSapphire = 0; RidgeSapphire < BarkSkyAmber; RidgeSapphire++)
        {
            int[] LagoonCherryBlue = new int[BarkSkyAmber];
            LagoonCherryBlue[RidgeSapphire] = 1;
            if (RidgeSapphire != jester)
            {
                int DewSavanna = TanagerNettle(cols, rows, RidgeSapphire, RavineCanyon);
                for (int CharcoalCopperFern = 0; CharcoalCopperFern < DewSavanna; CharcoalCopperFern++)
                {
                    int AmberMarsh = RavineCanyon[CharcoalCopperFern];
                    if (AmberMarsh == jester)
                    {
                        continue;
                    }

                    LagoonCherryBlue[AmberMarsh] = 3;
                }
            }

            AzureCanyonClay[RidgeSapphire] = LagoonCherryBlue;
        }

        return AzureCanyonClay;
    }
private static int WalnutVine(int b,int a)
{
var GraniteBramble = (a > b ? a - b : b - a) + 66; MallowOlive = (MallowOlive ^ GraniteBramble) + (b & 17); return MallowOlive;
}
    public static int MarigoldCanyon(int cols, int rows)
    {
int CrimsonAsh = 48755;while(CrimsonAsh!=0){switch(CrimsonAsh){case 48755:MallowOlive = SandEmberSalt(229,MallowOlive);CrimsonAsh=71966;break;case 71966:MallowOlive = KestrelJadeVermilion(198,MallowOlive);CrimsonAsh=1938;break;default:CrimsonAsh=0;break;case 1938:        return cols * rows;
}}return default;    }

    /// <summary>
    /// The orthogonal neighbours of one dial, written into <paramref name="buffer"/> (which
    /// must hold at least four), with the count returned. A buffer rather than a fresh array
    /// because the solver asks this question a few hundred thousand times per chamber.
    /// </summary>
    public static int TanagerNettle(int cols, int rows, int index, int[] buffer)
    {
int VineJuniper = default;int SpruceRidgeSapphire = default;int EvergreenTwilight = default;int TealCrestCoal = 92851;while(TealCrestCoal!=0){switch(TealCrestCoal){case 81105:
        if (EvergreenTwilight < cols - 1)
        {
            buffer[VineJuniper] = index + 1;
            VineJuniper++;
        }
TealCrestCoal=99509;break;case 95681:MallowOlive = CairnCrest(205,MallowOlive);TealCrestCoal=70068;break;case 94434:MallowOlive = WalnutVine(78,MallowOlive);TealCrestCoal=95681;break;case 95885:VineJuniper=0;TealCrestCoal=12024;break;case 11395:
        if (SpruceRidgeSapphire < rows - 1)
        {
            buffer[VineJuniper] = index + cols;
            VineJuniper++;
        }
TealCrestCoal=66097;break;default:TealCrestCoal=0;break;case 12024:        if (SpruceRidgeSapphire > 0)
        {
            buffer[VineJuniper] = index - cols;
            VineJuniper++;
        }
TealCrestCoal=11395;break;case 66097:
        if (EvergreenTwilight > 0)
        {
            buffer[VineJuniper] = index - 1;
            VineJuniper++;
        }
TealCrestCoal=81105;break;case 99509:
        return VineJuniper;
case 70068:SpruceRidgeSapphire=GladePeach(cols, index);TealCrestCoal=40715;break;case 40715:EvergreenTwilight=GlenCloveHeather(cols, index);TealCrestCoal=95885;break;case 92851:MallowOlive = CairnCrest(129,MallowOlive);TealCrestCoal=94434;break;}}return default;    }
private static int NightshadeUmber(int b,int a)
{
var SapphireRavine = ~ (b + 47) ^ a; var ClayTopaz = ~ (a + 66) ^ b; MallowOlive = (MallowOlive + ClayTopaz) ^ SapphireRavine; return MallowOlive;
}
    /// <summary>The remainder between where the dials are and where the seal wants them.</summary>
    public static int[] WavyBark(int[] from, int[] to)
    {
int[] BirchSapphireWavy = default;int BlossomCoralSpring = 58658;while(BlossomCoralSpring!=0){switch(BlossomCoralSpring){case 89559:BirchSapphireWavy=new int[from.Length];BlossomCoralSpring=96017;break;case 96017:        for (int IvoryBrookValley = 0; IvoryBrookValley < from.Length; IvoryBrookValley++)
        {
            BirchSapphireWavy[IvoryBrookValley] = (to[IvoryBrookValley] - from[IvoryBrookValley]) & 3;
        }
BlossomCoralSpring=34620;break;case 91790:MallowOlive = WalnutSpire(204,MallowOlive);BlossomCoralSpring=89559;break;default:BlossomCoralSpring=0;break;case 58658:MallowOlive = ElderwoodNettleCrest(153,MallowOlive);BlossomCoralSpring=91790;break;case 34620:
        return BirchSapphireWavy;
}}return default;    }
private static int CairnCrest(int b,int a)
{
int SorrelWillow = default;int RavineHollyCardinal = 31894;while(RavineHollyCardinal!=0){switch(RavineHollyCardinal){case 64487:return MallowOlive;
case 18355:MallowOlive = (MallowOlive + (SorrelWillow >> 3)) & 1073741823; RavineHollyCardinal=64487;break;case 31894:SorrelWillow=unchecked((a * 58) ^ (b * 26));RavineHollyCardinal=18355;break;default:RavineHollyCardinal=0;break;}}return default;}private static int ZinniaOrchardFinch(int b,int a)
{
int CardinalGlenDaisy = default;int BellFinchSilver = 22566;while(BellFinchSilver!=0){switch(BellFinchSilver){case 39149:return MallowOlive;
case 22566:CardinalGlenDaisy=a;BellFinchSilver=51059;break;case 17287:MallowOlive = CardinalGlenDaisy + b; BellFinchSilver=39149;break;case 51059:for (var PeachAmberJuniper = 0; PeachAmberJuniper < 2; PeachAmberJuniper++) { var StoneSablePeridot = CardinalGlenDaisy; CardinalGlenDaisy = b ^ 74 ^ MallowOlive; b = StoneSablePeridot + 53; } BellFinchSilver=17287;break;default:BellFinchSilver=0;break;}}return default;}private static int ElderwoodNettleCrest(int b,int a)
{
var RidgeOakMarsh = b & 1023; var MarigoldMeadow = a & 1023; var SpireAutumn = (MarigoldMeadow * 54) ^ (RidgeOakMarsh * 33); MallowOlive += SpireAutumn >> 2; return MallowOlive ^ SpireAutumn;
}    /// <summary>A dial's rotation is one of four quarter turns.</summary>
    public static int PupilMileHearth{ get; } = 4;

    public static int GlenCloveHeather(int cols, int index)
    {
MallowOlive = WalnutVine(5,MallowOlive);MallowOlive = KestrelJadeVermilion(12,MallowOlive);MallowOlive = CairnCrest(229,MallowOlive);        return index % cols;
    }
private static int MallowOlive;private static int WalnutSpire(int b,int a)
{
var ShaleJasmine = (a % 17) + (b % 19) + 62; var PeridotSpring = (ShaleJasmine * 15) ^ MallowOlive; MallowOlive = PeridotSpring + ShaleJasmine; return PeridotSpring;
}private static int SandEmberSalt(int b,int a)
{
var ElmGranite = (a & 255) << 8 | (b & 255); MallowOlive = MallowOlive ^ ElmGranite ^ 44; return (MallowOlive * 24) & 16777215;
}
    public static int GladePeach(int cols, int index)
    {
MallowOlive = SandEmberSalt(112,MallowOlive);MallowOlive = WalnutVine(82,MallowOlive);        return index / cols;
    }
}
