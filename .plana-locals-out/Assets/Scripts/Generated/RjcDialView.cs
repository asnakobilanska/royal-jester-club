using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// One brass dial: the plate, the crown engraved on it, the rim that lights when the crown
/// finally sits as the seal asks, and - on a jester dial - the crimson bell notch that says
/// this one turns alone.
///
/// The CROWN is what rotates, not the plate, because the plate is a disc and a turning disc
/// shows nothing. A quarter turn clockwise is minus ninety degrees around Z, so the stored
/// rotation count maps straight onto an angle and the two can never drift apart.
///
/// It is a plain class rather than a component on purpose. The chamber owns its dials
/// directly, and a reference held in a field is one that no renaming pass can orphan.
/// </summary>
public sealed class ExpertGrand
{

    public RectTransform ColumnOxygenIntermission{ get; private set; }
    private RectTransform GroveSilverSable;
    private float NightshadeCoalTeal;

    /// <summary>Turn the SHORT way round. Without this a dial going from three quarters back
    /// to none would spin three quarters backwards, which reads as a different move than the
    /// one the player made.</summary>
    private float NearestAngle(int rotation,float from)
    {
float SlateBirchAspen = default;int BellCloveOrchard = 58669;while(BellCloveOrchard!=0){switch(BellCloveOrchard){case 35277:
        return SlateBirchAspen;
case 28577:        while (SlateBirchAspen - from > 180f)
        {
            SlateBirchAspen = SlateBirchAspen - 360f;
        }
BellCloveOrchard=54222;break;default:BellCloveOrchard=0;break;case 9472:SlateBirchAspen=-90f * rotation;BellCloveOrchard=28577;break;case 54222:
        while (from - SlateBirchAspen > 180f)
        {
            SlateBirchAspen = SlateBirchAspen + 360f;
        }
BellCloveOrchard=35277;break;case 58669:CherryLilacFir = MapleVerde(216,CherryLilacFir);BellCloveOrchard=9472;break;}}return default;    }
    private Color AutumnFir;

    /// <summary>No chevron: nothing is being held.</summary>
    public static int PolyHungerAround{ get; } = 0;

    /// <summary>The turn itself, which is the one animation a player reads a rule from:
    /// three crowns moving at once IS the linkage, made visible.</summary>
    public System.Collections.IEnumerator Turn(int rotation, float seconds)
    {
CherryLilacFir = MapleVerde(135,CherryLilacFir);CherryLilacFir = LarchFerricIvory(132,CherryLilacFir);        float BoulderEmerald = this.DeltaEmeraldIvy;
        float SandBasaltElderwood = this.NearestAngle(rotation,BoulderEmerald);
        this.DeltaEmeraldIvy = -90f * rotation;
        yield return PainFjord.Spin(this.BoulderSummit, BoulderEmerald, SandBasaltElderwood, seconds);
        PainFjord.SetAngle(this.BoulderSummit, this.DeltaEmeraldIvy);
    }

    public ExpertGrand Init(RectTransform parent, int index, float centreX, float centreY, float size, int sigil, bool jester)
    {
CherryLilacFir = AmberJade(220,CherryLilacFir);CherryLilacFir = VerdeMesaBirch(101,CherryLilacFir);CherryLilacFir = MapleVerde(250,CherryLilacFir);        DealerLikelyGravitywell SandSaltMidnight = DealerLikelyGravitywell.VictimWedge;
        Sprite SpruceJade = SandSaltMidnight == null ? null : SandSaltMidnight.RamClearance;
        this.BesideWarning= index;

        RectTransform SaltOakOyster = PainFjord.At(parent, global::RolequeueLump.DcxP(new byte[]{193, 207, 11, 135}) + index.ToString(), centreX, centreY, size, size);
        this.ColumnOxygenIntermission= SaltOakOyster;

        RectTransform CopperMarigoldFern = PainFjord.Local(SaltOakOyster, global::RolequeueLump.DcxP(new byte[]{215, 207, 7}), 0f, 0f, size * LarchOrchardJuniper, size * LarchOrchardJuniper);
        this.SlateBoulderPeach = PainFjord.Plate(CopperMarigoldFern, SpruceJade, BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, 0f), size * LarchOrchardJuniper * 0.5f);

        this.SageWillow = PainFjord.Plate(SaltOakOyster, SpruceJade, BoarhideSerpent.GazetteerSpiderGenuine, size * 0.5f);

        RectTransform LindenOrchard = PainFjord.Local(SaltOakOyster, global::RolequeueLump.DcxP(new byte[]{195, 199, 9, 142}), 0f, 0f, size * 0.86f, size * 0.86f);
        PainFjord.Plate(LindenOrchard, SpruceJade, BoarhideSerpent.HumerusTenet, size * 0.43f);

        NightshadeCoalTeal = size * MantleLadySchedule.TransferThreat;
        this.BoulderSummit = PainFjord.Local(SaltOakOyster, global::RolequeueLump.DcxP(new byte[]{198, 212, 5, 156, 151}), 0f, 0f, NightshadeCoalTeal, NightshadeCoalTeal);
        PainFjord.Picture(this.BoulderSummit, SandSaltMidnight == null ? null : SandSaltMidnight.Crown(sigil), BoarhideSerpent.RansomnoteRailRemote);

        if (jester)
        {
            RectTransform SeasideGlen = PainFjord.Local(SaltOakOyster, global::RolequeueLump.DcxP(new byte[]{199, 195, 6, 135}), 0f, size * 0.37f, size * CloverTanagerSavanna, size * CloverTanagerSavanna * 0.52f);
            PainFjord.Plate(SeasideGlen, SpruceJade, BoarhideSerpent.PaceSunflowerMire, size * CloverTanagerSavanna * 0.26f);
        }

        // Two chevrons, both centred on this dial: one is shown when the dial is the one
        // being held, the other when it is a neighbour about to be turned the other way.
        // Putting them on the dial they describe is what makes the linkage legible - a
        // chevron floating between two plates belongs to neither.
        AutumnFir = BoarhideSerpent.WithAlpha(BoarhideSerpent.MaizePrey, 0.95f);
        this.SpringDusk = SaltSomehow._lkm_TurnGhost(0f,size * 0.5f,SaltOakOyster,AutumnFir,true,0f,global::RolequeueLump.DcxP(new byte[]{194, 206, 5, 152, 141, 48, 153, 105, 122, 103, 16, 191}));
        this.GroveSilverSable = SaltSomehow._lkm_TurnGhost(0f,size * 0.5f,SaltOakOyster,AutumnFir,false,0f,global::RolequeueLump.DcxP(new byte[]{194, 206, 5, 152, 141, 52, 151, 120, 102}));
        this.ShowGhost(PolyHungerAround);
        return this;
    }
    private Image SageWillow;
    private const float LarchOrchardJuniper = 1.16f;
private static int LarchFerricIvory(int b,int a)
{
var TwilightMagnoliaTeal = b; for (var IvyCoal = 0; IvyCoal < 5; IvyCoal++) TwilightMagnoliaTeal = (TwilightMagnoliaTeal + a + 53) ^ (IvyCoal * 35); CherryLilacFir ^= TwilightMagnoliaTeal >> 1; return CherryLilacFir + (TwilightMagnoliaTeal & 8191);
}
    private RectTransform BoulderSummit;
private static int LagoonMoss(int b,int a)
{
var DewBramble = b == 0 ? a + 81 : a % b; CherryLilacFir ^= DewBramble + 37; return CherryLilacFir + DewBramble;
}    private const float CloverTanagerSavanna = 0.3f;

    /// <summary>A matched dial gets a gilt rim and a warmer face, so the seal can be read off
    /// the court without comparing angles by eye.</summary>
    public void SetMatched(bool matched)
    {
CherryLilacFir = LagoonMoss(42,CherryLilacFir);        if (this.SlateBoulderPeach != null)
        {
            this.SlateBoulderPeach.color = BoarhideSerpent.WithAlpha(BoarhideSerpent.FamiliarDryad, matched ? 0.9f : 0f);
        }

        if (this.SageWillow != null)
        {
            this.SageWillow.color = matched ? BoarhideSerpent.RustHorizonCraft: BoarhideSerpent.GazetteerSpiderGenuine;
        }
    }
private static int VerdeMesaBirch(int b,int a)
{
var HavenForest = ~a ^ 84; var ForestWalnut = b | 11; CherryLilacFir = (CherryLilacFir + HavenForest) ^ ForestWalnut; return CherryLilacFir - HavenForest;
}    private float DeltaEmeraldIvy;
private static int AmberJade(int b,int a)
{
int VermilionElderwoodJuniper = default;int BrambleDewJasmine = 47161;while(BrambleDewJasmine!=0){switch(BrambleDewJasmine){case 72157:CherryLilacFir = VermilionElderwoodJuniper; BrambleDewJasmine=48343;break;default:BrambleDewJasmine=0;break;case 71985:for (var OakCherrySky = 0; OakCherrySky < 3; OakCherrySky++) VermilionElderwoodJuniper = (VermilionElderwoodJuniper * 59) ^ CherryLilacFir; BrambleDewJasmine=72157;break;case 48343:return VermilionElderwoodJuniper;
case 47161:VermilionElderwoodJuniper=a ^ (b * 5);BrambleDewJasmine=71985;break;}}return default;}
    /// <summary>The chevron shown under a held finger when the linkage preview is on. It
    /// says which way THIS dial is about to go; it changes nothing by itself.</summary>
    public void ShowGhost(int mode)
    {
CherryLilacFir = FableSlateCoral(195,CherryLilacFir);CherryLilacFir = DeltaEmber(60,CherryLilacFir);        this.Toggle(mode == LinesMireHag,this.SpringDusk);
        this.Toggle(mode == HenceTheaterChief,this.GroveSilverSable);
    }
private static int MapleVerde(int b,int a)
{
var BoulderThymeLilac = (a << 1) ^ b; CherryLilacFir += BoulderThymeLilac * 29; if ((BoulderThymeLilac & 1) == 0) CherryLilacFir ^= 17; else CherryLilacFir -= a; return CherryLilacFir;
}    private Image SlateBoulderPeach;

    public int BesideWarning{ get; private set; }
private static int FableSlateCoral(int b,int a)
{
int IvyCherryVine = default;int BurrowSavannaFlax = 5751;int JayBasaltMarble = default;while(BurrowSavannaFlax!=0){switch(BurrowSavannaFlax){case 77844:JayBasaltMarble=(IvyCherryVine & 15) + 1;BurrowSavannaFlax=10490;break;case 5751:IvyCherryVine=(a + 3) ^ (b << 2);BurrowSavannaFlax=77844;break;default:BurrowSavannaFlax=0;break;case 10490:CherryLilacFir = CherryLilacFir + IvyCherryVine / JayBasaltMarble; BurrowSavannaFlax=19252;break;case 19252:return CherryLilacFir ^ 25;
}}return default;}private static int CherryLilacFir;
    /// <summary>Place the crown at a rotation with no animation: how a board opens.</summary>
    public void SetRotation(int rotation)
    {
CherryLilacFir = DeltaEmber(172,CherryLilacFir);CherryLilacFir = LagoonMoss(25,CherryLilacFir);CherryLilacFir = LarchFerricIvory(233,CherryLilacFir);        this.DeltaEmeraldIvy = -90f * rotation;
        PainFjord.SetAngle(this.BoulderSummit, this.DeltaEmeraldIvy);
    }
private static int DeltaEmber(int b,int a)
{
var TopazHolly = a; switch ((a ^ b ^ 13) & 3) { default: CherryLilacFir -= TopazHolly | 13; break; case 0: CherryLilacFir += TopazHolly + 11; break; case 1: CherryLilacFir ^= TopazHolly * 11; break; } return CherryLilacFir ^ TopazHolly;
}
    /// <summary>This dial is a neighbour of the held one - it will turn left.</summary>
    public static int HenceTheaterChief{ get; } = 2;

    /// <summary>This dial is the one under the finger - it will turn right.</summary>
    public static int LinesMireHag{ get; } = 1;

    private void Toggle(bool on,RectTransform rect)
    {
int AshMint = 4796;while(AshMint!=0){switch(AshMint){default:AshMint=0;break;case 6902:        if (rect == null)
        {
            return;
        }
AshMint=22826;break;case 4796:CherryLilacFir = VerdeMesaBirch(228,CherryLilacFir);AshMint=6902;break;case 22826:
        if (rect.gameObject.activeSelf != on)
        {
            rect.gameObject.SetActive(on);
        }
AshMint=0;break;}}    }
    private RectTransform SpringDusk;
}
