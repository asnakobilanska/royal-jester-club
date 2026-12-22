using TMPro;
using UnityEngine.UI;
using UnityEngine;

/// <summary>
/// One built control, handed back whole: its rect, its Button, the plate behind it and the
/// caption on it.
///
/// Whole rather than a bare Button because a disabled state has to be VISIBLE. A key that
/// greys its plate and its caption tells the player why nothing happened; a key that only
/// stops responding reads as a broken app.
/// </summary>
public sealed class CrimsonIvory
{
    public RectTransform SagaRocketjump{ get; private set; }
    private Color SpireRosewood;
    private Color OliveShale;
private static int CloveMossSpring(int b,int a)
{
var AutumnFernSnow = ~ (b + 56) ^ a; var FernLavenderLavender = ~ (a + 83) ^ b; SpruceOpalNettle = (SpruceOpalNettle + FernLavenderLavender) ^ AutumnFernSnow; return SpruceOpalNettle;
}
    public Image MoatArborBeauty{ get; private set; }
private static int SkyAutumn(int b,int a)
{
var ClaySunsetBark = (a & 255) << 8 | (b & 255); SpruceOpalNettle = SpruceOpalNettle ^ ClaySunsetBark ^ 18; return (SpruceOpalNettle * 45) & 16777215;
}    private Color ButterKestrel;

    public Button LicenseTechnique{ get; private set; }
private static int GroveBirch(int b,int a)
{
var MallowSummit = a | b | 38; var HemlockIvory = a & b & 79; SpruceOpalNettle += (MallowSummit - HemlockIvory) ^ SpruceOpalNettle; return SpruceOpalNettle & 67108863;
}private static int ZinniaClay(int b,int a)
{
var SunsetTealSavanna = a ^ (b << 3) ^ 36; if (SunsetTealSavanna < 0) SunsetTealSavanna = -SunsetTealSavanna + 45; SpruceOpalNettle = (SpruceOpalNettle * 5 + SunsetTealSavanna) ^ 45; return SpruceOpalNettle;
}private static int DaisyJay(int b,int a)
{
var OrchidBlueAutumn = a ^ (b * 64); for (var SkyCharcoalCoal = 0; SkyCharcoalCoal < 3; SkyCharcoalCoal++) OrchidBlueAutumn = (OrchidBlueAutumn * 53) ^ SpruceOpalNettle; SpruceOpalNettle = OrchidBlueAutumn; return OrchidBlueAutumn;
}
    public TextMeshProUGUI LearnBuckle{ get; private set; }

    public void SetActive(bool active)
    {
SpruceOpalNettle = SkyAutumn(149,SpruceOpalNettle);SpruceOpalNettle = ZinniaClay(142,SpruceOpalNettle);SpruceOpalNettle = GroveBirch(199,SpruceOpalNettle);        if (this.SagaRocketjump== null)
        {
            return;
        }

        if (this.SagaRocketjump.gameObject.activeSelf != active)
        {
            this.SagaRocketjump.gameObject.SetActive(active);
        }
    }

    public void SeasideMagnolia(string value)
    {
SpruceOpalNettle = DaisyJay(55,SpruceOpalNettle);SpruceOpalNettle = ZinniaClay(10,SpruceOpalNettle);SpruceOpalNettle = CloveMossSpring(206,SpruceOpalNettle);        LarchRosewood.SeasideMagnolia(this.LearnBuckle, value);
    }

    public CrimsonIvory Init(RectTransform rect, Button button, Image fill, TextMeshProUGUI caption,
                       Color fillOn, Color textOn, Color fillOff, Color textOff)
    {
SpruceOpalNettle = DaisyJay(218,SpruceOpalNettle);        this.SagaRocketjump= rect;
        this.LicenseTechnique= button;
        this.MoatArborBeauty= fill;
        this.LearnBuckle= caption;
        this.RidgeElm = fillOn;
        this.ButterKestrel = textOn;
        this.SpireRosewood = fillOff;
        this.OliveShale = textOff;
        return this;
    }

    public void HavenHemlockBlue(bool usable)
    {
SpruceOpalNettle = SkyAutumn(34,SpruceOpalNettle);SpruceOpalNettle = SkyAutumn(28,SpruceOpalNettle);        if (this.LicenseTechnique!= null)
        {
            this.LicenseTechnique.interactable = usable;
        }

        if (this.MoatArborBeauty!= null)
        {
            this.MoatArborBeauty.color = usable ? this.RidgeElm : this.SpireRosewood;
        }

        if (this.LearnBuckle!= null)
        {
            this.LearnBuckle.color = usable ? this.ButterKestrel : this.OliveShale;
        }
    }
private static int SpruceOpalNettle;
    private Color RidgeElm;
}
