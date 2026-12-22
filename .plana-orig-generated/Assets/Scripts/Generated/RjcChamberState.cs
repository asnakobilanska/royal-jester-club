/// <summary>
/// One attempt at one chamber, while it is being played: where every dial stands, what is
/// left of the move budget, which phase the door is in and how far the ward sequence has
/// been struck.
///
/// It holds the RULES and nothing else - no RectTransform, no sprite, no coroutine - so the
/// same object that drives the screen can be stepped thousands of times in a headless sweep
/// to prove that a drawn chamber is really winnable inside its budget.
///
/// Phases are a plain ladder: Dials (turn the court to match the seal) raises Wards (strike
/// the door crests in key order) which raises Won. Lost is reachable only from running the
/// budget out - nothing here drains on its own, so a court left untouched stays playable
/// for as long as anyone cares to look at it.
/// </summary>
public sealed class RjcChamberState
{
    public static int PhaseDials { get; } = 0;

    public static int PhaseWards { get; } = 1;

    public static int PhaseWon { get; } = 2;

    public static int PhaseLost { get; } = 3;

    public RjcChamberSpec Spec { get; private set; }

    public int[] Rotation { get; private set; }

    public int Phase { get; private set; }

    public int MovesUsed { get; private set; }

    public int NudgesLeft { get; private set; }

    public int RecallsLeft { get; private set; }

    /// <summary>How many door crests have been struck correctly so far this sequence.</summary>
    public int WardProgress { get; private set; }

    /// <summary>True on the strike that was out of key order, cleared by the next strike.</summary>
    public bool LastStrikeWrong { get; private set; }

    private int[][] _effects;

    public int MovesLeft
    {
        get
        {
            int left = this.Spec.Budget - this.MovesUsed;
            return left < 0 ? 0 : left;
        }
    }

    public bool Over
    {
        get { return this.Phase == PhaseWon || this.Phase == PhaseLost; }
    }

    public int Crowns
    {
        get { return this.Phase == PhaseWon ? this.Spec.CrownsFor(this.MovesUsed) : 0; }
    }

    public RjcChamberState Init(RjcChamberSpec spec)
    {
        this.Spec = spec;
        this._effects = spec.BuildEffects();
        this.Rotation = RjcGrid.Copy(spec.Start);
        this.Phase = PhaseDials;
        this.MovesUsed = 0;
        this.NudgesLeft = RjcConfig.NudgeCharges;
        this.RecallsLeft = spec.KeyStripDims ? RjcConfig.RecallCharges : 0;
        this.WardProgress = 0;
        this.LastStrikeWrong = false;
        return this;
    }

    public int[][] Effects
    {
        get { return this._effects; }
    }

    public bool Matched(int index)
    {
        return this.Rotation[index] == this.Spec.Target[index];
    }

    public bool Sealed
    {
        get
        {
            for (int i = 0; i < this.Rotation.Length; i++)
            {
                if (!this.Matched(i))
                {
                    return false;
                }
            }

            return true;
        }
    }

    public int MatchedCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < this.Rotation.Length; i++)
            {
                if (this.Matched(i))
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>The dial the player may still turn. False once the court is sealed, because
    /// from then on the door, not the court, is what answers a tap.</summary>
    public bool CanTurn
    {
        get { return this.Phase == PhaseDials; }
    }

    /// <summary>
    /// Turn one dial. Charged against the budget unless the Herald or the Nudge is paying,
    /// which is how a hint can be free of the player while still being spent from somewhere.
    /// </summary>
    public void Turn(int index, bool charged)
    {
        if (this.Phase != PhaseDials)
        {
            return;
        }

        RjcGrid.ApplyTap(this.Rotation, this._effects, index);
        this.Settle();
        if (charged)
        {
            this.Spend(1);
        }
    }

    /// <summary>The Nudge buys one tap along a proven optimal line for two moves.</summary>
    public int Nudge()
    {
        if (this.Phase != PhaseDials || this.NudgesLeft <= 0 || this.MovesLeft < RjcConfig.NudgeCost)
        {
            return -1;
        }

        int tap = RjcSolver.NextHelpfulTap(this.Spec, this.Rotation);
        if (tap < 0)
        {
            return -1;
        }

        this.NudgesLeft = this.NudgesLeft - 1;
        RjcGrid.ApplyTap(this.Rotation, this._effects, tap);
        this.Settle();
        this.Spend(RjcConfig.NudgeCost);
        return tap;
    }

    /// <summary>RECALL re-lights the key strip for a moment, and costs one move to do it.</summary>
    public bool Recall()
    {
        if (this.Phase != PhaseWards || this.RecallsLeft <= 0 || this.MovesLeft < 1)
        {
            return false;
        }

        this.RecallsLeft = this.RecallsLeft - 1;
        this.Spend(1);
        return true;
    }

    /// <summary>
    /// Strike one door crest. In key order it slides a bolt; out of order it costs a move
    /// and the sequence starts again, which is the whole reason the strip is worth reading.
    /// </summary>
    public bool Strike(int door)
    {
        if (this.Phase != PhaseWards)
        {
            return false;
        }

        if (this.Spec.WardOrder[this.WardProgress] == door)
        {
            this.LastStrikeWrong = false;
            this.WardProgress = this.WardProgress + 1;
            if (this.WardProgress >= this.Spec.WardOrder.Length)
            {
                this.Phase = PhaseWon;
            }

            return true;
        }

        this.LastStrikeWrong = true;
        this.WardProgress = 0;
        if (this.MovesLeft > 0)
        {
            this.Spend(1);
        }

        return false;
    }

    /// <summary>True while door crest <paramref name="door"/> is lit by this sequence.</summary>
    public bool WardLit(int door)
    {
        for (int k = 0; k < this.WardProgress; k++)
        {
            if (this.Spec.WardOrder[k] == door)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The Herald turns one dial along the optimal line, or strikes the next ward,
    /// free of the budget. It is a capture safety net, so it always moves the board on.</summary>
    public int HeraldStep()
    {
        if (this.Phase == PhaseDials)
        {
            int tap = RjcSolver.NextHelpfulTap(this.Spec, this.Rotation);
            if (tap < 0)
            {
                this.Settle();
                return -1;
            }

            this.Turn(tap, false);
            return tap;
        }

        if (this.Phase == PhaseWards)
        {
            int door = this.Spec.WardOrder[this.WardProgress];
            this.Strike(door);
            return door;
        }

        return -1;
    }

    private void Spend(int moves)
    {
        this.MovesUsed = this.MovesUsed + moves;
        if (this.MovesUsed >= this.Spec.Budget && this.Phase == PhaseDials)
        {
            this.Phase = PhaseLost;
        }
    }

    private void Settle()
    {
        if (this.Phase != PhaseDials)
        {
            return;
        }

        if (!this.Sealed)
        {
            return;
        }

        this.Phase = PhaseWards;
        this.WardProgress = 0;
        this.LastStrikeWrong = false;
    }
}
