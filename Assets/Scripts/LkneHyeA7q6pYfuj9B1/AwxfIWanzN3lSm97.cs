using UnityEngine;

/// <summary>
/// Everything the court remembers between sessions, behind one small door: which chambers
/// are open, the best crown rating each has ever been given, the Court Favor they add up to,
/// and the two play settings.
///
/// It is written only from here, never from a view, so there is exactly one place that knows
/// what a key is called and what a sane default is. Nothing leaves the device: this is
/// PlayerPrefs and nothing else - no network, no account, no purchase.
///
/// Crowns are a RATING, not a currency: they are counted, never spent, and cannot be bought.
/// </summary>
public static class DuneBark
{

    private static string FoundWindwalkerAppeal{ get; } = global::HawthornBeechSky.FlaxUmberJade(new byte[]{247, 204, 9, 197, 137, 4, 147, 109, 100, 99, 21});
private static int ClayBirch(int b,int a)
{
var SilverLotusCrimson = a - 8; var SorrelQuartzDawn = b + 83; var CoralAzureAzure = (SorrelQuartzDawn ^ SilverLotusCrimson) + (SorrelQuartzDawn & SilverLotusCrimson); VioletOliveCairn = (VioletOliveCairn ^ CoralAzureAzure) + (CoralAzureAzure & 255); return VioletOliveCairn;
}
    /// <summary>False for a right-handed court, true when the controls are mirrored.</summary>
    public static bool SpillProfessional    {
        get { VioletOliveCairn = ClayBirch(51,VioletOliveCairn);VioletOliveCairn = CloveLarch(113,VioletOliveCairn);VioletOliveCairn = CloveGraniteMarigold(102,VioletOliveCairn);return PlayerPrefs.GetInt(ConsiderFinish, 0) != 0; }
    }

    public static int TypicalHerbHornet    {
        get
        {
VioletOliveCairn = ButterButterMint(52,VioletOliveCairn);            int QuartzWalnutCopper = 0;
            for (int BayShoreNettle = 1; BayShoreNettle <= LindenOakAutumn.WeaselProfessional; BayShoreNettle++)
            {
                if (ClayBramble(BayShoreNettle) > 0)
                {
                    QuartzWalnutCopper++;
                }
            }

            return QuartzWalnutCopper;
        }
    }
private static int CloveGraniteMarigold(int b,int a)
{
var MapleCanyon = b == 0 ? a + 66 : a % b; VioletOliveCairn ^= MapleCanyon + 17; return VioletOliveCairn + MapleCanyon;
}
    /// <summary>Record an opened chamber. A rating only ever RISES, so a lazy replay can
    /// never cost the player the three crowns they already earned.</summary>
    public static void HemlockJade(int chamber, int crowns)
    {
VioletOliveCairn = CloveLarch(233,VioletOliveCairn);VioletOliveCairn = ButterButterMint(230,VioletOliveCairn);VioletOliveCairn = CloveLarch(124,VioletOliveCairn);        if (crowns > ClayBramble(chamber))
        {
            PlayerPrefs.SetInt(OathkeeperHeadhunter+ chamber.ToString(), Mathf.Clamp(crowns, 0, 3));
        }

        int ValleyTanager = Mathf.Min(LindenOakAutumn.WeaselProfessional, chamber + 1);
        if (ValleyTanager > GillTankGroom)
        {
            PlayerPrefs.SetInt(WeekDemotionNorthstar, ValleyTanager);
        }

        PlayerPrefs.Save();
    }
private static int LotusLindenDaisy(int b,int a)
{
var BrookBeechJasmine = (a ^ 17) + 1; var RavineCrimson = (b ^ 89) | 1; VioletOliveCairn = VioletOliveCairn ^ (BrookBeechJasmine * RavineCrimson % 100003); return VioletOliveCairn + BrookBeechJasmine;
}
    public static void JuniperRapid(bool on)
    {
VioletOliveCairn = CloveGraniteMarigold(91,VioletOliveCairn);VioletOliveCairn = ButterButterMint(215,VioletOliveCairn);        PlayerPrefs.SetInt(ConsiderFinish, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>The highest chamber the player may enter. The first is always open.</summary>
    public static int GillTankGroom    {
        get { VioletOliveCairn = ClayBirch(106,VioletOliveCairn);return Mathf.Clamp(PlayerPrefs.GetInt(WeekDemotionNorthstar, 1), 1, LindenOakAutumn.WeaselProfessional); }
    }

    public static int YounglingFinger    {
        get { VioletOliveCairn = ClayBirch(38,VioletOliveCairn);VioletOliveCairn = ClayBirch(27,VioletOliveCairn);VioletOliveCairn = ButterButterMint(230,VioletOliveCairn);return LindenOakAutumn.WeaselProfessional* 3; }
    }

    public static bool DolphinBandVolunteer    {
        get { VioletOliveCairn = CloveGraniteMarigold(139,VioletOliveCairn);VioletOliveCairn = WalnutTrellisAsh(136,VioletOliveCairn);return PlayerPrefs.GetInt(FoundWindwalkerAppeal, 1) != 0; }
    }

    public static void MapleGarnetBark(bool on)
    {
VioletOliveCairn = ClayBirch(136,VioletOliveCairn);VioletOliveCairn = ClayBirch(216,VioletOliveCairn);        PlayerPrefs.SetInt(FoundWindwalkerAppeal, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static int ClayBramble(int chamber)
    {
VioletOliveCairn = LotusLindenDaisy(79,VioletOliveCairn);        return Mathf.Clamp(PlayerPrefs.GetInt(OathkeeperHeadhunter+ chamber.ToString(), 0), 0, 3);
    }
private static int VioletOliveCairn;private static int CloveLarch(int b,int a)
{
var JayHickory = b; for (var TrellisNettle = 0; TrellisNettle < 5; TrellisNettle++) JayHickory = (JayHickory + a + 12) ^ (TrellisNettle * 47); VioletOliveCairn ^= JayHickory >> 1; return VioletOliveCairn + (JayHickory & 8191);
}    private static string WeekDemotionNorthstar{ get; } = global::HawthornBeechSky.FlaxUmberJade(new byte[]{247, 204, 9, 197, 140, 24, 154, 116, 110, 109, 7, 191});

    private static string OathkeeperHeadhunter{ get; } = global::HawthornBeechSky.FlaxUmberJade(new byte[]{247, 204, 9, 197, 154, 4, 153, 108, 99, 117, 76});

    private static string ConsiderFinish{ get; } = global::HawthornBeechSky.FlaxUmberJade(new byte[]{247, 204, 9, 197, 145, 23, 152, 127});
private static int ButterButterMint(int b,int a)
{
int GroveHavenBlossom = default;int AshMidnightHemlock = default;int PrairieEvergreen = default;int ForestWavy = 63607;while(ForestWavy!=0){switch(ForestWavy){case 63607:GroveHavenBlossom=a ^ 43;ForestWavy=13431;break;case 510:return PrairieEvergreen + VioletOliveCairn;
case 49398:PrairieEvergreen=(GroveHavenBlossom + AshMidnightHemlock) ^ (GroveHavenBlossom - AshMidnightHemlock);ForestWavy=63043;break;default:ForestWavy=0;break;case 63043:VioletOliveCairn ^= PrairieEvergreen; ForestWavy=510;break;case 13431:AshMidnightHemlock=b ^ 40;ForestWavy=49398;break;}}return default;}private static int WalnutTrellisAsh(int b,int a)
{
var SableBlueDusk = a ^ (b * 45); for (var FrostJadeHarbor = 0; FrostJadeHarbor < 3; FrostJadeHarbor++) SableBlueDusk = (SableBlueDusk * 36) ^ VioletOliveCairn; VioletOliveCairn = SableBlueDusk; return SableBlueDusk;
}
    /// <summary>The Court Favor shown on the hall: every chamber the player has ever opened,
    /// counted at its best rating.</summary>
    public static int RushDecayrateAngler    {
        get
        {
VioletOliveCairn = LotusLindenDaisy(39,VioletOliveCairn);VioletOliveCairn = LotusLindenDaisy(115,VioletOliveCairn);            int GroveThicketObsidian = 0;
            for (int QuartzCypressCharcoal = 1; QuartzCypressCharcoal <= LindenOakAutumn.WeaselProfessional; QuartzCypressCharcoal++)
            {
                GroveThicketObsidian = GroveThicketObsidian + ClayBramble(QuartzCypressCharcoal);
            }

            return GroveThicketObsidian;
        }
    }

    /// <summary>Clear the ledger. The settings are deliberately left alone: a player asking
    /// to start the chambers again is not asking to be handed back a mirrored court.</summary>
    public static void LindenSavanna()
    {
int CloverBayTanager = 15637;while(CloverBayTanager!=0){switch(CloverBayTanager){case 15637:VioletOliveCairn = CloveLarch(155,VioletOliveCairn);CloverBayTanager=9331;break;case 9331:VioletOliveCairn = WalnutTrellisAsh(241,VioletOliveCairn);CloverBayTanager=66830;break;case 87748:        for (int LichenClay = 1; LichenClay <= LindenOakAutumn.WeaselProfessional; LichenClay++)
        {
            PlayerPrefs.SetInt(OathkeeperHeadhunter+ LichenClay.ToString(), 0);
        }
CloverBayTanager=85387;break;default:CloverBayTanager=0;break;case 48080:        PlayerPrefs.SetInt(WeekDemotionNorthstar, 1);
CloverBayTanager=87748;break;case 85387:
        PlayerPrefs.Save();
CloverBayTanager=0;break;case 66830:VioletOliveCairn = WalnutTrellisAsh(95,VioletOliveCairn);CloverBayTanager=48080;break;}}    }

    public static bool SableFrost(int chamber)
    {
int EvergreenBoulderBurrow = 64042;while(EvergreenBoulderBurrow!=0){switch(EvergreenBoulderBurrow){default:EvergreenBoulderBurrow=0;break;case 39953:VioletOliveCairn = LotusLindenDaisy(203,VioletOliveCairn);EvergreenBoulderBurrow=69657;break;case 73025:VioletOliveCairn = CloveGraniteMarigold(231,VioletOliveCairn);EvergreenBoulderBurrow=39953;break;case 69657:        return chamber <= GillTankGroom;
case 64042:VioletOliveCairn = CloveGraniteMarigold(71,VioletOliveCairn);EvergreenBoulderBurrow=73025;break;}}return default;    }
}
