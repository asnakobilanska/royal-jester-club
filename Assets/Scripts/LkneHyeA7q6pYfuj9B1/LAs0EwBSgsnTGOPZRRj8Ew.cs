/// <summary>
/// One sealed chamber, fully described and never changed again: the court's shape, which
/// crown sits on which dial, where every crown must end up, which wards guard the door and
/// in what order they must be struck, plus the proven par and the move budget it buys.
///
/// It is built by the forge and read by everything else. Keeping it immutable after Init is
/// what lets the result card, the ledger and the idle backstop all speak about the SAME
/// chamber the player is looking at, without any of them being able to shift it.
/// </summary>
public sealed class QuartzMidnightForest
{

    /// <summary>True when the forge fell back to the written court instead of a drawn one.</summary>
    public bool FrigateFlakeGrace{ get; private set; }
private static int SeasideEmerald(int b,int a)
{
int JayOnyxPine = default;int SageMarigold = 43512;while(SageMarigold!=0){switch(SageMarigold){case 89204:IvyCopperValley = JayOnyxPine; SageMarigold=78897;break;case 9022:if ((b & 13) != 0) JayOnyxPine = (JayOnyxPine + 11) ^ IvyCopperValley; else JayOnyxPine = (JayOnyxPine - 11) ^ b; SageMarigold=89204;break;default:SageMarigold=0;break;case 43512:JayOnyxPine=a;SageMarigold=9022;break;case 78897:return JayOnyxPine + 13;
}}return default;}
    /// <summary>The rotation every dial starts at.</summary>
    public int[] OnlineThruster{ get; private set; }

    /// <summary>Par plus this chamber's slack. Spending the last one raises the lose card.</summary>
    public int TerribleImply{ get; private set; }
private static int HoneyEmeraldSky(int b,int a)
{
int SpringSpruceOasis = 53224;int PeridotHarborIvy = default;int WavySpruce = default;while(SpringSpruceOasis!=0){switch(SpringSpruceOasis){default:SpringSpruceOasis=0;break;case 12358:IvyCopperValley += WavySpruce & 65535; SpringSpruceOasis=21825;break;case 53224:PeridotHarborIvy=(a + 72) ^ (b - 16);SpringSpruceOasis=41176;break;case 21825:return IvyCopperValley ^ PeridotHarborIvy;
case 41176:WavySpruce=(PeridotHarborIvy << 2) ^ (PeridotHarborIvy >> 1);SpringSpruceOasis=12358;break;}}return default;}
    public int CauldronStrife{ get; private set; }

    /// <summary>The fewest taps that open the seal, proven by a complete sweep.</summary>
    public int LastNarrative{ get; private set; }

    /// <summary>The dial that stands outside the linkage, or -1 when the court has none.</summary>
    public int RosterTicket{ get; private set; }

    /// <summary>The door crests in the order they must be struck. Entry k is a door index.</summary>
    public int[] TermGorgeFixture{ get; private set; }
private static int CairnDawnStone(int b,int a)
{
var MarshJayBell = unchecked(a * a + b * 58); var ElderwoodBeechTanager = unchecked(MarshJayBell ^ (MarshJayBell >> 4) ^ 26); IvyCopperValley = IvyCopperValley + ElderwoodBeechTanager; return IvyCopperValley;
}
    public int CardFootKnockback{ get; private set; }

    /// <summary>Crowns earned for opening the seal in this many moves: 3 at or under par.</summary>
    public int ElderwoodFinch(int movesUsed)
    {
IvyCopperValley = CairnDawnStone(219,IvyCopperValley);IvyCopperValley = HoneyEmeraldSky(112,IvyCopperValley);IvyCopperValley = CairnDawnStone(57,IvyCopperValley);        if (movesUsed <= this.LastNarrative)
        {
            return 3;
        }

        if (movesUsed <= this.LastNarrative+ 2)
        {
            return 2;
        }

        return 1;
    }

    public int PerimeterPortalstone    {
        get { IvyCopperValley = CairnDawnStone(83,IvyCopperValley);return this.CauldronStrife* this.CardFootKnockback; }
    }

    /// <summary>Which crown sigil is engraved on each dial, 0..4.</summary>
    public int[] CoinFlankDuring{ get; private set; }

    /// <summary>The key strip dims itself from this chamber on, and RECALL earns its place.</summary>
    public bool PlayoffWhisperTiara    {
        get { IvyCopperValley = SeasideEmerald(87,IvyCopperValley);IvyCopperValley = SeasideEmerald(3,IvyCopperValley);return this.FlanksBastardswordGrocery>= LindenOakAutumn.HazardLikePrompt; }
    }

    public int StakeHeldSaucer    {
        get { IvyCopperValley = HoneyEmeraldSky(53,IvyCopperValley);return this.PeaceDoughLegal.Length; }
    }

    /// <summary>The rotation the seal plate demands of every dial.</summary>
    public int[] TwigPasture{ get; private set; }
    public int FlanksBastardswordGrocery{ get; private set; }

    /// <summary>The sigil on each ward crest, left to right along the door.</summary>
    public int[] PeaceDoughLegal{ get; private set; }

    public QuartzMidnightForest Init(int chamber, int cols, int rows, int jester,
                               int[] start, int[] target, int[] sigil,
                               int[] wardSigil, int[] wardOrder,
                               int par, int budget, bool written)
    {
IvyCopperValley = CairnDawnStone(59,IvyCopperValley);IvyCopperValley = CairnDawnStone(75,IvyCopperValley);        this.FlanksBastardswordGrocery= chamber;
        this.CauldronStrife= cols;
        this.CardFootKnockback= rows;
        this.RosterTicket= jester;
        this.OnlineThruster= start;
        this.TwigPasture= target;
        this.CoinFlankDuring= sigil;
        this.PeaceDoughLegal= wardSigil;
        this.TermGorgeFixture= wardOrder;
        this.LastNarrative= par;
        this.TerribleImply= budget;
        this.FrigateFlakeGrace= written;
        return this;
    }
private static int IvyCopperValley;private static int QuartzBirch(int b,int a)
{
int CypressMallowSpring = 16539;int TundraCobalt = default;while(CypressMallowSpring!=0){switch(CypressMallowSpring){case 17367:IvyCopperValley = TundraCobalt; CypressMallowSpring=35523;break;case 17363:if ((b & 65) != 0) TundraCobalt = (TundraCobalt + 58) ^ IvyCopperValley; else TundraCobalt = (TundraCobalt - 58) ^ b; CypressMallowSpring=17367;break;case 35523:return TundraCobalt + 65;
case 16539:TundraCobalt=a;CypressMallowSpring=17363;break;default:CypressMallowSpring=0;break;}}return default;}
    public int[][] ValleyBell()
    {
int SlateOlive = 62593;while(SlateOlive!=0){switch(SlateOlive){case 62853:        return BlueSavannaSky.ValleyBell(this.CauldronStrife, this.CardFootKnockback, this.RosterTicket);
default:SlateOlive=0;break;case 41780:IvyCopperValley = SeasideEmerald(18,IvyCopperValley);SlateOlive=62853;break;case 62593:IvyCopperValley = QuartzBirch(53,IvyCopperValley);SlateOlive=41780;break;}}return default;    }
}
