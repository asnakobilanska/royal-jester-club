/// <summary>
/// Where a chamber comes from. Nothing here is a written-out board: the forge draws the
/// seal, the crowns and the scramble from one seed per attempt, so two runs at the same
/// chamber differ in the pattern to read, in the crowns on the dials and in the ward order -
/// not only in a number on the HUD.
///
/// Solvable BY CONSTRUCTION, then proven EXACTLY. The scramble is a set of legal taps
/// applied to an already-solved court, so a solution always exists; the solver then sweeps
/// the whole space to find the true par, which is what the crown rating is measured against.
/// A drawn court is kept only when that par lands in the band of its chamber and enough
/// dials actually have to move; after twenty refusals the written court is used instead,
/// which is a guarantee and never the game.
///
/// Chamber one is deliberately position-stable: its scramble is one tap on each top-row
/// dial, so the line that opens it is always those three dials - in any order, since taps
/// commute - while its seal, crowns and starting rotations still change with the attempt.
/// That is what makes a first chamber teachable without making it the same picture twice.
/// </summary>
public static class RjcChamberForge
{
    public static RjcChamberSpec Build(int chamber, int attempt)
    {
        int clamped = chamber < 1 ? 1 : (chamber > RjcConfig.ChamberCount ? RjcConfig.ChamberCount : chamber);
        int band = clamped - 1;
        int cols = RjcConfig.Cols;
        int rows = RjcConfig.RowsFor(clamped);
        int jester = RjcConfig.HasJester(clamped) ? RjcConfig.JesterCell(cols, rows) : -1;
        int[][] effects = RjcGrid.BuildEffects(cols, rows, jester);
        int seed = (clamped * 7919) ^ ((attempt + 1) * 104729);
        System.Random rng = new System.Random(seed);

        for (int tries = 0; tries < RjcConfig.ForgeTries; tries++)
        {
            RjcChamberSpec drawn = TryDraw(clamped, cols, rows, jester, effects, rng, band);
            if (drawn != null)
            {
                return drawn;
            }
        }

        return Written(clamped, cols, rows, jester, effects, rng, band);
    }

    private static RjcChamberSpec TryDraw(int chamber, int cols, int rows, int jester,
                                          int[][] effects, System.Random rng, int band)
    {
        int cells = RjcGrid.Cells(cols, rows);
        int[] target = DrawTarget(cells, rng);
        int[] start = RjcGrid.Copy(target);
        if (chamber == 1)
        {
            ScrambleTopRow(start, effects, cols);
        }
        else
        {
            ScrambleRandom(start, effects, cells, RjcConfig.ScrambleDepth(band), rng);
        }

        RjcSolver solver = new RjcSolver().Run(cols, rows, jester, effects, start, target);
        if (!Acceptable(chamber, solver, start, target, band))
        {
            return null;
        }

        return Assemble(chamber, cols, rows, jester, start, target, solver, rng, band, false);
    }

    private static RjcChamberSpec Written(int chamber, int cols, int rows, int jester,
                                          int[][] effects, System.Random rng, int band)
    {
        int cells = RjcGrid.Cells(cols, rows);
        int[] target = RjcFallback.Target(cells);
        int[] start = RjcGrid.Copy(target);
        ScrambleWritten(start, effects, cells, RjcConfig.ScrambleDepth(band));
        RjcSolver solver = new RjcSolver().Run(cols, rows, jester, effects, start, target);
        return Assemble(chamber, cols, rows, jester, start, target, solver, rng, band, true);
    }

    private static RjcChamberSpec Assemble(int chamber, int cols, int rows, int jester,
                                           int[] start, int[] target, RjcSolver solver,
                                           System.Random rng, int band, bool written)
    {
        int cells = RjcGrid.Cells(cols, rows);
        int[] sigil = DrawSigils(cells, rng);
        int wards = RjcConfig.WardsFor(band);
        int[] wardSigil = DrawWardSigils(sigil, wards, rng);
        int[] wardOrder = DrawWardOrder(chamber, wardSigil.Length, rng);
        int par = solver.Par < 1 ? 1 : solver.Par;
        int budget = par + RjcConfig.SlackFor(band);
        return new RjcChamberSpec().Init(chamber, cols, rows, jester, start, target, sigil,
                                         wardSigil, wardOrder, par, budget, written);
    }

    private static bool Acceptable(int chamber, RjcSolver solver, int[] start, int[] target, int band)
    {
        if (!solver.Solved || solver.Par < RjcConfig.MinPar)
        {
            return false;
        }

        if (chamber == 1)
        {
            return solver.Par == RjcConfig.TeachingPar && solver.OptimumCount == 1;
        }

        int depth = RjcConfig.ScrambleDepth(band);
        if (solver.Par < depth - 2 || solver.Par > depth)
        {
            return false;
        }

        return Moving(start, target) >= start.Length - 2;
    }

    private static int Moving(int[] start, int[] target)
    {
        int moving = 0;
        for (int i = 0; i < start.Length; i++)
        {
            if (start[i] != target[i])
            {
                moving++;
            }
        }

        return moving;
    }

    private static int[] DrawTarget(int cells, System.Random rng)
    {
        int[] target = new int[cells];
        for (int i = 0; i < cells; i++)
        {
            target[i] = rng.Next(RjcGrid.Steps);
        }

        return target;
    }

    /// <summary>One crown of each kind first, then the rest drawn freely, then shuffled - so
    /// every sigil the seal can ask for is actually present on the court.</summary>
    private static int[] DrawSigils(int cells, System.Random rng)
    {
        int[] sigil = new int[cells];
        for (int i = 0; i < cells; i++)
        {
            sigil[i] = i < RjcConfig.SigilCount ? i : rng.Next(RjcConfig.SigilCount);
        }

        for (int i = cells - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int swap = sigil[i];
            sigil[i] = sigil[j];
            sigil[j] = swap;
        }

        return sigil;
    }

    /// <summary>Ward crests wear crowns that are actually on the court, and never twice the
    /// same - a key strip with two identical crests would name no order at all.</summary>
    private static int[] DrawWardSigils(int[] sigil, int wards, System.Random rng)
    {
        int[] pool = new int[RjcConfig.SigilCount];
        int size = 0;
        for (int i = 0; i < sigil.Length; i++)
        {
            bool seen = false;
            for (int k = 0; k < size; k++)
            {
                if (pool[k] == sigil[i])
                {
                    seen = true;
                }
            }

            if (!seen)
            {
                pool[size] = sigil[i];
                size++;
            }
        }

        for (int i = size - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int swap = pool[i];
            pool[i] = pool[j];
            pool[j] = swap;
        }

        int count = wards > size ? size : wards;
        int[] crests = new int[count];
        for (int i = 0; i < count; i++)
        {
            crests[i] = pool[i];
        }

        return crests;
    }

    /// <summary>The teaching chambers keep the key order left to right so the strip can be
    /// read before it has to be trusted; from chamber four on it is drawn.</summary>
    private static int[] DrawWardOrder(int chamber, int wards, System.Random rng)
    {
        int[] order = new int[wards];
        for (int i = 0; i < wards; i++)
        {
            order[i] = i;
        }

        if (chamber <= RjcConfig.FixedWardOrderUntil)
        {
            return order;
        }

        for (int i = wards - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            int swap = order[i];
            order[i] = order[j];
            order[j] = swap;
        }

        return order;
    }

    /// <summary>The teaching court: UNDO one tap on each top-row dial, which leaves exactly
    /// those three taps as the way back. In any order, because taps commute.</summary>
    private static void ScrambleTopRow(int[] state, int[][] effects, int cols)
    {
        for (int c = 0; c < cols; c++)
        {
            RjcGrid.ApplyUntap(state, effects, c);
        }
    }

    private static void ScrambleRandom(int[] state, int[][] effects, int cells, int depth, System.Random rng)
    {
        for (int i = 0; i < depth; i++)
        {
            RjcGrid.ApplyUntap(state, effects, rng.Next(cells));
        }
    }

    /// <summary>The written court walks the dials in a fixed stride, so the fallback is the
    /// same board every time it is reached - a guarantee has to be repeatable, or it is just
    /// another draw.</summary>
    private static void ScrambleWritten(int[] state, int[][] effects, int cells, int depth)
    {
        int at = 0;
        for (int i = 0; i < depth; i++)
        {
            RjcGrid.ApplyUntap(state, effects, at);
            at = (at + 2) % cells;
        }
    }
}
