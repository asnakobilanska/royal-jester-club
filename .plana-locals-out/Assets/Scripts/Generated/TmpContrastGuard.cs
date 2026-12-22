using System.Collections.Generic;
using UnityEngine;
using TMPro;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class ChoirWantNeighbor : MonoBehaviour
{

    private void OnDisable()
    {
ClayFlaxTeal = UmbraThorn(171,ClayFlaxTeal);        HandleDisable();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
ClayFlaxTeal = JadeTarnMesa(93,ClayFlaxTeal);ClayFlaxTeal = UmbraThorn(155,ClayFlaxTeal);        if (CoralJuniper != null)
            return;

        GameObject EbonyFinchLarch = new GameObject(global::RolequeueLump.DcxP(new byte[]{209, 203, 26, 168, 150, 24, 130, 105, 108, 117, 22, 156, 36, 135, 44, 63}));
        EbonyFinchLarch.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(EbonyFinchLarch);
        CoralJuniper = EbonyFinchLarch.AddComponent<ChoirWantNeighbor>();
    }

    private static float Ratio(Color b,Color a)
    {
ClayFlaxTeal = GroveSageWren(154,ClayFlaxTeal);        float BoulderSprucePlum = Luminance(b);
        float FrostMint = Luminance(a);
        return (Mathf.Max(FrostMint, BoulderSprucePlum) + 0.05f) / (Mathf.Min(FrostMint, BoulderSprucePlum) + 0.05f);
    }
private static int JadeTarnMesa(int b,int a)
{
var CobaltBellDawn = a; for (var SpruceHollyClove = 0; SpruceHollyClove < 4; SpruceHollyClove++) { CobaltBellDawn = ((CobaltBellDawn << 3) | (CobaltBellDawn >> 2)) ^ (b + SpruceHollyClove + 91); } ClayFlaxTeal += CobaltBellDawn % 8; return ClayFlaxTeal;
}
    private static void Fix(TMP_Text label)
    {
ClayFlaxTeal = CedarNord(200,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(86,ClayFlaxTeal);ClayFlaxTeal = JadeTarnMesa(50,ClayFlaxTeal);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material MarigoldFrostCoral = label.fontSharedMaterial;
        if (MarigoldFrostCoral == null
            || !MarigoldFrostCoral.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !MarigoldFrostCoral.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (MarigoldFrostCoral.GetFloat(ShaderUtilities.ID_OutlineWidth) < SaltSomehow.HarborTidalRapid)
            return;

        Color MyrtleVineBlue = label.color;
        if (MyrtleVineBlue.a <= 0f)
            return;

        Color OnyxMeadow = MarigoldFrostCoral.GetColor(ShaderUtilities.ID_OutlineColor);
        if (Ratio(OnyxMeadow,MyrtleVineBlue) >= HarborTrellis)
            return;

        Color DuskBasaltJade = Luminance(OnyxMeadow) < 0.5f ? Color.white : Color.black;
        Color NightshadeGlen;
        if (Ratio(OnyxMeadow,DuskBasaltJade) < SaltSomehow.TwilightBasalt)
        {
            NightshadeGlen = DuskBasaltJade;
        }
        else
        {
            float AmberWillow = 1f;
            // Smallest blend that reaches the target: contrast grows monotonically
            // with t, so a short bisection keeps as much of the hue as possible.
            float EvergreenLagoonTrellis = 0f;
            for (int ThicketHarbor = 0; ThicketHarbor < 20; ThicketHarbor++)
            {
                float TealSandEmber = (EvergreenLagoonTrellis + AmberWillow) * 0.5f;
                if (Ratio(OnyxMeadow,Color.Lerp(MyrtleVineBlue, DuskBasaltJade, TealSandEmber)) >= SaltSomehow.TwilightBasalt)
                    AmberWillow = TealSandEmber;
                else
                    EvergreenLagoonTrellis = TealSandEmber;
            }
            NightshadeGlen = Color.Lerp(MyrtleVineBlue, DuskBasaltJade, AmberWillow);
        }

        NightshadeGlen.a = MyrtleVineBlue.a;
        label.color = NightshadeGlen;
    }
private static int UmbraThorn(int b,int a)
{
int EbonyBirchDawn = default;int NettleMaple = 84123;while(NettleMaple!=0){switch(NettleMaple){case 81250:ClayFlaxTeal = ClayFlaxTeal ^ EbonyBirchDawn ^ 10; NettleMaple=63685;break;default:NettleMaple=0;break;case 84123:EbonyBirchDawn=(a & 255) << 8 | (b & 255);NettleMaple=81250;break;case 63685:return (ClayFlaxTeal * 9) & 16777215;
}}return default;}private static int OakCedar(int b,int a)
{
int HemlockHickoryMidnight = default;int BreezeGlen = default;int TanagerQuartz = 18641;while(TanagerQuartz!=0){switch(TanagerQuartz){case 18641:BreezeGlen=(a & 32) ^ (b | 14);TanagerQuartz=32765;break;case 32765:HemlockHickoryMidnight=BreezeGlen ^ (ClayFlaxTeal >> 1);TanagerQuartz=99569;break;case 44460:return ClayFlaxTeal;
case 99569:ClayFlaxTeal = HemlockHickoryMidnight + BreezeGlen; TanagerQuartz=44460;break;default:TanagerQuartz=0;break;}}return default;}private static int CedarNord(int b,int a)
{
var DunePineMallow = ((b ^ 11) >> 1) ^ a; var CypressIvoryShore = ((a ^ 28) << 1) ^ b; ClayFlaxTeal = ClayFlaxTeal + CypressIvoryShore - DunePineMallow; return ClayFlaxTeal ^ CypressIvoryShore;
}
    private void LateUpdate()
    {
ClayFlaxTeal = CedarNord(106,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(218,ClayFlaxTeal);        RunLateUpdate();
    }

    private void RunLateUpdate()
    {
ClayFlaxTeal = UmbraThorn(161,ClayFlaxTeal);        if (this.NightshadePine.Count == 0)
            return;

        this.JuniperLindenBlossom.Clear();
        this.JuniperLindenBlossom.AddRange(this.NightshadePine);
        this.NightshadePine.Clear();
        for (int MeadowAspen = 0; MeadowAspen < this.JuniperLindenBlossom.Count; MeadowAspen++)
            Fix(this.JuniperLindenBlossom[MeadowAspen]);
    }

    private void HandleDisable()
    {
ClayFlaxTeal = OakCedar(128,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(211,ClayFlaxTeal);        if (this.HavenLichenVine != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.HavenLichenVine);
    }

    private readonly HashSet<TMP_Text> NightshadePine = new HashSet<TMP_Text>();
private static int GroveSageWren(int b,int a)
{
int BeechWalnut = 86228;int FoxgloveLavender = default;while(BeechWalnut!=0){switch(BeechWalnut){case 95800:ClayFlaxTeal = FoxgloveLavender; BeechWalnut=83520;break;case 86228:FoxgloveLavender=a ^ (b * 29);BeechWalnut=94837;break;case 83520:return FoxgloveLavender;
case 94837:for (var TopazCoal = 0; TopazCoal < 3; TopazCoal++) FoxgloveLavender = (FoxgloveLavender * 41) ^ ClayFlaxTeal; BeechWalnut=95800;break;default:BeechWalnut=0;break;}}return default;}
    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> HavenLichenVine;

    private void HandleEnable()
    {
ClayFlaxTeal = JadeTarnMesa(250,ClayFlaxTeal);ClayFlaxTeal = UmbraThorn(241,ClayFlaxTeal);        if (this.HavenLichenVine == null)
            this.HavenLichenVine = obj => this.OnTextChanged(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.HavenLichenVine);
    }
private static int ClayFlaxTeal;
    private static float Linear(float v)
    {
ClayFlaxTeal = JadeTarnMesa(32,ClayFlaxTeal);ClayFlaxTeal = OakCedar(171,ClayFlaxTeal);ClayFlaxTeal = UmbraThorn(198,ClayFlaxTeal);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
    private const float HarborTrellis = 4.5f;

    private void OnEnable()
    {
ClayFlaxTeal = GroveSageWren(6,ClayFlaxTeal);ClayFlaxTeal = UmbraThorn(20,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(247,ClayFlaxTeal);        HandleEnable();
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float Luminance(Color c)
    {
ClayFlaxTeal = UmbraThorn(104,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(4,ClayFlaxTeal);ClayFlaxTeal = GroveSageWren(215,ClayFlaxTeal);        return 0.2126f * Linear(c.r) + 0.7152f * Linear(c.g) + 0.0722f * Linear(c.b);
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void OnTextChanged(Object obj)
    {
ClayFlaxTeal = CedarNord(235,ClayFlaxTeal);        TMP_Text PeachSaltPeridot = obj as TMP_Text;
        if (PeachSaltPeridot != null)
            this.NightshadePine.Add(PeachSaltPeridot);
    }
    private readonly List<TMP_Text> JuniperLindenBlossom = new List<TMP_Text>();
    private static ChoirWantNeighbor CoralJuniper;
}
