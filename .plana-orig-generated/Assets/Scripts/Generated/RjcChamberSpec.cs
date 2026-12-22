/// <summary>
/// One sealed chamber, fully described and never changed again: the court's shape, which
/// crown sits on which dial, where every crown must end up, which wards guard the door and
/// in what order they must be struck, plus the proven par and the move budget it buys.
///
/// It is built by the forge and read by everything else. Keeping it immutable after Init is
/// what lets the result card, the ledger and the idle backstop all speak about the SAME
/// chamber the player is looking at, without any of them being able to shift it.
/// </summary>
public sealed class RjcChamberSpec
{
    public int Chamber { get; private set; }

    public int Cols { get; private set; }

    public int Rows { get; private set; }

    /// <summary>The dial that stands outside the linkage, or -1 when the court has none.</summary>
    public int Jester { get; private set; }

    /// <summary>The rotation every dial starts at.</summary>
    public int[] Start { get; private set; }

    /// <summary>The rotation the seal plate demands of every dial.</summary>
    public int[] Target { get; private set; }

    /// <summary>Which crown sigil is engraved on each dial, 0..4.</summary>
    public int[] Sigil { get; private set; }

    /// <summary>The sigil on each ward crest, left to right along the door.</summary>
    public int[] WardSigil { get; private set; }

    /// <summary>The door crests in the order they must be struck. Entry k is a door index.</summary>
    public int[] WardOrder { get; private set; }

    /// <summary>The fewest taps that open the seal, proven by a complete sweep.</summary>
    public int Par { get; private set; }

    /// <summary>Par plus this chamber's slack. Spending the last one raises the lose card.</summary>
    public int Budget { get; private set; }

    /// <summary>True when the forge fell back to the written court instead of a drawn one.</summary>
    public bool Written { get; private set; }

    public int Cells
    {
        get { return this.Cols * this.Rows; }
    }

    public int Wards
    {
        get { return this.WardSigil.Length; }
    }

    /// <summary>The key strip dims itself from this chamber on, and RECALL earns its place.</summary>
    public bool KeyStripDims
    {
        get { return this.Chamber >= RjcConfig.DimKeyStripFrom; }
    }

    public RjcChamberSpec Init(int chamber, int cols, int rows, int jester,
                               int[] start, int[] target, int[] sigil,
                               int[] wardSigil, int[] wardOrder,
                               int par, int budget, bool written)
    {
        this.Chamber = chamber;
        this.Cols = cols;
        this.Rows = rows;
        this.Jester = jester;
        this.Start = start;
        this.Target = target;
        this.Sigil = sigil;
        this.WardSigil = wardSigil;
        this.WardOrder = wardOrder;
        this.Par = par;
        this.Budget = budget;
        this.Written = written;
        return this;
    }

    public int[][] BuildEffects()
    {
        return RjcGrid.BuildEffects(this.Cols, this.Rows, this.Jester);
    }

    /// <summary>Crowns earned for opening the seal in this many moves: 3 at or under par.</summary>
    public int CrownsFor(int movesUsed)
    {
        if (movesUsed <= this.Par)
        {
            return 3;
        }

        if (movesUsed <= this.Par + 2)
        {
            return 2;
        }

        return 1;
    }
}
