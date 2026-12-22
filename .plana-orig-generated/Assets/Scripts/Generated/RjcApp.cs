using UnityEngine;

/// <summary>
/// The screen state machine. Everything lives in ONE scene; a screen is a full-screen panel
/// under the canvas and a transition is SetActive - no index-based or name-based screen
/// switch happens anywhere in this project.
///
/// No game logic can run before the template reports start-up finished, and that is a
/// property of the HIERARCHY rather than a rule someone has to remember: every panel except
/// the splash ships inactive, and a deactivated panel gives its MonoBehaviours neither
/// OnEnable nor Start until this controller switches them on.
///
/// It also carries the handful of facts that outlive a single panel - which chamber to open
/// next, and how the last one ended - because the result card has to be correct on the very
/// first frame anyone sees of it, which means it must be filled before it is shown.
/// </summary>
public sealed class RjcApp : MonoBehaviour
{
    [SerializeField] private GameObject _splashPanel;
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _gamePanel;
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private GameObject _chambersPanel;
    [SerializeField] private GameObject _howToPanel;
    [SerializeField] private GameObject _settingsPanel;

    public static RjcApp Instance { get; private set; }

    /// <summary>The chamber the court opens on when the game panel is next shown.</summary>
    public int PendingChamber { get; private set; }

    /// <summary>Raised every time the same chamber is entered again, so two attempts at one
    /// chamber are two different boards rather than the same picture twice.</summary>
    public int Attempt { get; private set; }

    public bool LastWin { get; private set; }

    public int LastChamber { get; private set; }

    public int LastMoves { get; private set; }

    public int LastPar { get; private set; }

    public int LastCrowns { get; private set; }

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
        this.OpenSplash();
    }

    private void Update()
    {
        this.TickBackKey();
    }

    private void BindInstance()
    {
        Instance = this;
        this.PendingChamber = 1;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(Instance, this))
        {
            Instance = null;
        }
    }

    public void OpenSplash()
    {
        this.SetPanel(this._splashPanel);
    }

    public void OpenMenu()
    {
        this.SetPanel(this._menuPanel);
    }

    public void OpenChambers()
    {
        this.SetPanel(this._chambersPanel);
    }

    public void OpenHowTo()
    {
        this.SetPanel(this._howToPanel);
    }

    public void OpenSettings()
    {
        this.SetPanel(this._settingsPanel);
    }

    public void OpenResult()
    {
        this.SetPanel(this._resultPanel);
    }

    /// <summary>
    /// Enter a chamber. The court panel is switched OFF first even when it is already the
    /// open one, because SetActive(true) on an active object raises no OnEnable - and
    /// without that the one card every winning player reaches, "next chamber", would be
    /// dead.
    /// </summary>
    public void OpenChamber(int chamber)
    {
        this.PendingChamber = Mathf.Clamp(chamber, 1, RjcConfig.ChamberCount);
        this.Attempt = this.Attempt + 1;
        this.HideAll();
        this.SetPanel(this._gamePanel);
    }

    public void RecordResult(bool win, int chamber, int moves, int par, int crowns)
    {
        this.LastWin = win;
        this.LastChamber = chamber;
        this.LastMoves = moves;
        this.LastPar = par;
        this.LastCrowns = crowns;
    }

    /// <summary>The chamber the primary key on the result card offers: the next one after a
    /// win, the same one after a loss.</summary>
    public int NextChamber
    {
        get
        {
            if (!this.LastWin)
            {
                return this.LastChamber;
            }

            return Mathf.Min(RjcConfig.ChamberCount, this.LastChamber + 1);
        }
    }

    private void HideAll()
    {
        this.SetPanel(null);
    }

    private void SetPanel(GameObject target)
    {
        this.Toggle(this._splashPanel, target);
        this.Toggle(this._menuPanel, target);
        this.Toggle(this._gamePanel, target);
        this.Toggle(this._resultPanel, target);
        this.Toggle(this._chambersPanel, target);
        this.Toggle(this._howToPanel, target);
        this.Toggle(this._settingsPanel, target);
    }

    private void Toggle(GameObject panel, GameObject target)
    {
        if (panel == null)
        {
            return;
        }

        bool wanted = target != null && ReferenceEquals(panel, target);
        if (panel.activeSelf != wanted)
        {
            panel.SetActive(wanted);
        }
    }

    /// <summary>The device Back key reaches the Input System as the keyboard escape key.
    /// Forward navigation returns to the hall; Back on the hall leaves the app to the
    /// system, and the splash never answers at all - start-up belongs to the template.</summary>
    private void TickBackKey()
    {
        if (!this.BackPressed())
        {
            return;
        }

        this.HandleBack();
    }

    private bool BackPressed()
    {
        UnityEngine.InputSystem.Keyboard keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        return keyboard.escapeKey.wasPressedThisFrame;
    }

    private void HandleBack()
    {
        if (this._splashPanel != null && this._splashPanel.activeSelf)
        {
            return;
        }

        if (this._menuPanel != null && this._menuPanel.activeSelf)
        {
            return;
        }

        this.OpenMenu();
    }
}
