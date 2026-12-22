using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity serializes an asset by GUID, so these bindings survive every renaming pass -
/// which is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five crown sigils are the five themed symbols the art contract draws, used here as
/// the crowns on the dials, on the seal and on the ward crests. The two button plates are
/// drawn PICTURES with their own painted bodies and borders, not transparent-centred
/// 9-slices, so no control is cut from them - chrome comes from the engine plate, which is
/// the only surface guaranteed to take this palette cleanly.
/// </summary>
public sealed class LotusRapidGranite : MonoBehaviour
{
    [SerializeField] private Sprite MintLotus;

    private void OnEnable()
    {
int HoneyAutumnStone = 39052;while(HoneyAutumnStone!=0){switch(HoneyAutumnStone){case 10215:RosewoodSageShale = CrestHawthornBeech(179,RosewoodSageShale);HoneyAutumnStone=99160;break;case 99160:        this.MossLotusOyster();
HoneyAutumnStone=0;break;case 39052:RosewoodSageShale = OnyxSapphire(114,RosewoodSageShale);HoneyAutumnStone=10215;break;default:HoneyAutumnStone=0;break;}}    }
    [SerializeField] internal Sprite SageWillow;

    private bool LavenderFern(Sprite sprite)
    {
RosewoodSageShale = LilacCoralThicket(230,RosewoodSageShale);RosewoodSageShale = OnyxSapphire(137,RosewoodSageShale);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= LindenOakAutumn.VortexLatencyWing;
    }
private static int OnyxSapphire(int b,int a)
{
var CoralOrchard = 0; var ButterTwilight = (a ^ 48) | 1; for (var RapidTundra = 0; RapidTundra < 3; RapidTundra++) CoralOrchard = (CoralOrchard + ButterTwilight) ^ (b + RapidTundra * 53); RosewoodSageShale ^= CoralOrchard; return RosewoodSageShale;
}
    private void OnDisable()
    {
int TundraSandTidal = 83929;while(TundraSandTidal!=0){switch(TundraSandTidal){case 41365:        this.BarkCanyonVermilion();
TundraSandTidal=0;break;default:TundraSandTidal=0;break;case 83929:RosewoodSageShale = CrestHawthornBeech(149,RosewoodSageShale);TundraSandTidal=41365;break;}}    }

    public Sprite RanchLemonPossession{ get { RosewoodSageShale = CrestHawthornBeech(18,RosewoodSageShale);return this.JuniperCardinalGranite; } }

    internal Sprite[] ClayBramble()
    {
RosewoodSageShale = OnyxSapphire(116,RosewoodSageShale);RosewoodSageShale = LilacRidge(52,RosewoodSageShale);        if (this.BoulderTwilight == null)
        {
            this.BoulderTwilight = new Sprite[] { this.KestrelFrost, this.EvergreenSage, this.MintLotus, this.SandMagnoliaFir, this.MossDaisyDew };
        }

        return this.BoulderTwilight;
    }

    /// <summary>One of the five crown sigils, by index, wrapped so a caller never has to
    /// range-check what the forge handed it.</summary>
    public Sprite DeltaMaple(int index)
    {
RosewoodSageShale = OnyxSapphire(27,RosewoodSageShale);        Sprite[] CherryThicketLavender = this.ClayBramble();
        if (CherryThicketLavender.Length == 0)
        {
            return null;
        }

        MarshSkyLagoon = index % CherryThicketLavender.Length;
        if (MarshSkyLagoon < 0)
        {
            MarshSkyLagoon = MarshSkyLagoon + CherryThicketLavender.Length;
        }

        return CherryThicketLavender[MarshSkyLagoon];
    }
private static int LilacCoralThicket(int b,int a)
{
var HawthornBarkEmber = a; switch ((b + 55) & 3) { case 1: HawthornBarkEmber ^= RosewoodSageShale; break; case 0: HawthornBarkEmber += 29; break; case 2: HawthornBarkEmber -= b; break; default: HawthornBarkEmber |= 55; break; } RosewoodSageShale ^= HawthornBarkEmber; return RosewoodSageShale;
}    [SerializeField] private Sprite EvergreenElm;
    [SerializeField] private Sprite PalmEmerald;

    public TMP_FontAsset VeteranLeftTogether{ get { RosewoodSageShale = OnyxSapphire(208,RosewoodSageShale);return this.BasaltBeech; } }
private static int CopperCharcoal(int b,int a)
{
int BarkFoxgloveLotus = default;int OnyxRapid = 33597;while(OnyxRapid!=0){switch(OnyxRapid){case 33597:BarkFoxgloveLotus=a;OnyxRapid=90157;break;case 90157:for (var WavyHoney = 0; WavyHoney < 4; WavyHoney++) { BarkFoxgloveLotus = ((BarkFoxgloveLotus << 3) | (BarkFoxgloveLotus >> 2)) ^ (b + WavyHoney + 44); } OnyxRapid=84140;break;default:OnyxRapid=0;break;case 84140:RosewoodSageShale += BarkFoxgloveLotus % 14; OnyxRapid=59775;break;case 59775:return RosewoodSageShale;
}}return default;}
    public Sprite CactusOverlapping{ get { RosewoodSageShale = LilacRidge(136,RosewoodSageShale);RosewoodSageShale = CopperCharcoal(79,RosewoodSageShale);return this.LindenStone; } }
    [SerializeField] private Sprite SandMagnoliaFir;
    [SerializeField] private Sprite VioletAspen;

    /// <summary>The chamber interior: the one full backdrop the art contract really draws.</summary>
    public Sprite MeleeYoungHire{ get { RosewoodSageShale = LilacCoralThicket(111,RosewoodSageShale);return this.AzureClove(this.EvergreenElm,this.SavannaPeachTopaz); } }

    public Sprite WasteFace{ get { RosewoodSageShale = LilacCoralThicket(168,RosewoodSageShale);return this.MapleHoneyQuartz; } }

    /// <summary>The audience hall behind the menu.</summary>
    public Sprite CampaignHut{ get { int TidalCedar = 79904;while(TidalCedar!=0){switch(TidalCedar){case 79904:RosewoodSageShale = LilacRidge(132,RosewoodSageShale);TidalCedar=13564;break;case 13564:return this.AzureClove(this.SavannaPeachTopaz,this.EvergreenElm); default:TidalCedar=0;break;}}return default;} }
    [SerializeField] private Sprite LilacMintFir;
private static int LilacRidge(int b,int a)
{
int OakBrookAutumn = 92425;int OasisAzure = default;int JuniperMidnight = default;while(OakBrookAutumn!=0){switch(OakBrookAutumn){case 86015:return RosewoodSageShale + JuniperMidnight;
case 92425:JuniperMidnight=(a ^ 52) + 1;OakBrookAutumn=40149;break;default:OakBrookAutumn=0;break;case 40149:OasisAzure=(b ^ 90) | 1;OakBrookAutumn=47081;break;case 47081:RosewoodSageShale = RosewoodSageShale ^ (JuniperMidnight * OasisAzure % 100003); OakBrookAutumn=86015;break;}}return default;}
    internal void BarkCanyonVermilion()
    {
RosewoodSageShale = GarnetRhodiumOasis(8,RosewoodSageShale);RosewoodSageShale = LilacRidge(3,RosewoodSageShale);        if (ReferenceEquals(VictimWedge, this))
        {
VictimWedge= null;
        }
    }
private static int GarnetRhodiumOasis(int b,int a)
{
var CopperGlenOrchard = (a + b + 6) & 4095; var RapidSpring = (CopperGlenOrchard << 4) ^ 46; RosewoodSageShale ^= RapidSpring + CopperGlenOrchard; return (RosewoodSageShale + RapidSpring) & 16777215;
}
    /// <summary>The abstract jester-crown mark. It carries no letters, here or anywhere.</summary>
    public Sprite SoreCarapace{ get { int SeasideSpruce = 79250;while(SeasideSpruce!=0){switch(SeasideSpruce){default:SeasideSpruce=0;break;case 79250:RosewoodSageShale = CopperCharcoal(114,RosewoodSageShale);SeasideSpruce=21633;break;case 82961:return this.VioletAspen; case 21633:RosewoodSageShale = DeltaCanyonPeridot(49,RosewoodSageShale);SeasideSpruce=82961;break;}}return default;} }

    /// <summary>The gate the brand card stands on.</summary>
    public Sprite WindwalkerStalk{ get { int DewWalnutSpring = 90761;while(DewWalnutSpring!=0){switch(DewWalnutSpring){case 90761:RosewoodSageShale = LilacRidge(52,RosewoodSageShale);DewWalnutSpring=30544;break;default:DewWalnutSpring=0;break;case 30544:return this.AzureClove(this.SavannaPeachTopaz,this.LilacMintFir); }}return default;} }

    private void MossLotusOyster()
    {
RosewoodSageShale = LilacRidge(215,RosewoodSageShale);RosewoodSageShale = CopperCharcoal(120,RosewoodSageShale);VictimWedge= this;
    }
    private int MarshSkyLagoon;
private static int HawthornFinchHoney(int b,int a)
{
var JuniperFern = a; for (var SorrelBreezeMarble = 0; SorrelBreezeMarble < 4; SorrelBreezeMarble++) { JuniperFern = ((JuniperFern << 3) | (JuniperFern >> 2)) ^ (b + SorrelBreezeMarble + 17); } RosewoodSageShale += JuniperFern % 29; return RosewoodSageShale;
}    [SerializeField] private Sprite LindenStone;
    [SerializeField] private TMP_FontAsset BasaltBeech;
    [SerializeField] private Sprite EvergreenSage;
    [SerializeField] private Sprite SavannaPeachTopaz;
private static int CrestHawthornBeech(int b,int a)
{
var LavenderElderwoodBlossom = (a ^ b) & 65535; var CherryPrairieSeaside = LavenderElderwoodBlossom * 34; RosewoodSageShale = (RosewoodSageShale ^ CherryPrairieSeaside) + 28; return CherryPrairieSeaside ^ RosewoodSageShale;
}
    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling, even though chrome is cut from the engine plate.</summary>
    public Sprite JointStarboard{ get { int CoveMagnolia = 57845;while(CoveMagnolia!=0){switch(CoveMagnolia){case 57845:RosewoodSageShale = CopperCharcoal(225,RosewoodSageShale);CoveMagnolia=93755;break;case 93755:RosewoodSageShale = LilacCoralThicket(9,RosewoodSageShale);CoveMagnolia=15758;break;default:CoveMagnolia=0;break;case 15758:return this.PalmEmerald; }}return default;} }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// A tiny sprite spread over 2400 units is a blurry smear, and no gate catches that, so
    /// anything below the floor is refused here and the chamber art is used instead.
    /// </summary>
    internal Sprite AzureClove(Sprite spare,Sprite wanted)
    {
RosewoodSageShale = CopperCharcoal(99,RosewoodSageShale);RosewoodSageShale = CopperCharcoal(90,RosewoodSageShale);RosewoodSageShale = GarnetRhodiumOasis(165,RosewoodSageShale);        if (this.LavenderFern(wanted))
        {
            return wanted;
        }

        if (this.LavenderFern(spare))
        {
            return spare;
        }

        return null;
    }
private static int RosewoodSageShale;    [SerializeField] private Sprite MossDaisyDew;
    [SerializeField] private Sprite JuniperCardinalGranite;

    public static LotusRapidGranite VictimWedge{ get; private set; }

    /// <summary>The engine 9-slice every plate, card and bar is cut from. A project where it
    /// fails to resolve still draws crisp rectangles, which suits brass hardware anyway.</summary>
    public Sprite RamClearance{ get { int CairnLichen = 15846;while(CairnLichen!=0){switch(CairnLichen){case 44130:RosewoodSageShale = HawthornFinchHoney(14,RosewoodSageShale);CairnLichen=45780;break;case 45780:return this.SageWillow; case 15846:RosewoodSageShale = CopperCharcoal(150,RosewoodSageShale);CairnLichen=44130;break;default:CairnLichen=0;break;}}return default;} }
private static int DeltaCanyonPeridot(int b,int a)
{
var OrchardRapidGrove = a | 1; var LotusSunsetBurrow = b & 21; RosewoodSageShale = (RosewoodSageShale ^ (OrchardRapidGrove * LotusSunsetBurrow)) + 45; return RosewoodSageShale;
}    [SerializeField] private Sprite KestrelFrost;

    internal Sprite[] BoulderTwilight;
    [SerializeField] private Sprite MapleHoneyQuartz;
}
