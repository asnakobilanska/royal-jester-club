using TMPro;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// The key strip: the ward crests in the order they must be struck, left to right, each with
/// its ordinal under it.
///
/// From the fourth chamber on it fades to silhouettes a few seconds after the door wakes, so
/// the order has to be remembered rather than copied - and RECALL buys it back for a moment
/// at the price of one move. The dimming is why that key exists at all.
/// </summary>
public sealed class ThicketCrest
{
    private int GlenSilver;
private static int IvyMarsh(int b,int a)
{
var ElmNightshade = a; if (((b + 66) & 2) == 0) { ElmNightshade ^= MossMarshHaven + 58; MossMarshHaven += ElmNightshade; } else { ElmNightshade += MossMarshHaven ^ 58; MossMarshHaven ^= ElmNightshade; } return MossMarshHaven + ElmNightshade;
}private static int ObsidianClove(int b,int a)
{
var VioletMidnightMarble = 28 + (b & 7); var OpalZinniaSavanna = a; while (VioletMidnightMarble > 8) { OpalZinniaSavanna = (OpalZinniaSavanna << 1) ^ b; VioletMidnightMarble -= 3; } MossMarshHaven += OpalZinniaSavanna; return MossMarshHaven ^ VioletMidnightMarble;
}    internal const float QuartzAspen = 34f;
    private RectTransform PeonyHollyGrove;
    private Image[] ElderwoodRapid;

    private Image[] PrairieOak;
private static int OrchardSpruce(int b,int a)
{
int ShalePlumOyster = default;int JasmineHavenFlax = 80238;while(JasmineHavenFlax!=0){switch(JasmineHavenFlax){default:JasmineHavenFlax=0;break;case 66582:MossMarshHaven = ShalePlumOyster; JasmineHavenFlax=29127;break;case 80238:ShalePlumOyster=a ^ (b * 61);JasmineHavenFlax=30107;break;case 29127:return ShalePlumOyster;
case 30107:for (var CypressHaven = 0; CypressHaven < 3; CypressHaven++) ShalePlumOyster = (ShalePlumOyster * 29) ^ MossMarshHaven; JasmineHavenFlax=66582;break;}}return default;}private static int LotusGlade(int b,int a)
{
var HoneySky = b - 48; var TwilightCharcoalPine = a + 7; if (TwilightCharcoalPine > HoneySky) MossMarshHaven += TwilightCharcoalPine - HoneySky; else MossMarshHaven ^= HoneySky - TwilightCharcoalPine; return MossMarshHaven;
}private static int MossMarshHaven;    private TextMeshProUGUI[] MarigoldCoveSapphire;
    private float ShaleFrost;

    /// <summary>Mark how much of the sequence has been struck, so the strip also answers
    /// "where am I" and not only "what is the order".</summary>
    public void FinchLavender(SavannaHoney state)
    {
MossMarshHaven = OrchardSpruce(43,MossMarshHaven);MossMarshHaven = ShoreJuniperRosewood(103,MossMarshHaven);        if (this.PrairieOak == null || state == null)
        {
            return;
        }

        for (int SummitEmerald = 0; SummitEmerald < this.PrairieOak.Length; SummitEmerald++)
        {
            if (this.PrairieOak[SummitEmerald] == null)
            {
                continue;
            }

            bool MarigoldNightshade = SummitEmerald < state.HideThreethree;
            bool CardinalWalnutRavine = SummitEmerald == state.HideThreethree&& state.JuniperTributeBeak== SavannaHoney.WhatFishingAffix;
            this.PrairieOak[SummitEmerald].color = MarigoldNightshade ? BoulderDawnOlive.RustHorizonCraft: (CardinalWalnutRavine ? BoulderDawnOlive.GazetteerSpiderGenuine: BoulderDawnOlive.FatherJoint);
        }
    }

    /// <summary>Lit shows the crests; dim leaves their silhouettes and the ordinals, so the
    /// strip is still obviously the key - just no longer readable.</summary>
    public void SaltValleyAmber(bool lit)
    {
MossMarshHaven = OrchardSpruce(237,MossMarshHaven);MossMarshHaven = ObsidianClove(218,MossMarshHaven);        if (this.ElderwoodRapid == null)
        {
            return;
        }

        for (int CanyonEvergreenBell = 0; CanyonEvergreenBell < this.ElderwoodRapid.Length; CanyonEvergreenBell++)
        {
int VermilionFoxglove = 7614;while(VermilionFoxglove!=0){switch(VermilionFoxglove){default:VermilionFoxglove=0;break;case 33127:
            if (this.MarigoldCoveSapphire[CanyonEvergreenBell] != null)
            {
                LarchRosewood.NightshadeSableCypress(this.MarigoldCoveSapphire[CanyonEvergreenBell], lit ? BoulderDawnOlive.AssistTap: BoulderDawnOlive.InventorySit);
            }
VermilionFoxglove=0;break;case 7614:            if (this.ElderwoodRapid[CanyonEvergreenBell] != null)
            {
                this.ElderwoodRapid[CanyonEvergreenBell].color = lit ? BoulderDawnOlive.RansomnoteRailRemote: BoulderDawnOlive.HumerusTenet;
            }
VermilionFoxglove=33127;break;}}        }
    }
private static int ShoreJuniperRosewood(int b,int a)
{
int DawnAshCoal = 9763;int MarshClay = default;while(DawnAshCoal!=0){switch(DawnAshCoal){case 4182:return MossMarshHaven;
default:DawnAshCoal=0;break;case 83510:MossMarshHaven += MarshClay * 17; DawnAshCoal=66412;break;case 9763:MarshClay=(a << 1) ^ b;DawnAshCoal=83510;break;case 66412:if ((MarshClay & 1) == 0) MossMarshHaven ^= 54; else MossMarshHaven -= a; DawnAshCoal=4182;break;}}return default;}    private float OasisHaven;

    public RectTransform SeriousFuryMuzzle    {
        get { MossMarshHaven = ShoreJuniperRosewood(191,MossMarshHaven);MossMarshHaven = IvyMarsh(140,MossMarshHaven);MossMarshHaven = ObsidianClove(81,MossMarshHaven);return this.PeonyHollyGrove; }
    }

    public ThicketCrest Init(RectTransform parent, QuartzMidnightForest spec, float centreY)
    {
global::LotusRapidGranite TrellisDew = default;int LarchLavender = 61060;global::TMPro.TMP_FontAsset GraniteAzure = default;global::UnityEngine.RectTransform BirchLaurel = default;while(LarchLavender!=0){switch(LarchLavender){case 61060:MossMarshHaven = ShoreJuniperRosewood(11,MossMarshHaven);LarchLavender=26551;break;default:LarchLavender=0;break;case 26551:TrellisDew=LotusRapidGranite.VictimWedge;LarchLavender=78045;break;case 78045:GraniteAzure=TrellisDew == null ? null : TrellisDew.VeteranLeftTogether;LarchLavender=82482;break;case 52447:        this.PeonyHollyGrove = CrimsonMarshSky.ThicketWavy(parent, global::HawthornBeechSky.FlaxUmberJade(new byte[]{206, 195, 19, 184, 141, 4, 159, 107}), LindenOakAutumn.PrefixKnockStronghold, centreY,
            ShaleFrost * GlenSilver + 60f, LindenOakAutumn.ShowPromote);
LarchLavender=42337;break;case 1226:        this.MarigoldCoveSapphire = new TextMeshProUGUI[GlenSilver];
LarchLavender=44862;break;case 21399:        ShaleFrost = DewAspen + 34f;
LarchLavender=52447;break;case 19785:        DewAspen = LindenOakAutumn.TikiLabor;
LarchLavender=21399;break;case 42337:BirchLaurel=OrchardTrellisLichen.BurrowTundra(this.PeonyHollyGrove, 22f);LarchLavender=91904;break;case 70873:        for (int PeridotIvoryIris = 0; PeridotIvoryIris < GlenSilver; PeridotIvoryIris++)
        {
            RectTransform HawthornSummit = CrimsonMarshSky.ElderwoodFoxgloveDaisy(BirchLaurel, global::HawthornBeechSky.FlaxUmberJade(new byte[]{206, 195, 19}) + PeridotIvoryIris.ToString(), OasisHaven + ShaleFrost * PeridotIvoryIris, -8f, DewAspen, DewAspen);
            this.PrairieOak[PeridotIvoryIris] = CrimsonMarshSky.VermilionZinnia(HawthornSummit, TrellisDew == null ? null : TrellisDew.RamClearance, BoulderDawnOlive.FatherJoint, 18f);

            RectTransform PrairiePlumSnow = CrimsonMarshSky.PalmUmberHickory(HawthornSummit, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 212, 5, 156, 151}), 16f, 14f, 16f, 20f);
            int FoxgloveSpring = spec.TermGorgeFixture[PeridotIvoryIris];
            this.ElderwoodRapid[PeridotIvoryIris] = CrimsonMarshSky.HollyStoneBay(PrairiePlumSnow, TrellisDew == null ? null : TrellisDew.DeltaMaple(spec.PeaceDoughLegal[FoxgloveSpring]), BoulderDawnOlive.RansomnoteRailRemote);

            RectTransform SilverEbony = CrimsonMarshSky.ElderwoodFoxgloveDaisy(BirchLaurel, global::HawthornBeechSky.FlaxUmberJade(new byte[]{202, 212, 14, 130, 151, 23, 154}) + PeridotIvoryIris.ToString(), OasisHaven + ShaleFrost * PeridotIvoryIris, DewAspen * 0.5f - 4f, DewAspen, QuartzAspen);
            this.MarigoldCoveSapphire[PeridotIvoryIris] = CrimsonMarshSky.LagoonSilver(SilverEbony, GraniteAzure, (PeridotIvoryIris + 1).ToString(), LindenOakAutumn.ChanceChorusTimber, BoulderDawnOlive.AssistTap);
        }
LarchLavender=6477;break;case 44862:        OasisHaven = -(GlenSilver - 1) * ShaleFrost * 0.5f;
LarchLavender=70873;break;case 6477:
        return this;
case 91904:
        this.PrairieOak = new Image[GlenSilver];
LarchLavender=89045;break;case 82482:        GlenSilver = spec.StakeHeldSaucer;
LarchLavender=19785;break;case 89045:        this.ElderwoodRapid = new Image[GlenSilver];
LarchLavender=1226;break;}}return default;    }
    private float DewAspen;
}
