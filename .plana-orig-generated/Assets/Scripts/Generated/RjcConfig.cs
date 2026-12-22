/// <summary>
/// Every number and every user-visible word of the app, in one place. A caption written
/// twice is a caption spelled two ways, and a balance figure tuned in two files is a balance
/// figure that disagrees with itself.
///
/// These are static PROPERTIES, not constants: a const is folded into every file that reads
/// it, and a later pass that moves declarations around can leave one of those copies behind.
/// A property is read through the type and survives that untouched.
///
/// The canvas figures are the backbone of the whole layout. The CanvasScaler matches on
/// HEIGHT at 1080 x 2400, so the canvas is EXACTLY 2400 units tall on every device and
/// exactly 1080 x 2400 on the review capture phone. Vertical positions are therefore
/// absolute and identical everywhere, and the design column is a fixed 1080-wide frame
/// centred in the canvas while the backdrop still fills whatever the device is.
/// </summary>
public static class RjcConfig
{
    // -- canvas -------------------------------------------------------------
    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>The status bar stays visible, so nothing is drawn above this line.</summary>
    public static float SafeTop { get; } = 96f;

    /// <summary>The navigation bar lives below this one.</summary>
    public static float SafeBottom { get; } = 2240f;

    /// <summary>A 21:9 phone makes the canvas only 1028 units wide, so a full-width page
    /// keeps clear of the outer edge by this much and is never clipped by a narrow screen.</summary>
    public static float SideGuard { get; } = 54f;

    /// <summary>The width a full-width card, grid or row is allowed to take.</summary>
    public static float PageWidth
    {
        get { return CanvasWidth - SideGuard * 2f; }
    }

    /// <summary>Where the heading of a secondary page sits: just under the status bar.</summary>
    public static float HeadingCentre
    {
        get { return SafeTop + 84f; }
    }

    /// <summary>Where the MENU key of a secondary page sits: just above the navigation bar.
    /// Derived from the safe band rather than written down three times, so the three pages
    /// cannot drift apart.</summary>
    public static float FooterCentre(float height)
    {
        return SafeBottom - height * 0.5f - 24f;
    }

    // -- type ---------------------------------------------------------------
    /// <summary>Autosize shrinks a line that does not fit to exactly this, so this is the
    /// size that actually ships. A line that will not fit at it gets a hand-placed break.</summary>
    public static float FontMin { get; } = 30f;

    public static float HeroSize { get; } = 86f;

    public static float TitleSize { get; } = 60f;

    public static float CtaSize { get; } = 54f;

    public static float ValueSize { get; } = 50f;

    public static float BodySize { get; } = 38f;

    public static float CaptionSize { get; } = 42f;

    public static float LabelSize { get; } = 31f;

    /// <summary>Line breaks are ours, never the engine's.</summary>
    public static string Br { get; } = "\n";

    // -- court shape --------------------------------------------------------
    public static int Cols { get; } = 3;

    public static int ChamberCount { get; } = 12;

    public static int SigilCount { get; } = 5;

    /// <summary>The court grows to three rows from this chamber on.</summary>
    public static int WideCourtFrom { get; } = 8;

    /// <summary>A jester dial joins the court from this chamber on.</summary>
    public static int JesterFrom { get; } = 4;

    /// <summary>The key strip starts dimming, and RECALL starts earning its place, here.</summary>
    public static int DimKeyStripFrom { get; } = 4;

    /// <summary>Up to here the key order is left to right, so the strip can be read before
    /// it has to be trusted.</summary>
    public static int FixedWardOrderUntil { get; } = 3;

    public static int RowsFor(int chamber)
    {
        return chamber >= WideCourtFrom ? 3 : 2;
    }

    public static bool HasJester(int chamber)
    {
        return chamber >= JesterFrom;
    }

    /// <summary>The jester sits in the middle of the bottom row, where the linkage is
    /// densest and cutting it changes the most.</summary>
    public static int JesterCell(int cols, int rows)
    {
        return RjcGrid.At(cols, rows - 1, cols / 2);
    }

    // -- balance ------------------------------------------------------------
    /// <summary>A real portrait backdrop is drawn around 780 px wide. Anything under this
    /// was drawn as a small transparent sprite and must never be stretched full screen: the
    /// result is a blurry smear, and no gate in the pipeline catches one.</summary>
    public static int BackdropFloorPx { get; } = 400;

    public static int ForgeTries { get; } = 20;

    public static int MinPar { get; } = 3;

    public static int TeachingPar { get; } = 3;

    public static int NudgeCharges { get; } = 2;

    public static int NudgeCost { get; } = 2;

    public static int RecallCharges { get; } = 2;

    /// <summary>Taps mixed into the solved court, per chamber. Par comes out at or just
    /// under this, and the sweep refuses anything further off.</summary>
    public static int[] Depths { get; } = new int[] { 3, 4, 5, 5, 6, 6, 7, 7, 8, 8, 9, 10 };

    /// <summary>Moves granted on top of par. The slack narrows as the court grows.</summary>
    public static int[] Slacks { get; } = new int[] { 4, 4, 4, 3, 3, 3, 3, 3, 3, 3, 3, 2 };

    /// <summary>Ward crests on the door, which is also the length of the key order.</summary>
    public static int[] Wards { get; } = new int[] { 2, 2, 2, 2, 3, 3, 3, 3, 3, 4, 4, 4 };

    public static int ScrambleDepth(int band)
    {
        return Depths[Clamp(band, Depths.Length)];
    }

    public static int SlackFor(int band)
    {
        return Slacks[Clamp(band, Slacks.Length)];
    }

    public static int WardsFor(int band)
    {
        return Wards[Clamp(band, Wards.Length)];
    }

    private static int Clamp(int band, int length)
    {
        if (band < 0)
        {
            return 0;
        }

        return band >= length ? length - 1 : band;
    }

    // -- game screen geometry (canvas units, y measured DOWN from the top) ---
    public static float BarTop { get; } = 96f;

    public static float BarHeight { get; } = 128f;

    public static float IconKeySize { get; } = 124f;

    public static float IconKeyInset { get; } = 112f;

    public static float DoorTop { get; } = 246f;

    public static float DoorHeight { get; } = 312f;

    public static float DoorWidth { get; } = 900f;

    public static float WardCrestSize { get; } = 150f;

    /// <summary>Ward crests sit on the lower half of the door, clear of its top band.</summary>
    public static float WardCrestCentre { get; } = 432f;

    public static float WardCrestPitch { get; } = 196f;

    public static float StripTop { get; } = 586f;

    public static float StripHeight { get; } = 118f;

    public static float StripCellSize { get; } = 104f;

    public static float SealTop { get; } = 728f;

    public static float SealHeight { get; } = 254f;

    public static float SealWidth { get; } = 820f;

    public static float CourtTop { get; } = 1012f;

    public static float CourtHeight { get; } = 748f;

    /// <summary>The court takes this share of the design column, so three dials and their
    /// gaps always sit inside the 1080 units the narrowest phone still shows.</summary>
    public static float CourtWidthShare { get; } = 0.82f;

    /// <summary>A dial plate against its cell. The rest is the gap between neighbours.</summary>
    public static float DialShare { get; } = 0.86f;

    /// <summary>The crown sigil against its plate.</summary>
    public static float CrownShare { get; } = 0.6f;

    public static float HudTop { get; } = 1778f;

    public static float HudHeight { get; } = 96f;

    public static float HintTop { get; } = 1884f;

    public static float HintHeight { get; } = 112f;

    public static float StripeTop { get; } = 2010f;

    public static float StripeHeight { get; } = 132f;

    public static float NudgeWidth { get; } = 536f;

    public static float RecallWidth { get; } = 300f;

    public static float StripeGap { get; } = 24f;

    /// <summary>The cell size of a court, derived from the band it is given rather than
    /// written down, so a three-row court fits the same band a two-row one does.</summary>
    public static float CellSize(int cols, int rows)
    {
        float byWidth = CanvasWidth * CourtWidthShare / cols;
        float byHeight = CourtHeight / rows;
        return byWidth < byHeight ? byWidth : byHeight;
    }

    public static float CourtCentreY
    {
        get { return CourtTop + CourtHeight * 0.5f; }
    }

    /// <summary>The centre of one dial in canvas coordinates, x from the left of the design
    /// column and y down from its top. The capture scenario reads its taps from this.</summary>
    public static float DialX(int cols, int rows, int index)
    {
        float cell = CellSize(cols, rows);
        return CanvasHalf + (RjcGrid.Column(cols, index) - (cols - 1) * 0.5f) * cell;
    }

    public static float DialY(int cols, int rows, int index)
    {
        float cell = CellSize(cols, rows);
        return CourtCentreY + (RjcGrid.Row(cols, index) - (rows - 1) * 0.5f) * cell;
    }

    public static float WardX(int wards, int door)
    {
        return CanvasHalf + (door - (wards - 1) * 0.5f) * WardCrestPitch;
    }

    // -- timing -------------------------------------------------------------
    public static float SplashBackstop { get; } = 120f;

    public static float TurnSeconds { get; } = 0.18f;

    public static float FadeSeconds { get; } = 0.26f;

    public static float PunchSeconds { get; } = 0.16f;

    /// <summary>The key strip fades to silhouettes this long after the ward phase opens.</summary>
    public static float KeyStripDimAfter { get; } = 4f;

    public static float RecallSeconds { get; } = 2f;

    /// <summary>
    /// The Court Herald waits this long for a first touch before it starts turning dials by
    /// itself, then repeats on the shorter interval below. It is a capture safety net, not a
    /// feature anyone needs: it is deliberately longer than the twenty-odd seconds the review
    /// walk needs to land its first gameplay frame, so the album never opens on a result
    /// card. It also only ever moves the board ONE step at a time, so a court left alone
    /// still shows gameplay well past a minute.
    /// </summary>
    public static float HeraldFirstWait { get; } = 26f;

    public static float HeraldRepeat { get; } = 12f;

    // -- words --------------------------------------------------------------
    public static string Loading { get; } = "LOADING THE COURT";

    public static string Play { get; } = "PLAY";

    public static string Chambers { get; } = "CHAMBERS";

    public static string HowTo { get; } = "HOW TO PLAY";

    public static string Settings { get; } = "SETTINGS";

    public static string Menu { get; } = "MENU";

    public static string Resume { get; } = "RESUME";

    public static string NextChamber { get; } = "NEXT CHAMBER";

    public static string PlayAgain { get; } = "PLAY AGAIN";

    public static string TryAgain { get; } = "TRY AGAIN";

    public static string Nudge { get; } = "NUDGE";

    public static string Recall { get; } = "RECALL";

    public static string Moves { get; } = "MOVES";

    public static string Par { get; } = "PAR";

    public static string Chamber { get; } = "CHAMBER";

    public static string Favour { get; } = "COURT FAVOR";

    public static string Objective { get; } = "OPEN 12 ROYAL CHAMBERS";

    public static string HintDials { get; } = "TAP A DIAL - IT TURNS RIGHT, ITS NEIGHBOURS TURN LEFT";

    public static string HintJester { get; } = "THE CRIMSON BELL DIAL TURNS ALONE";

    public static string HintWards { get; } = "STRIKE THE WARDS IN KEY ORDER";

    public static string Paused { get; } = "COURT ADJOURNED";

    public static string WinHeader { get; } = "CHAMBER OPENED";

    public static string LoseHeader { get; } = "THE COURT GROWS RESTLESS";

    public static string LoseBody { get; } = "OUT OF MOVES - THE SEAL HELD";

    public static string LedgerEmpty { get; } = "NO CHAMBERS UNLOCKED YET" + Br + "OPEN THE FIRST DOOR";

    public static string ResetTitle { get; } = "RESET ROYAL PROGRESS";

    public static string ResetAsk { get; } = "CLEAR EVERY CROWN AND RELOCK" + Br + "ALL CHAMBERS BUT THE FIRST?";

    public static string Confirm { get; } = "RESET";

    public static string Cancel { get; } = "KEEP";
}
