using UnityEngine;

/// <summary>
/// The Chamber: the screen the game is actually played on, and the one place where the
/// rules, the art and the finger all meet.
///
/// It owns a chamber from the moment the panel is activated until it is left. Entering is
/// always a fresh forge - the app bumps its attempt counter first - so the same chamber
/// opened twice is two different boards with the same budget, which is the whole point of
/// generating them rather than writing them down.
///
/// Three things here exist for reasons that are not about play, and are worth knowing before
/// changing any of them:
///
/// * The board is rebuilt, not reused. A court that changes shape between chambers cannot be
///   repainted in place without a path that forgets one of its pieces.
/// * Nothing drains. There is no timer and no meter, so a chamber left alone stays playable
///   indefinitely and a review capture can never open on a result card.
/// * The Court Herald turns one dial by itself after a long first silence, then on a shorter
///   beat. It is a safety net for a blind capture walk, not a feature: it moves the board ONE
///   step at a time, so even an untouched run shows gameplay for well over a minute before it
///   resolves, and it stands down entirely while the pause card is open.
/// </summary>
public sealed class RjcGameView : MonoBehaviour
{
    private const float TurnLockPad = 0.06f;
    private const float DoorOpenSeconds = 0.5f;
    private const float WinHold = 0.42f;

    private RectTransform _frame;
    private RectTransform _court;
    private RjcChamberState _state;
    private RjcDialView[] _dials;
    private RjcSealView _seal;
    private RjcWardStrip _strip;
    private RjcDoorView _door;
    private RjcHudView _hud;
    private RjcModal _pause;
    private RjcKey[] _dialKeys;
    private bool _busy;
    private bool _finished;
    private bool _stripLit;
    private float _idleClock;
    private float _heraldWait;
    private float _stripClock;
    private float _recallClock;

    private void OnEnable()
    {
        this.StartChamber();
    }

    private void OnDisable()
    {
        this.ReleaseHooks();
    }

    private void Update()
    {
        this.TickKeyStrip();
        this.TickHerald();
    }

    // -- building -----------------------------------------------------------

    private void StartChamber()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        this._finished = false;
        this._busy = false;
        this._state = new RjcChamberState().Init(RjcChamberForge.Build(app.PendingChamber, app.Attempt));
        this.LogChamber();
        this.BuildBoard();
        this.ArmIdle(RjcConfig.HeraldFirstWait);
        this.Repaint();
        this.PlayIntro();
    }

    private void BuildBoard()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RjcTouch touch = RjcTouch.Instance;
        if (touch != null)
        {
            touch.UnregisterUnder(root);
        }

        RjcUi.Clear(root);
        RectTransform back = RjcUi.Stretch(root, "ChamberBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = RjcUi.Stretch(root, "ChamberWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.66f));

        // Two low brazier glows, one each side of the court, breathing on a slow cycle. They
        // are the only thing moving on an untouched chamber, which is what keeps a still
        // screen from reading as a frozen one.
        this.BuildBrazier(root, -420f);
        this.BuildBrazier(root, 420f);

        RectTransform frame = RjcUi.Frame(root);
        this._frame = frame;
        bool left = RjcStore.LeftHanded;

        this.BuildTopBar(frame, left);
        this._door = new RjcDoorView().Init(frame, this._state.Spec, door => this.OnStrike(door));
        this._strip = new RjcWardStrip().Init(frame, this._state.Spec,
            RjcConfig.StripTop + RjcConfig.StripHeight * 0.5f);
        this._seal = new RjcSealView().Init(frame, this._state.Spec,
            RjcConfig.SealTop + RjcConfig.SealHeight * 0.5f);
        this.BuildCourt(frame);
        this._hud = new RjcHudView().Init(frame, left, this._state.Spec.KeyStripDims,
            () => this.OnNudge(), () => this.OnRecall());
        this._pause = new RjcModal().Init(root);
        this.BindHooks();
    }

    /// <summary>
    /// A low brazier glow beside the court, centred on the panel so a wider screen keeps it
    /// beside the dials rather than off to one side.
    ///
    /// It is deliberately STILL. The review capture decides a screen has finished changing
    /// when two probes in a row come back the same, so a decoration that repaints forever
    /// would make every step of the walk spend its whole settle budget waiting for a glow.
    /// Motion belongs where it says something: the dials, the wards and the loading card.
    /// </summary>
    private void BuildBrazier(RectTransform root, float offsetX)
    {
        RjcArt art = RjcArt.Instance;
        float offsetDown = RjcConfig.CourtCentreY + 210f - RjcConfig.CanvasHeight * 0.5f;
        RectTransform glow = RjcUi.Local(root, "Brazier", offsetX, offsetDown, 520f, 520f);
        RjcUi.Plate(glow, art == null ? null : art.Plate, RjcPalette.WithAlpha(RjcPalette.Violet, 0.14f), 260f);
        RectTransform core = RjcUi.Local(glow, "BrazierCore", 0f, 0f, 260f, 260f);
        RjcUi.Plate(core, art == null ? null : art.Plate, RjcPalette.WithAlpha(RjcPalette.Crimson, 0.18f), 130f);
    }

    /// <summary>The top bar reuses one slot for leaving and one for pausing, mirrored with
    /// the rest of the controls when the court hand is set to left.</summary>
    private void BuildTopBar(RectTransform frame, bool leftHanded)
    {
        RjcArt art = RjcArt.Instance;
        float y = RjcConfig.BarTop + RjcConfig.BarHeight * 0.5f;
        float homeX = leftHanded ? RjcConfig.CanvasWidth - RjcConfig.IconKeyInset : RjcConfig.IconKeyInset;
        float pauseX = leftHanded ? RjcConfig.IconKeyInset : RjcConfig.CanvasWidth - RjcConfig.IconKeyInset;

        RectTransform home = RjcUi.At(frame, "HomeKey", homeX, y, RjcConfig.IconKeySize, RjcConfig.IconKeySize);
        RjcWidgets.IconKey(home, art == null ? null : art.IconHome, 0, () => this.OnLeave());

        RectTransform pause = RjcUi.At(frame, "PauseKey", pauseX, y, RjcConfig.IconKeySize, RjcConfig.IconKeySize);
        RjcWidgets.IconKey(pause, art == null ? null : art.IconPause, 0, () => this.OnPause());
    }

    /// <summary>
    /// The dial court. Every size comes from the band the layout gives it and the shape of
    /// the chamber, never from a written-down figure, so a six-dial court and a nine-dial
    /// one both sit inside the same space on the same phone.
    /// </summary>
    private void BuildCourt(RectTransform frame)
    {
        RjcChamberSpec spec = this._state.Spec;
        float cell = RjcConfig.CellSize(spec.Cols, spec.Rows);
        float dial = cell * RjcConfig.DialShare;
        this._court = RjcUi.At(frame, "Court", RjcConfig.CanvasHalf, RjcConfig.CourtCentreY,
            cell * spec.Cols, cell * spec.Rows);

        this._dials = new RjcDialView[spec.Cells];
        this._dialKeys = new RjcKey[spec.Cells];
        for (int i = 0; i < spec.Cells; i++)
        {
            int captured = i;
            float x = RjcConfig.DialX(spec.Cols, spec.Rows, i) - (RjcConfig.CanvasHalf - cell * spec.Cols * 0.5f);
            float y = RjcConfig.DialY(spec.Cols, spec.Rows, i) - (RjcConfig.CourtCentreY - cell * spec.Rows * 0.5f);
            RjcDialView view = new RjcDialView().Init(this._court, i, x, y, dial, spec.Sigil[i], i == spec.Jester);
            view.SetRotation(this._state.Rotation[i]);
            this._dials[i] = view;
            this._dialKeys[i] = new RjcKey().Init(view.Rect,
                RjcWidgets.HitArea(view.Rect, 0, () => this.OnDial(captured)), null, null,
                RjcPalette.Gold, RjcPalette.Cream, RjcPalette.Spent, RjcPalette.SpentText);
        }
    }

    // -- input --------------------------------------------------------------

    /// <summary>The press hooks are what make the linkage preview possible: the router tells
    /// this screen which rect a finger went down on, and the ghosts follow the finger rather
    /// than the tap.</summary>
    private void BindHooks()
    {
        RjcTouch touch = RjcTouch.Instance;
        if (touch == null)
        {
            return;
        }

        touch.PressHook = rect => this.OnPressed(rect);
        touch.ReleaseHook = rect => this.OnReleased(rect);
    }

    private void ReleaseHooks()
    {
        RjcTouch touch = RjcTouch.Instance;
        if (touch == null)
        {
            return;
        }

        touch.ClearHooks();
    }

    private void OnPressed(RectTransform rect)
    {
        this.ArmIdle(RjcConfig.HeraldRepeat);
        if (!RjcStore.LinkagePreview || this._state == null || !this._state.CanTurn)
        {
            return;
        }

        int index = this.DialAt(rect);
        if (index < 0)
        {
            return;
        }

        this.ShowLinkage(index);
    }

    private void OnReleased(RectTransform rect)
    {
        this.HideLinkage();
    }

    private int DialAt(RectTransform rect)
    {
        if (this._dials == null || rect == null)
        {
            return -1;
        }

        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] != null && ReferenceEquals(this._dials[i].Rect, rect))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>Show which way every dial this tap would move is going to go. The jester
    /// dial shows only its own chevron, which is the rule it exists to break.</summary>
    private void ShowLinkage(int index)
    {
        int[] effects = this._state.Effects[index];
        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] == null)
            {
                continue;
            }

            int change = effects[i];
            int mode = RjcDialView.GhostNone;
            if (change == 1)
            {
                mode = RjcDialView.GhostForward;
            }
            else if (change == 3)
            {
                mode = RjcDialView.GhostBack;
            }

            this._dials[i].ShowGhost(mode);
        }
    }

    private void HideLinkage()
    {
        if (this._dials == null)
        {
            return;
        }

        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] != null)
            {
                this._dials[i].ShowGhost(RjcDialView.GhostNone);
            }
        }
    }

    private void OnDial(int index)
    {
        if (this._busy || this._state == null || !this._state.CanTurn)
        {
            return;
        }

        this.HideLinkage();
        this.ArmIdle(RjcConfig.HeraldRepeat);
        this.ApplyTurn(index, true);
    }

    /// <summary>One turn: the rules move first, then the art is told to catch up, and input
    /// is held until it has. Letting a second tap land mid-turn is how a board and its
    /// picture come apart.</summary>
    private void ApplyTurn(int index, bool charged)
    {
        int[] before = RjcGrid.Copy(this._state.Rotation);
        this._state.Turn(index, charged);
        this._busy = true;
        this.StartCoroutine(this.RunTurn(before));
    }

    private System.Collections.IEnumerator RunTurn(int[] before)
    {
        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] == null || before[i] == this._state.Rotation[i])
            {
                continue;
            }

            this.StartCoroutine(this._dials[i].Turn(this._state.Rotation[i], RjcConfig.TurnSeconds));
        }

        yield return new WaitForSecondsRealtime(RjcConfig.TurnSeconds + TurnLockPad);
        this._busy = false;
        this.Repaint();
        this.CheckOutcome();
    }

    private void OnStrike(int door)
    {
        if (this._busy || this._state == null || this._state.Phase != RjcChamberState.PhaseWards)
        {
            return;
        }

        this.ArmIdle(RjcConfig.HeraldRepeat);
        bool right = this._state.Strike(door);
        this.Repaint();
        if (!right && this._strip != null)
        {
            this.StartCoroutine(RjcUi.Shake(this._strip.Rect, 22f, 0.3f));
        }

        this.CheckOutcome();
    }

    private void OnNudge()
    {
        if (this._busy || this._state == null)
        {
            return;
        }

        this.ArmIdle(RjcConfig.HeraldRepeat);
        int tap = this._state.Nudge();
        if (tap < 0)
        {
            return;
        }

        this._busy = true;
        this.StartCoroutine(this.RunNudge(tap));
    }

    /// <summary>The Nudge has already been applied to the rules when this runs, so the art is
    /// simply told where every dial ended up.</summary>
    private System.Collections.IEnumerator RunNudge(int tap)
    {
        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] != null)
            {
                this._dials[i].SetRotation(this._state.Rotation[i]);
            }
        }

        if (this._dials[tap] != null)
        {
            yield return RjcUi.Punch(this._dials[tap].Rect, 0.14f, RjcConfig.PunchSeconds);
        }

        this._busy = false;
        this.Repaint();
        this.CheckOutcome();
    }

    private void OnRecall()
    {
        if (this._state == null || !this._state.Recall())
        {
            return;
        }

        this.ArmIdle(RjcConfig.HeraldRepeat);
        this._recallClock = RjcConfig.RecallSeconds;
        this.SetStripLit(true);
        this.Repaint();
    }

    // -- the key strip ------------------------------------------------------

    /// <summary>From the fourth chamber the strip fades a few seconds after the door wakes,
    /// and RECALL buys it back for a moment. Earlier chambers keep it lit for good, so the
    /// order can be learned before it has to be held.</summary>
    private void TickKeyStrip()
    {
        if (this._state == null || this._strip == null || this._finished)
        {
            return;
        }

        if (this._recallClock > 0f)
        {
            this._recallClock -= Time.unscaledDeltaTime;
            if (this._recallClock <= 0f)
            {
                this.SetStripLit(false);
            }

            return;
        }

        if (!this._state.Spec.KeyStripDims || this._state.Phase != RjcChamberState.PhaseWards)
        {
            return;
        }

        if (!this._stripLit)
        {
            return;
        }

        this._stripClock += Time.unscaledDeltaTime;
        if (this._stripClock < RjcConfig.KeyStripDimAfter)
        {
            return;
        }

        this.SetStripLit(false);
    }

    private void SetStripLit(bool lit)
    {
        this._stripLit = lit;
        this._stripClock = 0f;
        if (this._strip != null)
        {
            this._strip.SetLit(lit);
        }
    }

    // -- the Court Herald ---------------------------------------------------

    private void ArmIdle(float wait)
    {
        this._idleClock = 0f;
        this._heraldWait = wait;
    }

    /// <summary>
    /// The safety net. It waits a long first silence - longer than a review walk takes to
    /// land its first gameplay frame - and then moves the board ONE step on a slower beat.
    /// It stands down entirely while the pause card is open, and never while a turn is still
    /// being drawn.
    /// </summary>
    private void TickHerald()
    {
        if (this._state == null || this._finished || this._busy)
        {
            return;
        }

        if (this._pause != null && this._pause.Open)
        {
            return;
        }

        this._idleClock += Time.unscaledDeltaTime;
        if (this._idleClock < this._heraldWait)
        {
            return;
        }

        this.ArmIdle(RjcConfig.HeraldRepeat);
        this.HeraldStep();
    }

    /// <summary>
    /// One Herald move, taken by the RULES and then shown. It deliberately calls the same
    /// step the headless proof drives, so "an untouched chamber always finishes" is a fact
    /// about the shipped code rather than about a second copy of it that only runs here.
    /// </summary>
    private void HeraldStep()
    {
        bool turning = this._state.Phase == RjcChamberState.PhaseDials;
        if (!turning)
        {
            this.SetStripLit(true);
            this._recallClock = RjcConfig.RecallSeconds;
        }

        int[] before = RjcGrid.Copy(this._state.Rotation);
        int moved = this._state.HeraldStep();
        if (moved < 0)
        {
            return;
        }

        if (turning)
        {
            this._busy = true;
            this.StartCoroutine(this.RunTurn(before));
            return;
        }

        this.Repaint();
        this.CheckOutcome();
    }

    // -- painting and outcome -----------------------------------------------

    private void Repaint()
    {
        if (this._state == null)
        {
            return;
        }

        for (int i = 0; i < this._dials.Length; i++)
        {
            if (this._dials[i] != null)
            {
                this._dials[i].SetMatched(this._state.Matched(i));
            }
        }

        if (this._seal != null)
        {
            this._seal.Paint(this._state);
        }

        if (this._strip != null)
        {
            this._strip.Paint(this._state);
        }

        if (this._door != null)
        {
            this._door.Paint(this._state);
            this._door.SetAwake(this._state.Phase == RjcChamberState.PhaseWards);
        }

        if (this._hud != null)
        {
            this._hud.Paint(this._state);
        }

        this.SetDialsUsable(this._state.CanTurn);
    }

    private void SetDialsUsable(bool usable)
    {
        if (this._dialKeys == null)
        {
            return;
        }

        for (int i = 0; i < this._dialKeys.Length; i++)
        {
            if (this._dialKeys[i] != null && this._dialKeys[i].Button != null)
            {
                this._dialKeys[i].Button.interactable = usable;
            }
        }
    }

    private void CheckOutcome()
    {
        if (this._finished || this._state == null)
        {
            return;
        }

        if (this._state.Phase == RjcChamberState.PhaseWon)
        {
            this._finished = true;
            this.StartCoroutine(this.RunWin());
            return;
        }

        if (this._state.Phase == RjcChamberState.PhaseLost)
        {
            this._finished = true;
            this.StartCoroutine(this.RunLose());
        }
    }

    private System.Collections.IEnumerator RunWin()
    {
        int crowns = this._state.Crowns;
        RjcChamberSpec spec = this._state.Spec;
        RjcStore.RecordWin(spec.Chamber, crowns);
        this.LogOutcome(true, crowns);
        if (this._strip != null)
        {
            yield return RjcUi.Punch(this._strip.Rect, 0.1f, RjcConfig.PunchSeconds);
        }

        if (this._door != null)
        {
            yield return this._door.Open(DoorOpenSeconds);
        }

        yield return new WaitForSecondsRealtime(WinHold);
        this.Finish(true, crowns);
    }

    private System.Collections.IEnumerator RunLose()
    {
        this.LogOutcome(false, 0);
        if (this._seal != null)
        {
            this._seal.Drain();
        }

        yield return RjcUi.Shake(this._court, 26f, 0.34f);
        yield return new WaitForSecondsRealtime(WinHold);
        this.Finish(false, 0);
    }

    /// <summary>Record the outcome BEFORE the result panel is shown, so the card is already
    /// correct on the very first frame anyone sees of it.</summary>
    private void Finish(bool win, int crowns)
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        RjcChamberSpec spec = this._state.Spec;
        app.RecordResult(win, spec.Chamber, this._state.MovesUsed, spec.Par, crowns);
        app.OpenResult();
    }

    // -- the pause card -----------------------------------------------------

    private void OnPause()
    {
        if (this._pause == null || this._state == null || this._finished)
        {
            return;
        }

        this.HideLinkage();
        this._pause.Show(RjcConfig.Paused, this.PauseLine(),
            RjcConfig.Resume, () => this.OnResume(),
            RjcConfig.Menu, () => this.OnLeave());
    }

    private string PauseLine()
    {
        return RjcConfig.Chamber + " " + this._state.Spec.Chamber.ToString()
            + " - " + this._state.MovesLeft.ToString() + " MOVES LEFT";
    }

    private void OnResume()
    {
        if (this._pause == null)
        {
            return;
        }

        this._pause.Hide();
        this.ArmIdle(RjcConfig.HeraldRepeat);
    }

    private void OnLeave()
    {
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        if (this._pause != null)
        {
            this._pause.Hide();
        }

        app.OpenMenu();
    }

    // -- entry ---------------------------------------------------------------

    private void PlayIntro()
    {
        this.StopAllCoroutines();
        this.SetStripLit(true);
        this.StartCoroutine(RjcUi.SlideIn(this._frame, RjcUi.Group(this.gameObject), 34f, RjcConfig.FadeSeconds));
    }

    private void LogChamber()
    {
        {
#if B_LOGS
            {
                RjcChamberSpec spec = this._state.Spec;
                Debug.Log("[chamber] " + spec.Chamber.ToString() + " court=" + spec.Cols.ToString() + "x"
                    + spec.Rows.ToString() + " par=" + spec.Par.ToString() + " budget=" + spec.Budget.ToString()
                    + " wards=" + spec.Wards.ToString() + " written=" + spec.Written.ToString());
            }
#endif
        }
    }

    private void LogOutcome(bool win, int crowns)
    {
        {
#if B_LOGS
            {
                Debug.Log("[chamber] end win=" + win.ToString() + " moves=" + this._state.MovesUsed.ToString()
                    + " par=" + this._state.Spec.Par.ToString() + " crowns=" + crowns.ToString());
            }
#endif
        }
    }
}
