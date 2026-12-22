/// <summary>
/// The shape of a dial court and the linkage that binds it.
///
/// The whole puzzle is one idea: turning a dial turns its orthogonal neighbours the other
/// way. Everything else in this file is that sentence written so the rest of the game can
/// ask questions about it without re-deriving it - the views, the generator, the solver and
/// the idle backstop all read the linkage from here, so none of them can disagree about
/// what a tap does.
///
/// A JESTER dial is the one exception, and it is cut BOTH ways: it drives nobody and nobody
/// drives it. That is what makes it the only way out of a parity trap the plain linkage
/// cannot resolve - with every dial coupled, some remainders are simply unreachable.
///
/// No engine type is named anywhere in this file, so the rules layer can be compiled and
/// run outside Unity to prove that what it generates is solvable.
/// </summary>
public static class RjcGrid
{
    /// <summary>A dial's rotation is one of four quarter turns.</summary>
    public static int Steps { get; } = 4;

    public static int Cells(int cols, int rows)
    {
        return cols * rows;
    }

    public static int Column(int cols, int index)
    {
        return index % cols;
    }

    public static int Row(int cols, int index)
    {
        return index / cols;
    }

    public static int At(int cols, int row, int column)
    {
        return row * cols + column;
    }

    /// <summary>
    /// The orthogonal neighbours of one dial, written into <paramref name="buffer"/> (which
    /// must hold at least four), with the count returned. A buffer rather than a fresh array
    /// because the solver asks this question a few hundred thousand times per chamber.
    /// </summary>
    public static int Neighbours(int cols, int rows, int index, int[] buffer)
    {
        int row = Row(cols, index);
        int column = Column(cols, index);
        int count = 0;
        if (row > 0)
        {
            buffer[count] = index - cols;
            count++;
        }

        if (row < rows - 1)
        {
            buffer[count] = index + cols;
            count++;
        }

        if (column > 0)
        {
            buffer[count] = index - 1;
            count++;
        }

        if (column < cols - 1)
        {
            buffer[count] = index + 1;
            count++;
        }

        return count;
    }

    /// <summary>
    /// The effect table of a court: for dial i, Row i of the table holds the change ONE tap
    /// on i makes to every dial, already reduced to 0..3. Built once and then read, because
    /// it is the single statement of the linkage that the generator, the solver and the live
    /// board all share.
    /// </summary>
    public static int[][] BuildEffects(int cols, int rows, int jester)
    {
        int cells = Cells(cols, rows);
        int[][] effects = new int[cells][];
        int[] buffer = new int[4];
        for (int i = 0; i < cells; i++)
        {
            int[] row = new int[cells];
            row[i] = 1;
            if (i != jester)
            {
                int count = Neighbours(cols, rows, i, buffer);
                for (int k = 0; k < count; k++)
                {
                    int j = buffer[k];
                    if (j == jester)
                    {
                        continue;
                    }

                    row[j] = 3;
                }
            }

            effects[i] = row;
        }

        return effects;
    }

    /// <summary>One tap on <paramref name="index"/>, applied to a live rotation array.</summary>
    public static void ApplyTap(int[] rotation, int[][] effects, int index)
    {
        int[] row = effects[index];
        for (int i = 0; i < rotation.Length; i++)
        {
            if (row[i] == 0)
            {
                continue;
            }

            rotation[i] = (rotation[i] + row[i]) & 3;
        }
    }

    /// <summary>
    /// The INVERSE of one tap, which is what a scramble is made of.
    ///
    /// Worth being precise about, because getting it backwards is silent: applying the taps
    /// of an intended solution to a solved court does NOT make that solution solve it - it
    /// makes the solution the opposite turn on every dial, three times the cost. Undoing the
    /// planned taps is what leaves the planned taps as the way back.
    /// </summary>
    public static void ApplyUntap(int[] rotation, int[][] effects, int index)
    {
        int[] row = effects[index];
        for (int i = 0; i < rotation.Length; i++)
        {
            if (row[i] == 0)
            {
                continue;
            }

            rotation[i] = (rotation[i] - row[i]) & 3;
        }
    }

    /// <summary>The remainder between where the dials are and where the seal wants them.</summary>
    public static int[] Difference(int[] from, int[] to)
    {
        int[] diff = new int[from.Length];
        for (int i = 0; i < from.Length; i++)
        {
            diff[i] = (to[i] - from[i]) & 3;
        }

        return diff;
    }

    public static int[] Copy(int[] source)
    {
        int[] clone = new int[source.Length];
        for (int i = 0; i < source.Length; i++)
        {
            clone[i] = source[i];
        }

        return clone;
    }

    public static bool Same(int[] left, int[] right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

        for (int i = 0; i < left.Length; i++)
        {
            if (left[i] != right[i])
            {
                return false;
            }
        }

        return true;
    }
}
