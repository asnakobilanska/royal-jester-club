using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The seal plate above the door: a miniature of the court with every crown drawn at the
/// angle the chamber demands, and a pip under each one that lights when the real dial below
/// finally matches.
///
/// It is the whole puzzle statement, so it is laid out in the SAME grid shape as the court -
/// a target pattern in a different arrangement from the board would be a riddle about the
/// picture rather than about the dials.
/// </summary>
public sealed class RestoreEraCity
{
    private int SavannaFrost;
private static int FlintKelp(int b,int a)
{
var BirchSummitCypress = a; var ButterFlax = 56 + (b & 7); while (ButterFlax > 47) { BirchSummitCypress = (BirchSummitCypress << 1) ^ b; ButterFlax -= 3; } BarkGraniteLavender += BirchSummitCypress; return BarkGraniteLavender ^ ButterFlax;
}private static int BriarYarnLumen(int b,int a)
{
var TopazPineMeadow = a; switch ((b + 55) & 3) { case 0: TopazPineMeadow += 9; break; case 2: TopazPineMeadow -= b; break; case 1: TopazPineMeadow ^= BarkGraniteLavender; break; default: TopazPineMeadow |= 55; break; } BarkGraniteLavender ^= TopazPineMeadow; return BarkGraniteLavender;
}    private float DewAspen;
    private RectTransform[] BoulderTwilight;

    private Image[] IrisUmber;
    private const float ValleyCypress = 0.42f;

    public RestoreEraCity Init(RectTransform parent, MidnightHandleShader spec, float centreY)
    {
BarkGraniteLavender = ThornRiver(128,BarkGraniteLavender);BarkGraniteLavender = FlintKelp(154,BarkGraniteLavender);BarkGraniteLavender = BriarYarnLumen(53,BarkGraniteLavender);        RectTransform EvergreenBreeze = PainFjord.At(parent, global::RolequeueLump.DcxP(new byte[]{214, 195, 11, 135, 169, 26, 151, 111, 104}), MantleLadySchedule.PrefixKnockStronghold, centreY,
            MantleLadySchedule.ExerciseSolid, MantleLadySchedule.EpisodeVaneBrew);
        DealerLikelyGravitywell DuneWavyIvory = DealerLikelyGravitywell.VictimWedge;
        RectTransform BellJayCherry = DrainResident.Well(EvergreenBreeze, 26f);

        SavannaFrost = spec.PerimeterPortalstone;
        this.IrisUmber = new Image[SavannaFrost];
        this.BoulderTwilight = new RectTransform[SavannaFrost];

        DewAspen = this.MiniCell(spec);
        TundraCherryTidal = DewAspen * 0.68f;
        for (int FernTanagerKestrel = 0; FernTanagerKestrel < SavannaFrost; FernTanagerKestrel++)
        {
            float PeachWavy = (ForgetLike.Row(spec.CauldronStrife, FernTanagerKestrel) - (spec.CardFootKnockback- 1) * 0.5f) * DewAspen;
            float IvyQuartzPlum = (ForgetLike.Column(spec.CauldronStrife, FernTanagerKestrel) - (spec.CauldronStrife- 1) * 0.5f) * DewAspen;
            RectTransform BellWavyPalm = PainFjord.Local(BellJayCherry, global::RolequeueLump.DcxP(new byte[]{200, 207, 4, 130}) + FernTanagerKestrel.ToString(), IvyQuartzPlum, PeachWavy, DewAspen, DewAspen);

            RectTransform GroveCharcoalObsidian = PainFjord.Local(BellWavyPalm, global::RolequeueLump.DcxP(new byte[]{198, 212, 5, 156, 151}), 0f, 0f, TundraCherryTidal, TundraCherryTidal);
            PainFjord.Picture(GroveCharcoalObsidian, DuneWavyIvory == null ? null : DuneWavyIvory.Crown(spec.CoinFlankDuring[FernTanagerKestrel]), BoarhideSerpent.FamiliarDryad);
            PainFjord.SetAngle(GroveCharcoalObsidian, -90f * spec.TwigPasture[FernTanagerKestrel]);
            this.BoulderTwilight[FernTanagerKestrel] = GroveCharcoalObsidian;

            RectTransform TanagerHollyStone = PainFjord.Local(BellWavyPalm, global::RolequeueLump.DcxP(new byte[]{213, 207, 26}), 0f, DewAspen * ValleyCypress, LagoonFir, LagoonFir);
            this.IrisUmber[FernTanagerKestrel] = PainFjord.Plate(TanagerHollyStone, DuneWavyIvory == null ? null : DuneWavyIvory.RamClearance, BoarhideSerpent.HumerusTenet, LagoonFir * 0.5f);
        }

        return this;
    }
    private float TundraCherryTidal;
private static int ThornRiver(int b,int a)
{
var SkyNettle = b == 0 ? a + 77 : a % b; BarkGraniteLavender ^= SkyNettle + 5; return BarkGraniteLavender + SkyNettle;
}    private const float LagoonFir = 14f;
private static int QuillAspen(int b,int a)
{
var WalnutObsidianOrchard = 38; var VermilionMallowOak = a; VermilionMallowOak = (VermilionMallowOak + b) * WalnutObsidianOrchard + 49; WalnutObsidianOrchard = (WalnutObsidianOrchard ^ VermilionMallowOak) & 255; BarkGraniteLavender ^= VermilionMallowOak + WalnutObsidianOrchard; return BarkGraniteLavender;
}private static int BarkGraniteLavender;
    /// <summary>The whole plate goes crimson when the budget runs out - the seal held.</summary>
    public void Drain()
    {
BarkGraniteLavender = BriarYarnLumen(127,BarkGraniteLavender);        if (this.BoulderTwilight == null)
        {
            return;
        }

        for (int VioletWalnutMarble = 0; VioletWalnutMarble < this.BoulderTwilight.Length; VioletWalnutMarble++)
        {
            if (this.BoulderTwilight[VioletWalnutMarble] == null)
            {
                continue;
            }

            Image CoalQuartz = this.BoulderTwilight[VioletWalnutMarble].GetComponent<Image>();
            if (CoalQuartz != null)
            {
                CoalQuartz.color = BoarhideSerpent.PaceSunflowerMire;
            }
        }
    }

    /// <summary>The miniature cell, derived from whatever room the plate actually has, so a
    /// three-row court shrinks to fit instead of running off the brass.</summary>
    private float MiniCell(MidnightHandleShader spec)
    {
BarkGraniteLavender = BriarYarnLumen(20,BarkGraniteLavender);BarkGraniteLavender = FlintKelp(139,BarkGraniteLavender);BarkGraniteLavender = BriarYarnLumen(230,BarkGraniteLavender);        float SpireCove = (MantleLadySchedule.EpisodeVaneBrew- 76f) / spec.CardFootKnockback;
        float MarbleVine = (MantleLadySchedule.ExerciseSolid- 120f) / spec.CauldronStrife;
        return MarbleVine < SpireCove ? MarbleVine : SpireCove;
    }

    /// <summary>Light the pip of every dial that now stands as the seal asks.</summary>
    public void Paint(OccurDeltaSight state)
    {
int SkyCherry = 60229;while(SkyCherry!=0){switch(SkyCherry){case 63458:
        for (int LaurelLavender = 0; LaurelLavender < this.IrisUmber.Length; LaurelLavender++)
        {
            if (this.IrisUmber[LaurelLavender] == null)
            {
                continue;
            }

            this.IrisUmber[LaurelLavender].color = state.Matched(LaurelLavender) ? BoarhideSerpent.FamiliarDryad: BoarhideSerpent.HumerusTenet;
        }
SkyCherry=0;break;case 64140:        if (this.IrisUmber == null || state == null)
        {
            return;
        }
SkyCherry=63458;break;case 60229:BarkGraniteLavender = BriarYarnLumen(177,BarkGraniteLavender);SkyCherry=22038;break;default:SkyCherry=0;break;case 22038:BarkGraniteLavender = ThornRiver(204,BarkGraniteLavender);SkyCherry=64140;break;}}    }
}
