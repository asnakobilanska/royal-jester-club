/// <summary>
/// The exact answer to "what is the fewest taps that opens this seal", and one tap sequence
/// that achieves it.
///
/// It can be exact because taps COMMUTE: every tap adds a fixed remainder to every dial, so a
/// solution is a COUNT of taps per dial and never an order. That reduces the whole puzzle to
/// a small system of equations over the quarter turns.
///
/// It is also fast, and that matters more than it looks. The obvious method - sweep every
/// vector in 0..3 per dial - is 262144 vectors on a nine-dial court, and the forge may draw
/// twenty courts before one lands in its band; that is a visible stall the moment a player
/// opens a late chamber. Instead the FIRST ROW is enumerated (64 ways on a three-wide court)
/// and every row below it is then FORCED: the equation of a dial names only itself and its
/// four orthogonal neighbours, so once the rows above a dial are fixed, the dial below it has
/// exactly one possible value. Each candidate is then verified against the real linkage, so
/// nothing is taken on trust. The whole solve is a few thousand operations.
///
/// The enumeration is complete: every solution has SOME first row, and the chase from that
/// row reproduces it, so the minimum found here is the true par and the count is the true
/// number of best lines.
/// </summary>
public sealed class RjcSolver
{
    /// <summary>The fewest taps that reach the seal, or -1 when the seal is unreachable.</summary>
    public int Par { get; private set; }

    /// <summary>How many different tap vectors achieve Par. One means a single best line.</summary>
    public int OptimumCount { get; private set; }

    /// <summary>One optimal vector: how many times each dial is tapped.</summary>
    public int[] Optimal { get; private set; }

    public bool Solved
    {
        get { return this.Par >= 0; }
    }

    public RjcSolver Run(int cols, int rows, int jester, int[] start, int[] target)
    {
        int[][] effects = RjcGrid.BuildEffects(cols, rows, jester);
        return this.Run(cols, rows, jester, effects, start, target);
    }

    public RjcSolver Run(int cols, int rows, int jester, int[][] effects, int[] start, int[] target)
    {
        int cells = cols * rows;
        int[] want = RjcGrid.Difference(start, target);
        int[] counts = new int[cells];
        int[] best = null;
        int bestSum = int.MaxValue;
        int optima = 0;

        int seeds = 1;
        for (int i = 0; i < cols; i++)
        {
            seeds = seeds * RjcGrid.Steps;
        }

        for (int seed = 0; seed < seeds; seed++)
        {
            if (!this.Chase(cols, rows, jester, want, counts, seed))
            {
                continue;
            }

            if (!this.Verifies(effects, counts, want))
            {
                continue;
            }

            int sum = this.Sum(counts);
            if (sum < bestSum)
            {
                bestSum = sum;
                optima = 1;
                best = RjcGrid.Copy(counts);
                continue;
            }

            if (sum == bestSum)
            {
                optima++;
            }
        }

        this.Par = best == null ? -1 : bestSum;
        this.OptimumCount = best == null ? 0 : optima;
        this.Optimal = best == null ? new int[cells] : best;
        return this;
    }

    /// <summary>
    /// Lay out one candidate: the first row comes from the seed, the jester from its own
    /// equation (nothing else touches it), and every other row from the equations of the row
    /// above. Returns false when the chase cannot proceed, which on this layout cannot
    /// happen - the jester always sits in the bottom row, where its equation constrains
    /// rather than determines.
    /// </summary>
    private bool Chase(int cols, int rows, int jester, int[] want, int[] counts, int seed)
    {
        int cells = cols * rows;
        for (int i = 0; i < cells; i++)
        {
            counts[i] = 0;
        }

        if (jester >= 0)
        {
            counts[jester] = want[jester];
        }

        int digits = seed;
        for (int col = 0; col < cols; col++)
        {
            int cell = RjcGrid.At(cols, 0, col);
            int value = digits & 3;
            digits = digits >> 2;
            if (cell != jester)
            {
                counts[cell] = value;
            }
        }

        for (int row = 0; row + 1 < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                int here = RjcGrid.At(cols, row, col);
                int below = RjcGrid.At(cols, row + 1, col);
                if (below == jester)
                {
                    continue;
                }

                if (here == jester)
                {
                    return false;
                }

                int sum = counts[here] - want[here];
                sum = sum - this.Known(cols, rows, jester, counts, row - 1, col);
                sum = sum - this.Known(cols, rows, jester, counts, row, col - 1);
                sum = sum - this.Known(cols, rows, jester, counts, row, col + 1);
                counts[below] = ((sum % 4) + 4) & 3;
            }
        }

        return true;
    }

    /// <summary>A neighbour that is off the grid, or is the jester, contributes nothing: the
    /// jester drives nobody, which is the whole point of it.</summary>
    private int Known(int cols, int rows, int jester, int[] counts, int row, int col)
    {
        if (row < 0 || row >= rows || col < 0 || col >= cols)
        {
            return 0;
        }

        int cell = RjcGrid.At(cols, row, col);
        if (cell == jester)
        {
            return 0;
        }

        return counts[cell];
    }

    /// <summary>Apply the candidate through the REAL effect table. The chase derives a
    /// candidate from the equations; this is what proves the candidate is a solution.</summary>
    private bool Verifies(int[][] effects, int[] counts, int[] want)
    {
        int cells = counts.Length;
        int[] delta = new int[cells];
        for (int i = 0; i < cells; i++)
        {
            int taps = counts[i];
            if (taps == 0)
            {
                continue;
            }

            int[] row = effects[i];
            for (int j = 0; j < cells; j++)
            {
                if (row[j] == 0)
                {
                    continue;
                }

                delta[j] = (delta[j] + row[j] * taps) & 3;
            }
        }

        for (int i = 0; i < cells; i++)
        {
            if (delta[i] != want[i])
            {
                return false;
            }
        }

        return true;
    }

    private int Sum(int[] counts)
    {
        int sum = 0;
        for (int i = 0; i < counts.Length; i++)
        {
            sum = sum + counts[i];
        }

        return sum;
    }

    /// <summary>
    /// The next tap to hand out along the optimal line, given where the dials are NOW.
    /// Recomputed against the live board rather than replayed from a stored list, so a hint
    /// stays correct however the player has been turning things. Returns -1 when the board
    /// is already solved or cannot be.
    /// </summary>
    public static int NextHelpfulTap(RjcChamberSpec spec, int[] rotation)
    {
        RjcSolver solver = new RjcSolver().Run(spec.Cols, spec.Rows, spec.Jester, rotation, spec.Target);
        if (!solver.Solved || solver.Par <= 0)
        {
            return -1;
        }

        for (int i = 0; i < solver.Optimal.Length; i++)
        {
            if (solver.Optimal[i] > 0)
            {
                return i;
            }
        }

        return -1;
    }
}
