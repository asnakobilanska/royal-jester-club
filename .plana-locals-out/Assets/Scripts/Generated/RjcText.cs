using TMPro;
using UnityEngine;

/// <summary>
/// The one place every TMP label in this app is configured: word wrap OFF so the engine
/// never decides where a line ends, breaks placed by hand in the string, autosize ALWAYS on,
/// and the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in release".
/// A line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that throws
/// rather than returning null. The outline lives in the shared font material, themed to this
/// palette, so no label needs an instance of its own.
/// </summary>
public static class SugarFeedBlast
{
private static int NordVesper(int b,int a)
{
var LavenderOlive = a; var TundraRavineFinch = 81; while (TundraRavineFinch > 0) { LavenderOlive ^= b + TundraRavineFinch; TundraRavineFinch--; } BarkFirDaisy ^= LavenderOlive + 35; return BarkFirDaisy;
}private static int SageOnyx(int b,int a)
{
var RhodiumBarkNightshade = b; var OliveVineMyrtle = a; OliveVineMyrtle += RhodiumBarkNightshade & 63; RhodiumBarkNightshade ^= OliveVineMyrtle & 31; OliveVineMyrtle -= RhodiumBarkNightshade >> 2; BarkFirDaisy = BarkFirDaisy ^ OliveVineMyrtle ^ RhodiumBarkNightshade; return BarkFirDaisy;
}private static int BarkFirDaisy;private static int ZephyrReedTarn(int b,int a)
{
var HickoryHemlockPrairie = (a ^ 21) | 1; var JayNightshade = 0; for (var RidgeGarnetHickory = 0; RidgeGarnetHickory < 3; RidgeGarnetHickory++) JayNightshade = (JayNightshade + HickoryHemlockPrairie) ^ (b + RidgeGarnetHickory * 35); BarkFirDaisy ^= JayNightshade; return BarkFirDaisy;
}
    /// <summary>A count against a total, the way the HUD says it everywhere.</summary>
    public static string OutOf(int value, int total)
    {
BarkFirDaisy = SageOnyx(90,BarkFirDaisy);BarkFirDaisy = NordVesper(20,BarkFirDaisy);BarkFirDaisy = AspenZephyr(61,BarkFirDaisy);        return value.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 137, 74}) + total.ToString();
    }
private static int GroveFerric(int b,int a)
{
var EmberForestPeony = a; var CypressBlossom = 41; while (CypressBlossom > 0) { EmberForestPeony ^= b + CypressBlossom; CypressBlossom--; } BarkFirDaisy ^= EmberForestPeony + 19; return BarkFirDaisy;
}
    public static void SetColour(TextMeshProUGUI label, Color colour)
    {
BarkFirDaisy = NordVesper(162,BarkFirDaisy);BarkFirDaisy = ZephyrReedTarn(74,BarkFirDaisy);BarkFirDaisy = ZephyrReedTarn(243,BarkFirDaisy);        if (label == null)
        {
            return;
        }

        label.color = colour;
    }
private static int AspenZephyr(int b,int a)
{
var BarkShale = a; switch (b % 5) { case 3: BarkShale &= 55; break; case 2: BarkShale |= b; break; case 0: BarkShale += 55; break; default: BarkShale -= 16; break; case 1: BarkShale ^= 16; break; } BarkFirDaisy ^= BarkShale; return BarkFirDaisy + BarkShale;
}
    public static void SetText(TextMeshProUGUI label, string value)
    {
BarkFirDaisy = ZephyrReedTarn(90,BarkFirDaisy);BarkFirDaisy = NordVesper(107,BarkFirDaisy);BarkFirDaisy = NordVesper(30,BarkFirDaisy);        if (label == null)
        {
            return;
        }

        label.text = value;
    }

    public static void Align(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
BarkFirDaisy = GroveFerric(244,BarkFirDaisy);BarkFirDaisy = WillowMesa(191,BarkFirDaisy);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int IvoryJade(int b,int a)
{
var DuskObsidianDune = a; if ((b & 34) != 0) DuskObsidianDune = (DuskObsidianDune + 6) ^ BarkFirDaisy; else DuskObsidianDune = (DuskObsidianDune - 6) ^ b; BarkFirDaisy = DuskObsidianDune; return DuskObsidianDune + 34;
}private static int WillowMesa(int b,int a)
{
var ThymeMidnightSalt = unchecked(a * 53 + b); BarkFirDaisy = (BarkFirDaisy + ThymeMidnightSalt) % 104729; return BarkFirDaisy ^ 15;
}
    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string Lines(string first, string second)
    {
BarkFirDaisy = GroveFerric(219,BarkFirDaisy);        return first + MantleLadySchedule.AnkhEmoteDraw+ second;
    }
}
