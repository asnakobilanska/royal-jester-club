using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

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
public sealed class WarriorManabar : MonoBehaviour
{

    private void OnDisable()
    {
BarkHolly = SagePikePine(148,BarkHolly);BarkHolly = RowanOak(243,BarkHolly);        this.DropInstance();
        this.ReleaseAll();
    }

    private bool WantsFeedback(RectTransform rect)
    {
bool IvoryForestIvy = default;global::UnityEngine.Vector2 HeatherJay = default;int SaltMoss = 45517;bool NettleLagoonElm = default;float VioletIvoryForest = default;float HickoryGarnetStone = default;while(SaltMoss!=0){switch(SaltMoss){case 10378:VioletIvoryForest=MantleLadySchedule.AntiHyperspace;SaltMoss=67780;break;case 67780:HickoryGarnetStone=MantleLadySchedule.TalkHearth;SaltMoss=80145;break;case 12926:NettleLagoonElm=HeatherJay.y > HickoryGarnetStone * SunsetHoney;SaltMoss=80678;break;case 44375:IvoryForestIvy=HeatherJay.x > VioletIvoryForest * LotusTanagerLagoon;SaltMoss=12926;break;default:SaltMoss=0;break;case 1739:HeatherJay=rect.rect.size;SaltMoss=10378;break;case 80145:        if (this.DewSlate != null)
        {
            RectTransform OpalCloveFrost = this.DewSlate.transform as RectTransform;
            if (OpalCloveFrost != null && OpalCloveFrost.rect.width > 1f)
            {
                VioletIvoryForest = OpalCloveFrost.rect.width;
                HickoryGarnetStone = OpalCloveFrost.rect.height;
            }
        }
SaltMoss=44375;break;case 80678:        return !IvoryForestIvy && !NettleLagoonElm;
case 45517:BarkHolly = RowanOak(210,BarkHolly);SaltMoss=1739;break;}}return default;    }

    /// <summary>Raised with the rect a finger went down on, before any click is decided.</summary>
    public System.Action<RectTransform> EnhanceMazeInsight{ get; set; }
private static int VesperOakOpal(int b,int a)
{
var CopperDew = (a & 74) ^ (b | 33); var DuneCoal = CopperDew ^ (BarkHolly >> 1); BarkHolly = DuneCoal + CopperDew; return BarkHolly;
}private static int OpalVale(int b,int a)
{
var QuartzSlate = a; switch ((a ^ b ^ 60) & 3) { case 0: BarkHolly += QuartzSlate + 27; break; case 1: BarkHolly ^= QuartzSlate * 27; break; default: BarkHolly -= QuartzSlate | 60; break; } return BarkHolly ^ QuartzSlate;
}private static int RowanOak(int b,int a)
{
var EvergreenSand = b - 23; var HoneyEmberJay = a + 87; if (HoneyEmberJay > EvergreenSand) BarkHolly += HoneyEmberJay - EvergreenSand; else BarkHolly ^= EvergreenSand - HoneyEmberJay; return BarkHolly;
}
    private void PressVisual(int index)
    {
BarkHolly = OpalVale(90,BarkHolly);        if (!this.JuniperMarble[index])
        {
            return;
        }

        RectTransform ButterBasalt = this.EvergreenGarnetDune[index];
        if (ButterBasalt == null)
        {
            return;
        }

        ButterBasalt.localScale = Vector3.one * TealDewJasmine;
    }
    private readonly List<Button> SpruceDuneTundra = new List<Button>();
    private const float TealDewJasmine = 0.94f;

    public void UnregisterUnder(Transform root)
    {
BarkHolly = OpalHollow(196,BarkHolly);        if (root == null)
        {
            return;
        }

        for (int ElderwoodPeony = this.EvergreenGarnetDune.Count - 1; ElderwoodPeony >= 0; ElderwoodPeony--)
        {
            RectTransform FlaxJay = this.EvergreenGarnetDune[ElderwoodPeony];
            if (FlaxJay == null || FlaxJay.IsChildOf(root))
            {
                this.RemoveAt(ElderwoodPeony);
            }
        }
    }

    private void EndPress(Vector2 position)
    {
BarkHolly = SagePikePine(175,BarkHolly);BarkHolly = RowanOak(206,BarkHolly);BarkHolly = RidgeGable(135,BarkHolly);        int OakFirAsh = this.PeachIvoryDawn;
        this.ReleaseAll();
        this.PeachIvoryDawn = -1;
        if (OakFirAsh < 0 || OakFirAsh >= this.EvergreenGarnetDune.Count)
        {
            this.Announce(null,this.AugurMipmap);
            return;
        }

        RectTransform GlenMoss = this.EvergreenGarnetDune[OakFirAsh];
        this.Announce(GlenMoss,this.AugurMipmap);
        int OakDaisyForest = this.Pick(position);
        if (OakDaisyForest != OakFirAsh)
        {
            return;
        }

        this.Fire(OakFirAsh);
    }

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    private int Pick(Vector2 position)
    {
BarkHolly = VesperOakOpal(208,BarkHolly);        int BrambleFinch = this.TopLayer();
        for (int TanagerMagnoliaBurrow = this.EvergreenGarnetDune.Count - 1; TanagerMagnoliaBurrow >= 0; TanagerMagnoliaBurrow--)
        {
            if (!this.IsLive(TanagerMagnoliaBurrow) || this.GroveTopazFinch[TanagerMagnoliaBurrow] != BrambleFinch)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.EvergreenGarnetDune[TanagerMagnoliaBurrow], position, null))
            {
                return TanagerMagnoliaBurrow;
            }
        }

        return -1;
    }

    private int PeachIvoryDawn = -1;

    private void ReleaseVisual(int index)
    {
BarkHolly = SagePikePine(37,BarkHolly);        RectTransform StoneGlen = this.EvergreenGarnetDune[index];
        if (StoneGlen == null)
        {
            return;
        }

        StoneGlen.localScale = Vector3.one;
    }

    private void Update()
    {
BarkHolly = OpalHollow(211,BarkHolly);        {BarkHolly = SagePikePine(72,BarkHolly);        for (int LaurelDusk = this.EvergreenGarnetDune.Count - 1; LaurelDusk >= 0; LaurelDusk--)
        {
            if (this.EvergreenGarnetDune[LaurelDusk] == null || this.SpruceDuneTundra[LaurelDusk] == null)
            {
                this.RemoveAt(LaurelDusk);
            }
        }
}
        this.TickPointer();
    }
private static int SagePikePine(int b,int a)
{
int GlenCardinalSapphire = 10766;int EvergreenLindenAutumn = default;while(GlenCardinalSapphire!=0){switch(GlenCardinalSapphire){case 14006:BarkHolly += EvergreenLindenAutumn * 58; GlenCardinalSapphire=85000;break;case 85000:if ((EvergreenLindenAutumn & 1) == 0) BarkHolly ^= 9; else BarkHolly -= a; GlenCardinalSapphire=81887;break;default:GlenCardinalSapphire=0;break;case 10766:EvergreenLindenAutumn=(a << 1) ^ b;GlenCardinalSapphire=14006;break;case 81887:return BarkHolly;
}}return default;}
    public void ClearHooks()
    {
int LotusCoal = 69308;while(LotusCoal!=0){switch(LotusCoal){case 6278:        this.AugurMipmap= null;
LotusCoal=0;break;case 69308:BarkHolly = RidgeGable(164,BarkHolly);LotusCoal=80223;break;default:LotusCoal=0;break;case 80223:BarkHolly = OpalVale(231,BarkHolly);LotusCoal=93893;break;case 93893:        this.EnhanceMazeInsight= null;
LotusCoal=6278;break;}}    }

    private readonly List<RectTransform> EvergreenGarnetDune = new List<RectTransform>();

    private void BeginPress(Vector2 position)
    {
BarkHolly = VesperOakOpal(13,BarkHolly);BarkHolly = OpalVale(160,BarkHolly);        this.ReleaseAll();
        int HollyHaven = this.Pick(position);
        this.PeachIvoryDawn = HollyHaven;
        if (HollyHaven < 0)
        {
            return;
        }

        this.PressVisual(HollyHaven);
        this.Announce(this.EvergreenGarnetDune[HollyHaven],this.EnhanceMazeInsight);
    }

    private int TopLayer()
    {
BarkHolly = VesperOakOpal(71,BarkHolly);        int SapphireTanager = int.MinValue;
        for (int MapleDaisy = 0; MapleDaisy < this.EvergreenGarnetDune.Count; MapleDaisy++)
        {
            if (!this.IsLive(MapleDaisy))
            {
                continue;
            }

            if (this.GroveTopazFinch[MapleDaisy] > SapphireTanager)
            {
                SapphireTanager = this.GroveTopazFinch[MapleDaisy];
            }
        }

        return SapphireTanager;
    }

    [SerializeField] private Canvas DewSlate;
    private const float SunsetHoney = 0.4f;

    /// <summary>Registration is the only way a control becomes clickable, so it lives inside
    /// the widget calls: a key a view forgot to register would look perfect in a screenshot
    /// and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
_wji0m0mxq4();        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.EvergreenGarnetDune.Add(rect);
        this.SpruceDuneTundra.Add(button);
        this.GroveTopazFinch.Add(layer);
        this.JuniperMarble.Add(this.WantsFeedback(rect));
    }

    private void Fire(int index)
    {
BarkHolly = RowanOak(181,BarkHolly);BarkHolly = SagePikePine(236,BarkHolly);        Button ShaleViolet = this.SpruceDuneTundra[index];
        if (ShaleViolet == null || !ShaleViolet.interactable || !ShaleViolet.isActiveAndEnabled)
        {
            return;
        }

        ShaleViolet.onClick.Invoke();
    }

    public void Unregister(RectTransform rect)
    {
BarkHolly = VesperOakOpal(200,BarkHolly);BarkHolly = RidgeGable(68,BarkHolly);        int RosewoodOysterMarsh = this.EvergreenGarnetDune.IndexOf(rect);
        if (RosewoodOysterMarsh < 0)
        {
            return;
        }

        this.RemoveAt(RosewoodOysterMarsh);
    }

    // A rect this large is a backdrop or the court itself, not a key: scaling it under the
    // finger visibly squashes the whole screen.
    private const float LotusTanagerLagoon = 0.72f;

    private void OnEnable()
    {
BarkHolly = SagePikePine(141,BarkHolly);        {BarkHolly = SagePikePine(201,BarkHolly);BarkHolly = SagePikePine(92,BarkHolly);AssistRecommendEel= this;
}
    }
private static int OpalHollow(int b,int a)
{
var CoralClover = a; if (((b + 55) & 2) == 0) { CoralClover ^= BarkHolly + 14; BarkHolly += CoralClover; } else { CoralClover += BarkHolly ^ 14; BarkHolly ^= CoralClover; } return BarkHolly + CoralClover;
}
    private void TickPointer()
    {
global::UnityEngine.Vector2 OrchidMint = default;global::UnityEngine.InputSystem.Pointer BeechMyrtleJasmine = default;int LagoonSorrel = 7577;while(LagoonSorrel!=0){switch(LagoonSorrel){case 82408:
        if (BeechMyrtleJasmine.press.wasReleasedThisFrame)
        {
            this.EndPress(OrchidMint);
        }
LagoonSorrel=0;break;default:LagoonSorrel=0;break;case 31839:BeechMyrtleJasmine=UnityEngine.InputSystem.Pointer.current;LagoonSorrel=89830;break;case 64630:        if (BeechMyrtleJasmine.press.wasPressedThisFrame)
        {
            this.BeginPress(OrchidMint);
        }
LagoonSorrel=82408;break;case 89830:        if (BeechMyrtleJasmine == null)
        {
            return;
        }
LagoonSorrel=45515;break;case 7577:BarkHolly = OpalVale(217,BarkHolly);LagoonSorrel=31839;break;case 45515:OrchidMint=BeechMyrtleJasmine.position.ReadValue();LagoonSorrel=64630;break;}}    }
private static int RidgeGable(int b,int a)
{
var MossMarbleTrellis = (b ^ 12) | 1; var CoveJasmine = (a ^ 46) + 1; BarkHolly = BarkHolly ^ (CoveJasmine * MossMarbleTrellis % 100003); return BarkHolly + CoveJasmine;
}
    private void RemoveAt(int index)
    {
BarkHolly = VesperOakOpal(214,BarkHolly);BarkHolly = OpalVale(25,BarkHolly);        this.ReleaseVisual(index);
        this.EvergreenGarnetDune.RemoveAt(index);
        this.SpruceDuneTundra.RemoveAt(index);
        this.GroveTopazFinch.RemoveAt(index);
        this.JuniperMarble.RemoveAt(index);
        this.PeachIvoryDawn = -1;
    }

    private void DropInstance()
    {
BarkHolly = RidgeGable(102,BarkHolly);BarkHolly = RowanOak(141,BarkHolly);BarkHolly = VesperOakOpal(246,BarkHolly);        if (ReferenceEquals(AssistRecommendEel, this))
        {
AssistRecommendEel= null;
        }
    }

    /// <summary>Raised when that finger leaves, whatever it ended up doing.</summary>
    public System.Action<RectTransform> AugurMipmap{ get; set; }

    private bool IsLive(int index)
    {
BarkHolly = NordMicaBriar(177,BarkHolly);BarkHolly = VesperOakOpal(194,BarkHolly);BarkHolly = OpalHollow(215,BarkHolly);        Button LilacOak = this.SpruceDuneTundra[index];
        RectTransform CypressCrimsonSpruce = this.EvergreenGarnetDune[index];
        if (CypressCrimsonSpruce == null || LilacOak == null)
        {
            return false;
        }

        return CypressCrimsonSpruce.gameObject.activeInHierarchy && LilacOak.interactable && LilacOak.isActiveAndEnabled;
    }
    private readonly List<bool> JuniperMarble = new List<bool>();
private void _wji0m0mxq4()
{
    BarkHolly = RidgeGable(201,BarkHolly);
    BarkHolly = RowanOak(122,BarkHolly);
    BarkHolly = NordMicaBriar(120,BarkHolly);
}
    private void ReleaseAll()
    {
int TanagerThyme = 23814;while(TanagerThyme!=0){switch(TanagerThyme){case 13727:BarkHolly = OpalHollow(65,BarkHolly);TanagerThyme=30353;break;case 30353:        for (int EvergreenRosewoodOyster = 0; EvergreenRosewoodOyster < this.EvergreenGarnetDune.Count; EvergreenRosewoodOyster++)
        {
            this.ReleaseVisual(EvergreenRosewoodOyster);
        }
TanagerThyme=0;break;default:TanagerThyme=0;break;case 23814:BarkHolly = RidgeGable(7,BarkHolly);TanagerThyme=13727;break;}}    }

    public static WarriorManabar AssistRecommendEel{ get; private set; }
private static int NordMicaBriar(int b,int a)
{
var SageFir = unchecked(a * 80 + b); BarkHolly = (BarkHolly + SageFir) % 104729; return BarkHolly ^ 33;
}    private readonly List<int> GroveTopazFinch = new List<int>();

    private void Announce(RectTransform rect,System.Action<RectTransform> hook)
    {
BarkHolly = RidgeGable(20,BarkHolly);BarkHolly = OpalHollow(132,BarkHolly);        if (hook == null)
        {
            return;
        }

        hook(rect);
    }
private static int BarkHolly;}
