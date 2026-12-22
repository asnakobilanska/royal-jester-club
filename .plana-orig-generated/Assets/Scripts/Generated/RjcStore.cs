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
public static class RjcStore
{
    private static string KeyUnlocked { get; } = "rjc.unlocked";

    private static string KeyCrowns { get; } = "rjc.crowns.";

    private static string KeyPreview { get; } = "rjc.preview";

    private static string KeyHand { get; } = "rjc.hand";

    /// <summary>The highest chamber the player may enter. The first is always open.</summary>
    public static int Unlocked
    {
        get { return Mathf.Clamp(PlayerPrefs.GetInt(KeyUnlocked, 1), 1, RjcConfig.ChamberCount); }
    }

    public static bool LinkagePreview
    {
        get { return PlayerPrefs.GetInt(KeyPreview, 1) != 0; }
    }

    /// <summary>False for a right-handed court, true when the controls are mirrored.</summary>
    public static bool LeftHanded
    {
        get { return PlayerPrefs.GetInt(KeyHand, 0) != 0; }
    }

    public static int Crowns(int chamber)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(KeyCrowns + chamber.ToString(), 0), 0, 3);
    }

    public static bool IsOpen(int chamber)
    {
        return chamber <= Unlocked;
    }

    /// <summary>The Court Favor shown on the hall: every chamber the player has ever opened,
    /// counted at its best rating.</summary>
    public static int Favour
    {
        get
        {
            int total = 0;
            for (int chamber = 1; chamber <= RjcConfig.ChamberCount; chamber++)
            {
                total = total + Crowns(chamber);
            }

            return total;
        }
    }

    public static int Opened
    {
        get
        {
            int count = 0;
            for (int chamber = 1; chamber <= RjcConfig.ChamberCount; chamber++)
            {
                if (Crowns(chamber) > 0)
                {
                    count++;
                }
            }

            return count;
        }
    }

    public static int FavourCeiling
    {
        get { return RjcConfig.ChamberCount * 3; }
    }

    /// <summary>Record an opened chamber. A rating only ever RISES, so a lazy replay can
    /// never cost the player the three crowns they already earned.</summary>
    public static void RecordWin(int chamber, int crowns)
    {
        if (crowns > Crowns(chamber))
        {
            PlayerPrefs.SetInt(KeyCrowns + chamber.ToString(), Mathf.Clamp(crowns, 0, 3));
        }

        int next = Mathf.Min(RjcConfig.ChamberCount, chamber + 1);
        if (next > Unlocked)
        {
            PlayerPrefs.SetInt(KeyUnlocked, next);
        }

        PlayerPrefs.Save();
    }

    public static void SetLinkagePreview(bool on)
    {
        PlayerPrefs.SetInt(KeyPreview, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void SetLeftHanded(bool on)
    {
        PlayerPrefs.SetInt(KeyHand, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    /// <summary>Clear the ledger. The settings are deliberately left alone: a player asking
    /// to start the chambers again is not asking to be handed back a mirrored court.</summary>
    public static void ResetProgress()
    {
        PlayerPrefs.SetInt(KeyUnlocked, 1);
        for (int chamber = 1; chamber <= RjcConfig.ChamberCount; chamber++)
        {
            PlayerPrefs.SetInt(KeyCrowns + chamber.ToString(), 0);
        }

        PlayerPrefs.Save();
    }
}
