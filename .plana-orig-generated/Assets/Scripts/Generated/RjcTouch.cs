using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget = false so the
/// EventSystem can never deliver a second, competing event.
///
/// Layers give modality for free: while the pause card is open its keys register on a higher
/// layer and everything underneath becomes unreachable - no blocking backdrop to remember,
/// and no "is a card open" flag for some path to forget to clear.
///
/// It also reports the press itself, not only the click, because holding a dial is how the
/// linkage preview is asked for: the ghost arrows appear under the finger and leave with it.
/// </summary>
public sealed class RjcTouch : MonoBehaviour
{
    private const float PressScale = 0.94f;

    // A rect this large is a backdrop or the court itself, not a key: scaling it under the
    // finger visibly squashes the whole screen.
    private const float FeedbackMaxWidthShare = 0.72f;
    private const float FeedbackMaxHeightShare = 0.4f;

    [SerializeField] private Canvas _canvas;

    private readonly List<RectTransform> _rects = new List<RectTransform>();
    private readonly List<Button> _buttons = new List<Button>();
    private readonly List<int> _layers = new List<int>();
    private readonly List<bool> _feedback = new List<bool>();

    private int _pressedIndex = -1;

    public static RjcTouch Instance { get; private set; }

    /// <summary>Raised with the rect a finger went down on, before any click is decided.</summary>
    public System.Action<RectTransform> PressHook { get; set; }

    /// <summary>Raised when that finger leaves, whatever it ended up doing.</summary>
    public System.Action<RectTransform> ReleaseHook { get; set; }

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
        this.ReleaseAll();
    }

    private void Update()
    {
        this.PruneDead();
        this.TickPointer();
    }

    private void BindInstance()
    {
        Instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this._rects.Add(rect);
        this._buttons.Add(button);
        this._layers.Add(layer);
        this._feedback.Add(this.WantsFeedback(rect));
    }

    public void Unregister(RectTransform rect)
    {
        int at = this._rects.IndexOf(rect);
        if (at < 0)
        {
            return;
        }

        this.RemoveAt(at);
    }

    public void UnregisterUnder(Transform root)
    {
        if (root == null)
        {
            return;
        }

        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            RectTransform rect = this._rects[i];
            if (rect == null || rect.IsChildOf(root))
            {
                this.RemoveAt(i);
            }
        }
    }

    public void ClearHooks()
    {
        this.PressHook = null;
        this.ReleaseHook = null;
    }

    private bool WantsFeedback(RectTransform rect)
    {
        Vector2 size = rect.rect.size;
        float width = RjcConfig.CanvasWidth;
        float height = RjcConfig.CanvasHeight;
        if (this._canvas != null)
        {
            RectTransform canvasRect = this._canvas.transform as RectTransform;
            if (canvasRect != null && canvasRect.rect.width > 1f)
            {
                width = canvasRect.rect.width;
                height = canvasRect.rect.height;
            }
        }

        bool tooWide = size.x > width * FeedbackMaxWidthShare;
        bool tooTall = size.y > height * FeedbackMaxHeightShare;
        return !tooWide && !tooTall;
    }

    private void PruneDead()
    {
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (this._rects[i] == null || this._buttons[i] == null)
            {
                this.RemoveAt(i);
            }
        }
    }

    private void RemoveAt(int index)
    {
        this.ReleaseVisual(index);
        this._rects.RemoveAt(index);
        this._buttons.RemoveAt(index);
        this._layers.RemoveAt(index);
        this._feedback.RemoveAt(index);
        this._pressedIndex = -1;
    }

    private void TickPointer()
    {
        UnityEngine.InputSystem.Pointer device = UnityEngine.InputSystem.Pointer.current;
        if (device == null)
        {
            return;
        }

        Vector2 position = device.position.ReadValue();
        if (device.press.wasPressedThisFrame)
        {
            this.BeginPress(position);
        }

        if (device.press.wasReleasedThisFrame)
        {
            this.EndPress(position);
        }
    }

    private void BeginPress(Vector2 position)
    {
        this.ReleaseAll();
        int hit = this.Pick(position);
        this._pressedIndex = hit;
        if (hit < 0)
        {
            return;
        }

        this.PressVisual(hit);
        this.Announce(this.PressHook, this._rects[hit]);
    }

    private void EndPress(Vector2 position)
    {
        int pressed = this._pressedIndex;
        this.ReleaseAll();
        this._pressedIndex = -1;
        if (pressed < 0 || pressed >= this._rects.Count)
        {
            this.Announce(this.ReleaseHook, null);
            return;
        }

        RectTransform rect = this._rects[pressed];
        this.Announce(this.ReleaseHook, rect);
        int hit = this.Pick(position);
        if (hit != pressed)
        {
            return;
        }

        this.Fire(pressed);
    }

    private void Announce(System.Action<RectTransform> hook, RectTransform rect)
    {
        if (hook == null)
        {
            return;
        }

        hook(rect);
    }

    private void Fire(int index)
    {
        Button button = this._buttons[index];
        if (button == null || !button.interactable || !button.isActiveAndEnabled)
        {
            return;
        }

        button.onClick.Invoke();
    }

    private int TopLayer()
    {
        int top = int.MinValue;
        for (int i = 0; i < this._rects.Count; i++)
        {
            if (!this.IsLive(i))
            {
                continue;
            }

            if (this._layers[i] > top)
            {
                top = this._layers[i];
            }
        }

        return top;
    }

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    private int Pick(Vector2 position)
    {
        int topLayer = this.TopLayer();
        for (int i = this._rects.Count - 1; i >= 0; i--)
        {
            if (!this.IsLive(i) || this._layers[i] != topLayer)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this._rects[i], position, null))
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsLive(int index)
    {
        RectTransform rect = this._rects[index];
        Button button = this._buttons[index];
        if (rect == null || button == null)
        {
            return false;
        }

        return rect.gameObject.activeInHierarchy && button.interactable && button.isActiveAndEnabled;
    }

    private void PressVisual(int index)
    {
        if (!this._feedback[index])
        {
            return;
        }

        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one * PressScale;
    }

    private void ReleaseVisual(int index)
    {
        RectTransform rect = this._rects[index];
        if (rect == null)
        {
            return;
        }

        rect.localScale = Vector3.one;
    }

    private void ReleaseAll()
    {
        for (int i = 0; i < this._rects.Count; i++)
        {
            this.ReleaseVisual(i);
        }
    }
}
