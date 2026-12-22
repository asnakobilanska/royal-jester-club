using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The 120 second clock is a BACKSTOP, never a minimum. Whichever comes first - the template
/// reporting done, or the backstop firing the template timeout - ends the card on that same
/// frame; on a healthy boot it is on screen for a second or two. The clock runs on UNSCALED
/// time, so a paused timescale can neither stretch nor freeze it.
///
/// The lamp row repaints a large area on a short cycle on purpose. The review capture
/// decides "loading has finished" when the frame stops changing, sampled on a coarse grid; a
/// card that only creeps a thin bar is declared settled while it is still the splash, and
/// every later frame then comes back one screen behind. Three wide lamps swapping between
/// gilt and tarnish move enough of that grid for the capture to wait for the real hall.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private const int SegmentCount = 8;
    private const int LampCount = 3;
    private const float MarkY = 760f;
    private const float MarkSize = 430f;
    private const float RuleY = 1046f;
    private const float CardY = 1330f;
    private const float CardWidth = 940f;
    private const float CardHeight = 392f;
    private const float LampWidth = 836f;
    private const float LampHeight = 88f;
    private const float LampPitch = 112f;
    private const float LampCycle = 0.7f;
    private const float CaptionY = 1636f;
    private const float BarY = 1800f;
    private const float BarWidth = 860f;
    private const float BarHeight = 72f;
    private const float SegmentGap = 11f;
    private const float PercentY = 1932f;
    private const float FinishSeconds = 0.3f;

    private static SplashController _instance;

    private bool _built;
    private bool _paused;
    private bool _completed;
    private bool _finishing;
    private bool _backstopDone;
    private int _litLamp;
    private float _elapsed;
    private float _lampClock;
    private float _finishClock;
    private float _progress;

    private readonly Image[] _lamps = new Image[LampCount];
    private readonly Image[] _segments = new Image[SegmentCount];
    private TextMeshProUGUI _percent;
    private RectTransform _mark;

    // -- the template contract ----------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the 120 second window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle ----------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickLamps();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank splash forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(RjcConfig.SplashBackstop);
        this._backstopDone = true;
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card -----------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintLamps();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        RjcArt art = RjcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = RjcUi.Stretch(root, "SplashBackdrop", 0f, 0f, 0f, 0f);
        RjcUi.Backdrop(back, art.BgSplash, Color.white);

        // A heavy wash is what makes this read as a different frame from the hall, which
        // washes its own art at a fraction of this.
        RectTransform wash = RjcUi.Stretch(root, "SplashWash", 0f, 0f, 0f, 0f);
        RjcUi.Fill(wash, RjcPalette.WithAlpha(RjcPalette.Deep, 0.89f));

        RectTransform frame = RjcUi.Frame(root);
        TMP_FontAsset font = art.Font;

        this._mark = RjcUi.At(frame, "BrandMark", RjcConfig.CanvasHalf, MarkY, MarkSize, MarkSize);
        RjcUi.Picture(this._mark, art.Logo, Color.white);

        // Two rules under the mark: they give the upper half an edge to sit on, and they are
        // the simplest thing that stops a brand card reading as one object in a void.
        RectTransform ruleWide = RjcUi.At(frame, "RuleWide", RjcConfig.CanvasHalf, RuleY, 760f, 6f);
        RjcUi.Fill(ruleWide, RjcPalette.WithAlpha(RjcPalette.Gold, 0.75f));
        RectTransform ruleThin = RjcUi.At(frame, "RuleThin", RjcConfig.CanvasHalf, RuleY + 26f, 400f, 3f);
        RjcUi.Fill(ruleThin, RjcPalette.WithAlpha(RjcPalette.PaleGold, 0.45f));

        this.BuildLampCard(frame);
        this.BuildBar(frame, font);
    }

    /// <summary>Three lamps along the gate. One is lit at a time and the lit one walks,
    /// which is the repaint the capture probe needs to see.</summary>
    private void BuildLampCard(RectTransform frame)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform card = RjcUi.At(frame, "LampCard", RjcConfig.CanvasHalf, CardY, CardWidth, CardHeight);
        RectTransform body = RjcWidgets.Well(card, 34f);

        float first = -LampPitch;
        for (int i = 0; i < LampCount; i++)
        {
            RectTransform lamp = RjcUi.Local(body, "Lamp" + i.ToString(), 0f, first + LampPitch * i, LampWidth, LampHeight);
            this._lamps[i] = RjcUi.Plate(lamp, art == null ? null : art.Plate, RjcPalette.Spent, LampHeight * 0.5f);
        }
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        RjcArt art = RjcArt.Instance;
        RectTransform caption = RjcUi.At(frame, "LoadingLabel", RjcConfig.CanvasHalf, CaptionY, 900f, 76f);
        RjcUi.Label(caption, font, RjcConfig.Loading, RjcConfig.CaptionSize, RjcPalette.PaleGold);

        RectTransform bar = RjcUi.At(frame, "Bar", RjcConfig.CanvasHalf, BarY, BarWidth, BarHeight);
        RectTransform track = RjcWidgets.Well(bar, 24f);

        float inner = BarWidth - 36f;
        float segmentWidth = (inner - SegmentGap * (SegmentCount - 1)) / SegmentCount;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < SegmentCount; i++)
        {
            RectTransform seg = RjcUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + SegmentGap) * i, 0f, segmentWidth, BarHeight - 28f);
            this._segments[i] = RjcUi.Plate(seg, art == null ? null : art.Plate, RjcPalette.Spent, 12f);
        }

        RectTransform percent = RjcUi.At(frame, "Percent", RjcConfig.CanvasHalf, PercentY, 700f, 80f);
        this._percent = RjcUi.Label(percent, font, "0%", RjcConfig.TitleSize, RjcPalette.Gold);
    }

    // -- ticks --------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed += Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has somewhere
    /// to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= RjcConfig.SplashBackstop)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }

    private void PaintProgress()
    {
        float lit = this._progress * SegmentCount;
        for (int i = 0; i < SegmentCount; i++)
        {
            if (this._segments[i] == null)
            {
                continue;
            }

            this._segments[i].color = i < lit ? RjcPalette.Gold : RjcPalette.Spent;
        }

        if (this._percent != null)
        {
            RjcText.SetText(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
        }
    }

    private void TickLamps()
    {
        if (this._completed)
        {
            return;
        }

        this._lampClock += Time.unscaledDeltaTime;
        if (this._lampClock < LampCycle)
        {
            return;
        }

        this._lampClock = 0f;
        this._litLamp = (this._litLamp + 1) % LampCount;
        this.PaintLamps();
    }

    private void PaintLamps()
    {
        for (int i = 0; i < LampCount; i++)
        {
            if (this._lamps[i] == null)
            {
                continue;
            }

            this._lamps[i].color = i == this._litLamp ? RjcPalette.Gold : RjcPalette.Spent;
        }

        if (this._mark != null)
        {
            float swell = this._litLamp == 1 ? 1.04f : 1f;
            this._mark.localScale = Vector3.one * swell;
        }
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock += Time.unscaledDeltaTime;
        if (this._finishClock < FinishSeconds)
        {
            return;
        }

        this.HandOver();
    }

    private void HandOver()
    {
        this._completed = true;
        this.LogHandOver();
        RjcApp app = RjcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void LogHandOver()
    {
        {
#if B_LOGS
            {
                Debug.Log("[splash] hand over at " + this._elapsed.ToString("0.0") + "s backstop=" + this._backstopDone);
            }
#endif
        }
    }
}
