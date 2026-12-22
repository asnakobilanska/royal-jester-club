/// <summary>
/// The written seal the forge falls back to when twenty drawn courts in a row miss the band
/// of a chamber. It exists so there is never a run without a chamber to open; it is not the
/// game, and the headless sweep of the rules layer reports how often it is reached precisely
/// so that "available" is never mistaken for "used".
///
/// The pattern is a diagonal sweep rather than a flat one: every dial wants a different
/// quarter turn from the one beside it, so even the guarantee has a seal worth reading.
/// </summary>
public static class RjcFallback
{
    public static int[] Target(int cells)
    {
        int[] target = new int[cells];
        for (int i = 0; i < cells; i++)
        {
            target[i] = (i * 3 + 1) & 3;
        }

        return target;
    }
}
