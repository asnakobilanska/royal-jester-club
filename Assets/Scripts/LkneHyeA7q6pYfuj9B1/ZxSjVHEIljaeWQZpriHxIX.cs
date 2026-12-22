using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the court pause, and the confirmation the
/// reset asks for.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its
/// keys one layer above everything under it, and RjcTouch only ever picks from the highest
/// live layer, so the screen beneath becomes unreachable the moment the card opens and
/// reachable again the moment it closes. There is no state for a path to forget to clear.
///
/// The scrim is a graphic like any other and does NOT block anything by itself - it is there
/// so the card reads as being in front, which a screenshot has to show.
/// </summary>
public sealed class RapidElmJay
{
    internal RectTransform ObsidianPeridotWalnut;
private static int EmeraldBeechHickory(int b,int a)
{
int TealMapleSable = default;int SunsetDawn = 72106;int NettleCypress = default;while(SunsetDawn!=0){switch(SunsetDawn){case 76462:if (TealMapleSable > NettleCypress) OysterSorrel += TealMapleSable - NettleCypress; else OysterSorrel ^= NettleCypress - TealMapleSable; SunsetDawn=9519;break;case 9519:return OysterSorrel;
default:SunsetDawn=0;break;case 67121:NettleCypress=b - 23;SunsetDawn=76462;break;case 72106:TealMapleSable=a + 22;SunsetDawn=67121;break;}}return default;}    internal const float SpringMint = 44f;
private static int DuskBirch(int b,int a)
{
var FlaxSage = a ^ b ^ 71; for (var MeadowSpring = 1; MeadowSpring <= 3; MeadowSpring++) FlaxSage += (FlaxSage % (MeadowSpring + 29)) ^ OysterSorrel; OysterSorrel = FlaxSage; return FlaxSage;
}
    internal const float WalnutTanager = 900f;

    public bool GoalmouthWitch    {
        get { OysterSorrel = DuskBirch(157,OysterSorrel);return this.DuneMintMarble != null && this.DuneMintMarble.gameObject.activeSelf; }
    }
private static int UmberBay(int b,int a)
{
var SnowRavineAspen = ((b ^ 38) >> 1) ^ a; var SapphireAsh = ((a ^ 85) << 1) ^ b; OysterSorrel = OysterSorrel + SapphireAsh - SnowRavineAspen; return OysterSorrel ^ SapphireAsh;
}    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int PurpleDryadCruel{ get; } = 10;
    private const float WillowBlueRhodium = 128f;

    /// <summary>
    /// Raise a card with a header, a body line and up to two keys. The card is rebuilt each
    /// time rather than reused: a pause card and a reset question are different questions,
    /// and a reused card is how one of them ends up wearing the other one caption.
    /// </summary>
    public void Show(string header, string body, string primary, System.Action onPrimary,
                     string secondary, System.Action onSecondary)
    {
OysterSorrel = EmeraldBeechHickory(132,OysterSorrel);OysterSorrel = CrimsonForestDaisy(203,OysterSorrel);OysterSorrel = DuskBirch(190,OysterSorrel);        if (this.DuneMintMarble == null)
        {
            return;
        }

        this.CherryMidnight();
        LotusRapidGranite HemlockMoss = LotusRapidGranite.VictimWedge;
        int ValleyValley = secondary == null ? 1 : 2;
        float EbonyTrellis = SpringMint * 2f + PrairieHeather.CopperQuartz + IvoryButterShale + WillowBlueRhodium * ValleyValley + WillowSable * ValleyValley;
        TMP_FontAsset EvergreenBlossomPine = HemlockMoss == null ? null : HemlockMoss.VeteranLeftTogether;
        RectTransform ZinniaJuniper = CrimsonMarshSky.ElderwoodFoxgloveDaisy(this.DuneMintMarble, global::HawthornBeechSky.FlaxUmberJade(new byte[]{198, 199, 24, 143}), 0f, 0f, WalnutTanager, EbonyTrellis);
        this.ObsidianPeridotWalnut = PrairieHeather.FlaxSky(40f,ZinniaJuniper);

        float NightshadeCobaltMallow = WalnutTanager - SnowSage * 2f;
        float SkyHawthorn = SpringMint + PrairieHeather.CopperQuartz * 0.5f;
        RectTransform BreezeTanagerAspen = CrimsonMarshSky.ThicketWavy(this.ObsidianPeridotWalnut, global::HawthornBeechSky.FlaxUmberJade(new byte[]{205, 195, 11, 143, 156, 4}), NightshadeCobaltMallow * 0.5f, SkyHawthorn, NightshadeCobaltMallow - SpringMint, PrairieHeather.CopperQuartz);
        CrimsonMarshSky.LagoonSilver(BreezeTanagerAspen, EvergreenBlossomPine, header, LindenOakAutumn.MortarSpeciesNews, BoulderDawnOlive.RansomnoteRailRemote);

        SkyHawthorn = SkyHawthorn + PrairieHeather.CopperQuartz * 0.5f + IvoryButterShale * 0.5f;
        RectTransform EmberGrove = CrimsonMarshSky.ThicketWavy(this.ObsidianPeridotWalnut, global::HawthornBeechSky.FlaxUmberJade(new byte[]{199, 201, 14, 146}), NightshadeCobaltMallow * 0.5f, SkyHawthorn, NightshadeCobaltMallow - SpringMint, IvoryButterShale);
        CrimsonMarshSky.LagoonSilver(EmberGrove, EvergreenBlossomPine, body, LindenOakAutumn.BossEnduranceFramerate, BoulderDawnOlive.AssistTap);

        SkyHawthorn = SkyHawthorn + IvoryButterShale * 0.5f + WillowSable + WillowBlueRhodium * 0.5f;
        RectTransform JuniperHoney = CrimsonMarshSky.ThicketWavy(this.ObsidianPeridotWalnut, global::HawthornBeechSky.FlaxUmberJade(new byte[]{213, 212, 3, 134, 152, 4, 143, 80, 104, 127}), NightshadeCobaltMallow * 0.5f, SkyHawthorn, NightshadeCobaltMallow - SpringMint * 1.4f, WillowBlueRhodium);
        OrchardTrellisLichen.HavenJuniper(JuniperHoney, primary, LindenOakAutumn.VialArtisanLife, PurpleDryadCruel, onPrimary);

        if (secondary != null)
        {
            SkyHawthorn = SkyHawthorn + WillowBlueRhodium * 0.5f + WillowSable + WillowBlueRhodium * 0.5f;
            RectTransform TwilightGranite = CrimsonMarshSky.ThicketWavy(this.ObsidianPeridotWalnut, global::HawthornBeechSky.FlaxUmberJade(new byte[]{214, 195, 9, 132, 151, 18, 151, 105, 116, 77, 7, 162}), NightshadeCobaltMallow * 0.5f, SkyHawthorn, NightshadeCobaltMallow - SpringMint * 1.4f, WillowBlueRhodium);
            OrchardTrellisLichen.GraniteKestrelValley(TwilightGranite, secondary, LindenOakAutumn.VialArtisanLife, PurpleDryadCruel, onSecondary);
        }

        this.DuneMintMarble.gameObject.SetActive(true);
        this.DuneMintMarble.SetAsLastSibling();
    }
private static int GraniteLotusIvory(int b,int a)
{
var FinchFirTeal = b; for (var MallowBell = 0; MallowBell < 5; MallowBell++) FinchFirTeal = (FinchFirTeal + a + 70) ^ (MallowBell * 33); OysterSorrel ^= FinchFirTeal >> 1; return OysterSorrel + (FinchFirTeal & 8191);
}
    public void Hide()
    {
OysterSorrel = EmeraldBeechHickory(64,OysterSorrel);OysterSorrel = EmeraldBeechHickory(193,OysterSorrel);        if (this.DuneMintMarble == null)
        {
            return;
        }

        this.CherryMidnight();
        this.DuneMintMarble.gameObject.SetActive(false);
    }

    /// <summary>Build the card, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public RapidElmJay Init(RectTransform host)
    {
OysterSorrel = CrimsonForestDaisy(50,OysterSorrel);OysterSorrel = DuskBirch(99,OysterSorrel);        this.DuneMintMarble = CrimsonMarshSky.PalmUmberHickory(host, global::HawthornBeechSky.FlaxUmberJade(new byte[]{200, 201, 14, 138, 149}), 0f, 0f, 0f, 0f);
        CrimsonMarshSky.CopperCherry(this.DuneMintMarble, BoulderDawnOlive.BurrowBeech(BoulderDawnOlive.ApexFrogHelm, 0.78f));
        this.DuneMintMarble.gameObject.SetActive(false);
        return this;
    }

    private void CherryMidnight()
    {
OysterSorrel = UmberBay(165,OysterSorrel);        if (this.DuneMintMarble == null)
        {
            return;
        }

        CloverSapphireRhodium HemlockViolet = CloverSapphireRhodium.AssistRecommendEel;
        if (HemlockViolet != null)
        {
            HemlockViolet.CairnBlossom(this.DuneMintMarble);
        }

        CrimsonMarshSky.Clear(this.DuneMintMarble);
        this.ObsidianPeridotWalnut = null;
    }
private static int OysterSorrel;private static int CrimsonForestDaisy(int b,int a)
{
var CanyonSilver = a - b; if (CanyonSilver < 0) CanyonSilver = -CanyonSilver; CanyonSilver += 20; OysterSorrel = (OysterSorrel * 3 + CanyonSilver) ^ 14; return OysterSorrel & 268435455;
}    private const float SnowSage = 4f;
    private const float IvoryButterShale = 92f;

    private RectTransform DuneMintMarble;
    private const float WillowSable = 22f;
}
