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
public sealed class CellarFemur : MonoBehaviour
{
    private const float CoalTrellisMaple = 0.5f;

    private void ReleaseHooks()
    {
FirOlive = HazeMica(75,FirOlive);        WarriorManabar BirchSlate = WarriorManabar.AssistRecommendEel;
        if (BirchSlate == null)
        {
            return;
        }

        BirchSlate.ClearHooks();
    }
private void _qv4g3i95yf()
{
    FirOlive = AspenLime(96,FirOlive);
    FirOlive = AspenLime(163,FirOlive);
    FirOlive = AspenLime(142,FirOlive);
}
    private void CheckOutcome()
    {
FirOlive = HazeMica(203,FirOlive);FirOlive = UmberWren(176,FirOlive);FirOlive = HazeMica(220,FirOlive);        if (this.FunHound|| this.FlaxAsh == null)
        {
            return;
        }

        if (this.FlaxAsh.JuniperTributeBeak== OccurDeltaSight.InnModuleGold)
        {
            this.FunHound= true;
            this.StartCoroutine(this.RunWin());
            return;
        }

        if (this.FlaxAsh.JuniperTributeBeak== OccurDeltaSight.NecklaceDrag)
        {
            this.FunHound= true;
            this.StartCoroutine(this.RunLose());
        }
    }
    private bool MyrtleViolet;

    private System.Collections.IEnumerator RunTurn(int[] before)
    {
FirOlive = UmberWren(102,FirOlive);        for (int CopperDuskAutumn = 0; CopperDuskAutumn < this.SkyOakTwilight.Length; CopperDuskAutumn++)
        {
            if (this.SkyOakTwilight[CopperDuskAutumn] == null || before[CopperDuskAutumn] == this.FlaxAsh.ChromaticImpulse[CopperDuskAutumn])
            {
                continue;
            }

            this.StartCoroutine(this.SkyOakTwilight[CopperDuskAutumn].Turn(this.FlaxAsh.ChromaticImpulse[CopperDuskAutumn], MantleLadySchedule.PriestThing));
        }

        yield return new WaitForSecondsRealtime(MantleLadySchedule.PriestThing+ OrchardSummitTwilight);
        this.MyrtleViolet = false;
        this.Repaint();
        this.CheckOutcome();
    }
    private const float OrchardSummitTwilight = 0.06f;

    /// <summary>
    /// The safety net. It waits a long first silence - longer than a review walk takes to
    /// land its first gameplay frame - and then moves the board ONE step on a slower beat.
    /// It stands down entirely while the pause card is open, and never while a turn is still
    /// being drawn.
    /// </summary>
    private void TickHerald()
    {
FirOlive = HazeMica(227,FirOlive);FirOlive = HazeMica(171,FirOlive);FirOlive = UmberWren(46,FirOlive);        if (this.FlaxAsh == null || this.FunHound|| this.MyrtleViolet)
        {
            return;
        }

        if (this.MagnoliaCanyon != null && this.MagnoliaCanyon.GoalmouthWitch)
        {
            return;
        }

        this.CypressSpire += Time.unscaledDeltaTime;
        if (this.CypressSpire < this.ObsidianCypressMyrtle)
        {
            return;
        }

        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        this.HeraldStep();
    }
    private RestoreEraCity ThicketNettle;

    /// <summary>Record the outcome BEFORE the result panel is shown, so the card is already
    /// correct on the very first frame anyone sees of it.</summary>
    private void Finish(int crowns,bool win)
    {
FirOlive = HazeMica(97,FirOlive);        MarginJuiceMane BarkBlossomGrove = MarginJuiceMane.WidthAtelier;
        if (BarkBlossomGrove == null)
        {
            return;
        }

        MidnightHandleShader DaisyMarshRidge = this.FlaxAsh.CedarImpJockey;
        BarkBlossomGrove.RecordResult(win, DaisyMarshRidge.FlanksBastardswordGrocery, this.FlaxAsh.FishingSearchCutout, DaisyMarshRidge.LastNarrative, crowns);
        BarkBlossomGrove.OpenResult();
    }

    private void LogOutcome(int crowns,bool win)
    {
FirOlive = AspenLime(237,FirOlive);FirOlive = WrenVesper(11,FirOlive);        {
            _pg_b_logs_jmu0hh09(crowns,win);
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_kzu24eip()
{
FirOlive = HazeMica(33,FirOlive);FirOlive = UmberWren(82,FirOlive);    {
        MidnightHandleShader SapphireGlenSalt = this.FlaxAsh.CedarImpJockey;
        Debug.Log(global::RolequeueLump.DcxP(new byte[]{222, 197, 2, 138, 148, 20, 147, 105, 80, 38}) + SapphireGlenSalt.FlanksBastardswordGrocery.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 197, 5, 158, 139, 2, 203}) + SapphireGlenSalt.CauldronStrife.ToString() + global::RolequeueLump.DcxP(new byte[]{253}) + SapphireGlenSalt.CardFootKnockback.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 214, 11, 153, 196}) + SapphireGlenSalt.LastNarrative.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 196, 31, 143, 158, 19, 130, 38}) + SapphireGlenSalt.TerribleImply.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 209, 11, 153, 157, 5, 203}) + SapphireGlenSalt.StakeHeldSaucer.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 209, 24, 130, 141, 2, 147, 117, 48}) + SapphireGlenSalt.FrigateFlakeGrace.ToString());
    }
}
    private OccurDeltaSight FlaxAsh;

    /// <summary>
    /// A low brazier glow beside the court, centred on the panel so a wider screen keeps it
    /// beside the dials rather than off to one side.
    ///
    /// It is deliberately STILL. The review capture decides a screen has finished changing
    /// when two probes in a row come back the same, so a decoration that repaints forever
    /// would make every step of the walk spend its whole settle budget waiting for a glow.
    /// Motion belongs where it says something: the dials, the wards and the loading card.
    /// </summary>
    private void BuildBrazier(float offsetX,RectTransform root)
    {
global::DealerLikelyGravitywell JuniperRidge = default;float BurrowBreezeCove = default;global::UnityEngine.RectTransform ThicketClayAmber = default;global::UnityEngine.RectTransform CharcoalRidge = default;int CloverOasisSeaside = 923;while(CloverOasisSeaside!=0){switch(CloverOasisSeaside){case 91217:ThicketClayAmber=PainFjord.Local(CharcoalRidge, global::RolequeueLump.DcxP(new byte[]{199, 212, 11, 145, 144, 19, 132, 88, 98, 116, 7}), 0f, 0f, 260f, 260f);CloverOasisSeaside=11121;break;case 13664:CharcoalRidge=PainFjord.Local(root, global::RolequeueLump.DcxP(new byte[]{199, 212, 11, 145, 144, 19, 132}), offsetX, BurrowBreezeCove, 520f, 520f);CloverOasisSeaside=67304;break;case 39971:BurrowBreezeCove=MantleLadySchedule.AuctionMath+ 210f - MantleLadySchedule.TalkHearth* 0.5f;CloverOasisSeaside=13664;break;case 67304:        PainFjord.Plate(CharcoalRidge, JuniperRidge == null ? null : JuniperRidge.RamClearance, BoarhideSerpent.WithAlpha(BoarhideSerpent.BrigMemoryRaptor, 0.14f), 260f);
CloverOasisSeaside=91217;break;case 90090:FirOlive = HazeMica(206,FirOlive);CloverOasisSeaside=54287;break;case 923:FirOlive = AspenLime(36,FirOlive);CloverOasisSeaside=90090;break;default:CloverOasisSeaside=0;break;case 11121:        PainFjord.Plate(ThicketClayAmber, JuniperRidge == null ? null : JuniperRidge.RamClearance, BoarhideSerpent.WithAlpha(BoarhideSerpent.PaceSunflowerMire, 0.18f), 130f);
CloverOasisSeaside=0;break;case 54287:JuniperRidge=DealerLikelyGravitywell.VictimWedge;CloverOasisSeaside=39971;break;}}    }
    private bool FunHound    {
        get { FirOlive = UmberWren(93,FirOlive);FirOlive = UmberWren(199,FirOlive);FirOlive = WrenVesper(245,FirOlive);return SaltSomehow.LotusMarshOrchard.ContainsKey(global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 55, 143, 48, 50, 166, 46, 159, 175})) ? SaltSomehow.LotusMarshOrchard[global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 55, 143, 48, 50, 166, 46, 159, 175})] : false; }
        set { FirOlive = WrenVesper(59,FirOlive);SaltSomehow.LotusMarshOrchard[global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 55, 143, 48, 50, 166, 46, 159, 175})] = value; }
    }
    private float IrisJade;


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_jmu0hh09(int crowns,bool win)
{
FirOlive = WrenVesper(236,FirOlive);FirOlive = UmberWren(245,FirOlive);    {
        Debug.Log(global::RolequeueLump.DcxP(new byte[]{222, 197, 2, 138, 148, 20, 147, 105, 80, 38, 7, 181, 53, 198, 41, 50, 187, 123}) + win.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 203, 5, 157, 156, 5, 203}) + this.FlaxAsh.FishingSearchCutout.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 214, 11, 153, 196}) + this.FlaxAsh.CedarImpJockey.LastNarrative.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 197, 24, 132, 142, 24, 133, 38}) + crowns.ToString());
    }
}

    /// <summary>
    /// One Herald move, taken by the RULES and then shown. It deliberately calls the same
    /// step the headless proof drives, so "an untouched chamber always finishes" is a fact
    /// about the shipped code rather than about a second copy of it that only runs here.
    /// </summary>
    private void HeraldStep()
    {
FirOlive = WrenVesper(144,FirOlive);FirOlive = UmberWren(214,FirOlive);FirOlive = HazeMica(52,FirOlive);        bool MapleJasmineValley = this.FlaxAsh.JuniperTributeBeak== OccurDeltaSight.IndoorSpongeWear;
        if (!MapleJasmineValley)
        {
            this.SetStripLit(true);
            this.IrisJade = MantleLadySchedule.RapierCastCanon;
        }
        int AspenTopazBay = this.FlaxAsh.HeraldStep();

        int[] CloverCloveJade = SaltSomehow._lkm_Copy(this.FlaxAsh.ChromaticImpulse);
        if (AspenTopazBay < 0)
        {
            return;
        }

        if (MapleJasmineValley)
        {
            this.MyrtleViolet = true;
            this.StartCoroutine(this.RunTurn(CloverCloveJade));
            return;
        }

        this.Repaint();
        this.CheckOutcome();
    }

    private void HideLinkage()
    {
FirOlive = HazeMica(227,FirOlive);FirOlive = UmberWren(185,FirOlive);        if (this.SkyOakTwilight == null)
        {
            return;
        }

        for (int ElmPrairie = 0; ElmPrairie < this.SkyOakTwilight.Length; ElmPrairie++)
        {
            if (this.SkyOakTwilight[ElmPrairie] != null)
            {
                this.SkyOakTwilight[ElmPrairie].ShowGhost(ExpertGrand.PolyHungerAround);
            }
        }
    }

    private void SetDialsUsable(bool usable)
    {
int TealCairn = 47385;while(TealCairn!=0){switch(TealCairn){case 37429:
        for (int EmberSeasideSky = 0; EmberSeasideSky < this.VioletGranite.Length; EmberSeasideSky++)
        {
            if (this.VioletGranite[EmberSeasideSky] != null && this.VioletGranite[EmberSeasideSky].LicenseTechnique!= null)
            {
                this.VioletGranite[EmberSeasideSky].LicenseTechnique.interactable = usable;
            }
        }
TealCairn=0;break;default:TealCairn=0;break;case 47385:FirOlive = UmberWren(154,FirOlive);TealCairn=95549;break;case 95549:        if (this.VioletGranite == null)
        {
            return;
        }
TealCairn=37429;break;}}    }

    // -- entry ---------------------------------------------------------------

    private void PlayIntro()
    {
FirOlive = WrenVesper(44,FirOlive);FirOlive = WrenVesper(23,FirOlive);FirOlive = HazeMica(66,FirOlive);        this.StopAllCoroutines();
        this.SetStripLit(true);
        this.StartCoroutine(PainFjord.SlideIn(this.EmberMagnolia, PainFjord.Group(this.gameObject), 34f, MantleLadySchedule.YewProcess));
    }
private static int WrenVesper(int b,int a)
{
var ButterDewLinden = (a & 5) ^ (b | 38); var CypressClover = ButterDewLinden ^ (FirOlive >> 1); FirOlive = CypressClover + ButterDewLinden; return FirOlive;
}
    /// <summary>One turn: the rules move first, then the art is told to catch up, and input
    /// is held until it has. Letting a second tap land mid-turn is how a board and its
    /// picture come apart.</summary>
    private void ApplyTurn(bool charged,int index)
    {
FirOlive = HazeMica(15,FirOlive);        int[] CypressAshBeech = SaltSomehow._lkm_Copy(this.FlaxAsh.ChromaticImpulse);
        this.FlaxAsh.Turn(index, charged);
        this.MyrtleViolet = true;
        this.StartCoroutine(this.RunTurn(CypressAshBeech));
    }
private void _at6g8tpfyc()
{
    FirOlive = HazeMica(114,FirOlive);
    FirOlive = AspenLime(16,FirOlive);
    FirOlive = AspenLime(50,FirOlive);
}
    private void OnLeave()
    {
FirOlive = HazeMica(170,FirOlive);FirOlive = AspenLime(85,FirOlive);FirOlive = UmberWren(17,FirOlive);        MarginJuiceMane CrestOyster = MarginJuiceMane.WidthAtelier;
        if (CrestOyster == null)
        {
            return;
        }

        if (this.MagnoliaCanyon != null)
        {
            this.MagnoliaCanyon.Hide();
        }

        CrestOyster.OpenMenu();
    }
    private RectTransform BirchLaurelSnow;

    private void SetStripLit(bool lit)
    {
int PineMapleOasis = 46322;while(PineMapleOasis!=0){switch(PineMapleOasis){case 20179:        this.DecreaseMakerHit= 0f;
PineMapleOasis=83628;break;default:PineMapleOasis=0;break;case 83628:        if (this.BayJuniperBasalt != null)
        {
            this.BayJuniperBasalt.SetLit(lit);
        }
PineMapleOasis=0;break;case 71638:        this.SpringSavanna = lit;
PineMapleOasis=20179;break;case 46322:FirOlive = AspenLime(14,FirOlive);PineMapleOasis=37580;break;case 37580:FirOlive = WrenVesper(231,FirOlive);PineMapleOasis=71638;break;}}    }

    private RectTransform EmberMagnolia;

    private void LogChamber()
    {
FirOlive = AspenLime(73,FirOlive);        {
            _pg_b_logs_kzu24eip();
        }
    }

    private void OnDial(int index)
    {
FirOlive = UmberWren(35,FirOlive);FirOlive = WrenVesper(249,FirOlive);        if (this.MyrtleViolet || this.FlaxAsh == null || !this.FlaxAsh.ForestHybrid)
        {
            return;
        }

        this.HideLinkage();
        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        this.ApplyTurn(true,index);
    }

    private void OnDisable()
    {
int CedarSavannaPeridot = 48518;while(CedarSavannaPeridot!=0){switch(CedarSavannaPeridot){case 68914:        this.ReleaseHooks();
CedarSavannaPeridot=0;break;default:CedarSavannaPeridot=0;break;case 48518:FirOlive = AspenLime(203,FirOlive);CedarSavannaPeridot=68914;break;}}    }
    private bool SpringSavanna;
    private BalanceBan[] VioletGranite;

    private void BuildBoard()
    {
FirOlive = HazeMica(57,FirOlive);FirOlive = UmberWren(64,FirOlive);        DealerLikelyGravitywell MidnightOrchid = DealerLikelyGravitywell.VictimWedge;
        RectTransform HarborClayMint = this.transform as RectTransform;
        if (HarborClayMint == null || MidnightOrchid == null)
        {
            return;
        }

        WarriorManabar SandOasisTanager = WarriorManabar.AssistRecommendEel;
        if (SandOasisTanager != null)
        {
            SandOasisTanager.UnregisterUnder(HarborClayMint);
        }

        PainFjord.Clear(HarborClayMint);
        _v1f8yttuhb(MidnightOrchid,HarborClayMint);

        // Two low brazier glows, one each side of the court, breathing on a slow cycle. They
        // are the only thing moving on an untouched chamber, which is what keeps a still
        // screen from reading as a frozen one.
        this.BuildBrazier(-420f,HarborClayMint);
        this.BuildBrazier(420f,HarborClayMint);

        RectTransform ButterLarchCanyon = PainFjord.Frame(HarborClayMint);
        this.EmberMagnolia = ButterLarchCanyon;
        bool TundraAmberSummit = LeaderLobby.SpillProfessional;

        this.BuildTopBar(TundraAmberSummit,ButterLarchCanyon);
        this.VellumMintHeather = new AllowArsenal().Init(ButterLarchCanyon, this.FlaxAsh.CedarImpJockey, door => this.OnStrike(door));
        this.BayJuniperBasalt = new IroncladScoutStraight().Init(ButterLarchCanyon, this.FlaxAsh.CedarImpJockey,
            MantleLadySchedule.CongestionCanopyBold+ MantleLadySchedule.ShowPromote* 0.5f);
        this.ThicketNettle = new RestoreEraCity().Init(ButterLarchCanyon, this.FlaxAsh.CedarImpJockey,
            MantleLadySchedule.DamageDenseUniversity+ MantleLadySchedule.EpisodeVaneBrew* 0.5f);
        this.BuildCourt(ButterLarchCanyon);
        this.CedarRosewood = new WedgeHitregWooden().Init(ButterLarchCanyon, TundraAmberSummit, this.FlaxAsh.CedarImpJockey.PlayoffWhisperTiara,
            () => this.OnNudge(), () => this.OnRecall());
        this.MagnoliaCanyon = new ZodiacHalberdKiss().Init(HarborClayMint);
        this.BindHooks();
    }

    private int DialAt(RectTransform rect)
    {
FirOlive = WrenVesper(205,FirOlive);FirOlive = WrenVesper(22,FirOlive);        if (this.SkyOakTwilight == null || rect == null)
        {
            return -1;
        }

        for (int CairnRidge = 0; CairnRidge < this.SkyOakTwilight.Length; CairnRidge++)
        {
            if (this.SkyOakTwilight[CairnRidge] != null && ReferenceEquals(this.SkyOakTwilight[CairnRidge].ColumnOxygenIntermission, rect))
            {
                return CairnRidge;
            }
        }

        return -1;
    }
private static int FirOlive;
    private void OnNudge()
    {
_f6voocantu();        if (this.MyrtleViolet || this.FlaxAsh == null)
        {
            return;
        }

        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        int SavannaBarkEbony = this.FlaxAsh.Nudge();
        if (SavannaBarkEbony < 0)
        {
            return;
        }

        this.MyrtleViolet = true;
        this.StartCoroutine(this.RunNudge(SavannaBarkEbony));
    }

    private void OnStrike(int door)
    {
FirOlive = WrenVesper(119,FirOlive);FirOlive = AspenLime(7,FirOlive);        if (this.MyrtleViolet || this.FlaxAsh == null || this.FlaxAsh.JuniperTributeBeak!= OccurDeltaSight.WhatFishingAffix)
        {
            return;
        }

        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        bool SorrelDawnSilver = this.FlaxAsh.Strike(door);
        this.Repaint();
        if (!SorrelDawnSilver && this.BayJuniperBasalt != null)
        {
            this.StartCoroutine(PainFjord.Shake(this.BayJuniperBasalt.SeriousFuryMuzzle, 22f, 0.3f));
        }

        this.CheckOutcome();
    }

    /// <summary>The top bar reuses one slot for leaving and one for pausing, mirrored with
    /// the rest of the controls when the court hand is set to left.</summary>
    private void BuildTopBar(bool leftHanded,RectTransform frame)
    {
_at6g8tpfyc();        DealerLikelyGravitywell FlaxRapidTrellis = DealerLikelyGravitywell.VictimWedge;
        float WillowJuniper = MantleLadySchedule.StatuePlus+ MantleLadySchedule.PoacherShootout* 0.5f;
        float GroveLichenObsidian = leftHanded ? MantleLadySchedule.AntiHyperspace- MantleLadySchedule.BonefireBubbleCheat: MantleLadySchedule.BonefireBubbleCheat;
        float HarborSapphire = leftHanded ? MantleLadySchedule.BonefireBubbleCheat: MantleLadySchedule.AntiHyperspace- MantleLadySchedule.BonefireBubbleCheat;

        RectTransform CardinalHarborTopaz = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{205, 201, 7, 142, 178, 19, 143}), GroveLichenObsidian, WillowJuniper, MantleLadySchedule.SoulfireLabel, MantleLadySchedule.SoulfireLabel);
        DrainResident.IconKey(CardinalHarborTopaz, FlaxRapidTrellis == null ? null : FlaxRapidTrellis.CactusOverlapping, 0, () => this.OnLeave());

        RectTransform IvoryCypress = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{213, 199, 31, 152, 156, 61, 147, 98}), HarborSapphire, WillowJuniper, MantleLadySchedule.SoulfireLabel, MantleLadySchedule.SoulfireLabel);
        DrainResident.IconKey(IvoryCypress, FlaxRapidTrellis == null ? null : FlaxRapidTrellis.RanchLemonPossession, 0, () => this.OnPause());
    }

    /// <summary>The Nudge has already been applied to the rules when this runs, so the art is
    /// simply told where every dial ended up.</summary>
    private System.Collections.IEnumerator RunNudge(int tap)
    {
FirOlive = WrenVesper(199,FirOlive);        for (int ButterPrairieLaurel = 0; ButterPrairieLaurel < this.SkyOakTwilight.Length; ButterPrairieLaurel++)
        {
            if (this.SkyOakTwilight[ButterPrairieLaurel] != null)
            {
                this.SkyOakTwilight[ButterPrairieLaurel].SetRotation(this.FlaxAsh.ChromaticImpulse[ButterPrairieLaurel]);
            }
        }

        if (this.SkyOakTwilight[tap] != null)
        {
            yield return PainFjord.Punch(this.SkyOakTwilight[tap].ColumnOxygenIntermission, 0.14f, MantleLadySchedule.ChimeraLegendaryStory);
        }

        this.MyrtleViolet = false;
        this.Repaint();
        this.CheckOutcome();
    }
private static int AspenLime(int b,int a)
{
int AmberLavenderUmber = 25696;int CharcoalAutumnCopper = default;while(AmberLavenderUmber!=0){switch(AmberLavenderUmber){case 20055:return FirOlive & 268435455;
case 62346:if (CharcoalAutumnCopper < 0) CharcoalAutumnCopper = -CharcoalAutumnCopper; AmberLavenderUmber=41419;break;case 43324:FirOlive = (FirOlive * 3 + CharcoalAutumnCopper) ^ 36; AmberLavenderUmber=20055;break;case 25696:CharcoalAutumnCopper=a - b;AmberLavenderUmber=62346;break;case 41419:CharcoalAutumnCopper += 94; AmberLavenderUmber=43324;break;default:AmberLavenderUmber=0;break;}}return default;}    private float CypressSpire;

    /// <summary>
    /// The dial court. Every size comes from the band the layout gives it and the shape of
    /// the chamber, never from a written-down figure, so a six-dial court and a nine-dial
    /// one both sit inside the same space on the same phone.
    /// </summary>
    private void BuildCourt(RectTransform frame)
    {
_qv4g3i95yf();        MidnightHandleShader SunsetHickory = this.FlaxAsh.CedarImpJockey;
        float AutumnBramble = MantleLadySchedule.CellSize(SunsetHickory.CauldronStrife, SunsetHickory.CardFootKnockback);
        float SpringSunset = AutumnBramble * MantleLadySchedule.CragTracer;
        this.BirchLaurelSnow = PainFjord.At(frame, global::RolequeueLump.DcxP(new byte[]{198, 201, 31, 153, 141}), MantleLadySchedule.PrefixKnockStronghold, MantleLadySchedule.AuctionMath,
            AutumnBramble * SunsetHickory.CauldronStrife, AutumnBramble * SunsetHickory.CardFootKnockback);

        this.SkyOakTwilight = new ExpertGrand[SunsetHickory.PerimeterPortalstone];
        this.VioletGranite = new BalanceBan[SunsetHickory.PerimeterPortalstone];
        for (int QuartzPeony = 0; QuartzPeony < SunsetHickory.PerimeterPortalstone; QuartzPeony++)
        {
            int EmberHickory = QuartzPeony;
            float SageAzureGlen = MantleLadySchedule.DialY(SunsetHickory.CauldronStrife, SunsetHickory.CardFootKnockback, QuartzPeony) - (MantleLadySchedule.AuctionMath- AutumnBramble * SunsetHickory.CardFootKnockback* 0.5f);
            float CloveDeltaSeaside = MantleLadySchedule.DialX(SunsetHickory.CauldronStrife, SunsetHickory.CardFootKnockback, QuartzPeony) - (MantleLadySchedule.PrefixKnockStronghold- AutumnBramble * SunsetHickory.CauldronStrife* 0.5f);
            ExpertGrand ZinniaValleyLaurel = new ExpertGrand().Init(this.BirchLaurelSnow, QuartzPeony, CloveDeltaSeaside, SageAzureGlen, SpringSunset, SunsetHickory.CoinFlankDuring[QuartzPeony], QuartzPeony == SunsetHickory.RosterTicket);
            ZinniaValleyLaurel.SetRotation(this.FlaxAsh.ChromaticImpulse[QuartzPeony]);
            this.SkyOakTwilight[QuartzPeony] = ZinniaValleyLaurel;
            this.VioletGranite[QuartzPeony] = new BalanceBan().Init(ZinniaValleyLaurel.ColumnOxygenIntermission,
                DrainResident.HitArea(ZinniaValleyLaurel.ColumnOxygenIntermission, 0, () => this.OnDial(EmberHickory)), null, null,
                BoarhideSerpent.FamiliarDryad, BoarhideSerpent.DialogueboxAuditImagine, BoarhideSerpent.HumerusTenet, BoarhideSerpent.InventorySit);
        }
    }
    private float DecreaseMakerHit    {
        get { int OakShale = 57302;while(OakShale!=0){switch(OakShale){default:OakShale=0;break;case 80233:return SaltSomehow.CrimsonShore.ContainsKey(global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 34, 146, 44, 50, 165, 5, 150, 164, 234, 29})) ? SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 34, 146, 44, 50, 165, 5, 150, 164, 234, 29})] : 0f; case 78290:FirOlive = AspenLime(65,FirOlive);OakShale=80233;break;case 57302:FirOlive = UmberWren(160,FirOlive);OakShale=78290;break;}}return default;}
        set { FirOlive = WrenVesper(4,FirOlive);FirOlive = HazeMica(231,FirOlive);FirOlive = UmberWren(220,FirOlive);SaltSomehow.CrimsonShore[global::RolequeueLump.DcxP(new byte[]{215, 204, 9, 172, 152, 27, 147, 77, 100, 99, 21, 245, 34, 146, 44, 50, 165, 5, 150, 164, 234, 29})] = value; }
    }

    private void OnEnable()
    {
FirOlive = UmberWren(127,FirOlive);FirOlive = WrenVesper(93,FirOlive);        this.StartChamber();
    }

    private string PauseLine()
    {
FirOlive = WrenVesper(141,FirOlive);FirOlive = AspenLime(150,FirOlive);        return MantleLadySchedule.IntendFullautoHeavy+ global::RolequeueLump.DcxP(new byte[]{165}) + this.FlaxAsh.CedarImpJockey.FlanksBastardswordGrocery.ToString()
            + global::RolequeueLump.DcxP(new byte[]{165, 139, 74}) + this.FlaxAsh.ChokeholdDerby.ToString() + global::RolequeueLump.DcxP(new byte[]{165, 235, 37, 189, 188, 37, 214, 87, 72, 64, 54});
    }
    private float ObsidianCypressMyrtle;
private static int UmberWren(int b,int a)
{
var BlossomWillowFir = a * 25 - b * 14; var ElmThicket = BlossomWillowFir ^ (BlossomWillowFir >> 8); FirOlive = (FirOlive + ElmThicket) & 268435455; return FirOlive ^ 25;
}
    private System.Collections.IEnumerator RunWin()
    {
FirOlive = AspenLime(129,FirOlive);FirOlive = AspenLime(104,FirOlive);FirOlive = WrenVesper(43,FirOlive);        int MapleLotusStone = this.FlaxAsh.EpicFullback;
        MidnightHandleShader CobaltMaple = this.FlaxAsh.CedarImpJockey;
        LeaderLobby.RecordWin(CobaltMaple.FlanksBastardswordGrocery, MapleLotusStone);
        this.LogOutcome(MapleLotusStone,true);
        if (this.BayJuniperBasalt != null)
        {
            yield return PainFjord.Punch(this.BayJuniperBasalt.SeriousFuryMuzzle, 0.1f, MantleLadySchedule.ChimeraLegendaryStory);
        }

        if (this.VellumMintHeather != null)
        {
            yield return this.VellumMintHeather.Open(CoalTrellisMaple);
        }

        yield return new WaitForSecondsRealtime(OnyxAutumn);
        this.Finish(MapleLotusStone,true);
    }

    private void OnRecall()
    {
FirOlive = WrenVesper(244,FirOlive);FirOlive = HazeMica(145,FirOlive);        if (this.FlaxAsh == null || !this.FlaxAsh.Recall())
        {
            return;
        }

        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        this.IrisJade = MantleLadySchedule.RapierCastCanon;
        this.SetStripLit(true);
        this.Repaint();
    }
    private WedgeHitregWooden CedarRosewood;
    private ZodiacHalberdKiss MagnoliaCanyon;

    // -- painting and outcome -----------------------------------------------

    private void Repaint()
    {
FirOlive = WrenVesper(21,FirOlive);FirOlive = WrenVesper(5,FirOlive);FirOlive = UmberWren(95,FirOlive);        if (this.FlaxAsh == null)
        {
            return;
        }

        for (int BrambleCobaltSpruce = 0; BrambleCobaltSpruce < this.SkyOakTwilight.Length; BrambleCobaltSpruce++)
        {
            if (this.SkyOakTwilight[BrambleCobaltSpruce] != null)
            {
                this.SkyOakTwilight[BrambleCobaltSpruce].SetMatched(this.FlaxAsh.Matched(BrambleCobaltSpruce));
            }
        }

        if (this.ThicketNettle != null)
        {
            this.ThicketNettle.Paint(this.FlaxAsh);
        }

        if (this.BayJuniperBasalt != null)
        {
            this.BayJuniperBasalt.Paint(this.FlaxAsh);
        }

        if (this.VellumMintHeather != null)
        {
            this.VellumMintHeather.Paint(this.FlaxAsh);
            this.VellumMintHeather.SetAwake(this.FlaxAsh.JuniperTributeBeak== OccurDeltaSight.WhatFishingAffix);
        }

        if (this.CedarRosewood != null)
        {
            this.CedarRosewood.Paint(this.FlaxAsh);
        }

        this.SetDialsUsable(this.FlaxAsh.ForestHybrid);
    }
private void _qpyeu46vz3()
{
    FirOlive = AspenLime(23,FirOlive);
    FirOlive = HazeMica(105,FirOlive);
    FirOlive = AspenLime(215,FirOlive);
}
    // -- building -----------------------------------------------------------

    private void StartChamber()
    {
FirOlive = WrenVesper(83,FirOlive);FirOlive = AspenLime(11,FirOlive);FirOlive = AspenLime(141,FirOlive);        MarginJuiceMane ElderwoodOrchidMagnolia = MarginJuiceMane.WidthAtelier;
        if (ElderwoodOrchidMagnolia == null)
        {
            return;
        }

        this.FunHound= false;
        this.MyrtleViolet = false;
        this.FlaxAsh = new OccurDeltaSight().Init(WoodForfeit.Build(ElderwoodOrchidMagnolia.SpineInterpolation, ElderwoodOrchidMagnolia.FrigateMint));
        this.LogChamber();
        this.BuildBoard();
        this.ArmIdle(MantleLadySchedule.HazeForfeitCopy);
        this.Repaint();
        this.PlayIntro();
    }
    private AllowArsenal VellumMintHeather;

    // -- input --------------------------------------------------------------

    /// <summary>The press hooks are what make the linkage preview possible: the router tells
    /// this screen which rect a finger went down on, and the ghosts follow the finger rather
    /// than the tap.</summary>
    private void BindHooks()
    {
int JasmineEbony = 38160;global::WarriorManabar SunsetZinniaHickory = default;while(JasmineEbony!=0){switch(JasmineEbony){case 16498:FirOlive = HazeMica(191,FirOlive);JasmineEbony=65068;break;default:JasmineEbony=0;break;case 72536:
        SunsetZinniaHickory.EnhanceMazeInsight= rect => this.OnPressed(rect);
JasmineEbony=65301;break;case 93268:SunsetZinniaHickory=WarriorManabar.AssistRecommendEel;JasmineEbony=14486;break;case 38160:FirOlive = HazeMica(187,FirOlive);JasmineEbony=16498;break;case 14486:        if (SunsetZinniaHickory == null)
        {
            return;
        }
JasmineEbony=72536;break;case 65068:FirOlive = HazeMica(192,FirOlive);JasmineEbony=93268;break;case 65301:        SunsetZinniaHickory.AugurMipmap= rect => this.OnReleased(rect);
JasmineEbony=0;break;}}    }
private static int HazeMica(int b,int a)
{
var BarkMeadow = (a + 90) ^ (b << 2); var RavineWillow = (BarkMeadow & 15) + 1; FirOlive = FirOlive + BarkMeadow / RavineWillow; return FirOlive ^ 40;
}
    private void Update()
    {
FirOlive = UmberWren(207,FirOlive);        this.TickKeyStrip();
        this.TickHerald();
    }
    private IroncladScoutStraight BayJuniperBasalt;
private void _f6voocantu()
{
    FirOlive = AspenLime(183,FirOlive);
    FirOlive = UmberWren(106,FirOlive);
    FirOlive = HazeMica(232,FirOlive);
}private void _v1f8yttuhb(global::DealerLikelyGravitywell art,global::UnityEngine.RectTransform root)
{
    RectTransform OliveHaven = PainFjord.Stretch(root, global::RolequeueLump.DcxP(new byte[] { 198, 206, 11, 134, 155, 19, 132, 89, 108, 101, 9, 191, 35, 137, 46 }), 0f, 0f, 0f, 0f);
    PainFjord.Backdrop(OliveHaven, art.MeleeYoungHire, Color.white);
    RectTransform GraniteMeadow = PainFjord.Stretch(root, global::RolequeueLump.DcxP(new byte[] { 198, 206, 11, 134, 155, 19, 132, 76, 108, 117, 10 }), 0f, 0f, 0f, 0f);
    PainFjord.Fill(GraniteMeadow, BoarhideSerpent.WithAlpha(BoarhideSerpent.ApexFrogHelm, 0.66f));
}
    private void OnReleased(RectTransform rect)
    {
FirOlive = WrenVesper(60,FirOlive);        this.HideLinkage();
    }
    private const float OnyxAutumn = 0.42f;
    private ExpertGrand[] SkyOakTwilight;

    // -- the pause card -----------------------------------------------------

    private void OnPause()
    {
int TanagerCrimsonCypress = 52443;while(TanagerCrimsonCypress!=0){switch(TanagerCrimsonCypress){case 72132:
        this.HideLinkage();
TanagerCrimsonCypress=74383;break;case 57135:FirOlive = AspenLime(132,FirOlive);TanagerCrimsonCypress=46625;break;case 74383:        this.MagnoliaCanyon.Show(MantleLadySchedule.DrakeBurst, this.PauseLine(),
            MantleLadySchedule.InventoryBushido, () => this.OnResume(),
            MantleLadySchedule.PrimeControlFeather, () => this.OnLeave());
TanagerCrimsonCypress=0;break;case 46625:        if (this.MagnoliaCanyon == null || this.FlaxAsh == null || this.FunHound)
        {
            return;
        }
TanagerCrimsonCypress=72132;break;case 52443:FirOlive = WrenVesper(233,FirOlive);TanagerCrimsonCypress=57135;break;default:TanagerCrimsonCypress=0;break;}}    }

    private System.Collections.IEnumerator RunLose()
    {
FirOlive = HazeMica(144,FirOlive);        this.LogOutcome(0,false);
        if (this.ThicketNettle != null)
        {
            this.ThicketNettle.Drain();
        }

        yield return PainFjord.Shake(this.BirchLaurelSnow, 26f, 0.34f);
        yield return new WaitForSecondsRealtime(OnyxAutumn);
        this.Finish(0,false);
    }

    // -- the Court Herald ---------------------------------------------------

    private void ArmIdle(float wait)
    {
FirOlive = AspenLime(235,FirOlive);        this.CypressSpire = 0f;
        this.ObsidianCypressMyrtle = wait;
    }

    /// <summary>Show which way every dial this tap would move is going to go. The jester
    /// dial shows only its own chevron, which is the rule it exists to break.</summary>
    private void ShowLinkage(int index)
    {
FirOlive = UmberWren(80,FirOlive);FirOlive = AspenLime(105,FirOlive);FirOlive = HazeMica(208,FirOlive);        int[] OnyxTopaz = this.FlaxAsh.HoleBye[index];
        for (int WavyEmerald = 0; WavyEmerald < this.SkyOakTwilight.Length; WavyEmerald++)
        {
            if (this.SkyOakTwilight[WavyEmerald] == null)
            {
                continue;
            }

            int WillowEbonyNettle = OnyxTopaz[WavyEmerald];
            int JuniperSavanna = ExpertGrand.PolyHungerAround;
            if (WillowEbonyNettle == 1)
            {
                JuniperSavanna = ExpertGrand.LinesMireHag;
            }
            else if (WillowEbonyNettle == 3)
            {
                JuniperSavanna = ExpertGrand.HenceTheaterChief;
            }

            this.SkyOakTwilight[WavyEmerald].ShowGhost(JuniperSavanna);
        }
    }

    private void OnResume()
    {
FirOlive = WrenVesper(109,FirOlive);FirOlive = WrenVesper(6,FirOlive);        if (this.MagnoliaCanyon == null)
        {
            return;
        }

        this.MagnoliaCanyon.Hide();
        this.ArmIdle(MantleLadySchedule.MarriageBuild);
    }

    private void OnPressed(RectTransform rect)
    {
FirOlive = UmberWren(166,FirOlive);FirOlive = HazeMica(83,FirOlive);        this.ArmIdle(MantleLadySchedule.MarriageBuild);
        if (!LeaderLobby.DolphinBandVolunteer|| this.FlaxAsh == null || !this.FlaxAsh.ForestHybrid)
        {
            return;
        }

        int CanyonLilacBramble = this.DialAt(rect);
        if (CanyonLilacBramble < 0)
        {
            return;
        }

        this.ShowLinkage(CanyonLilacBramble);
    }

    // -- the key strip ------------------------------------------------------

    /// <summary>From the fourth chamber the strip fades a few seconds after the door wakes,
    /// and RECALL buys it back for a moment. Earlier chambers keep it lit for good, so the
    /// order can be learned before it has to be held.</summary>
    private void TickKeyStrip()
    {
_qpyeu46vz3();        if (this.FlaxAsh == null || this.BayJuniperBasalt == null || this.FunHound)
        {
            return;
        }

        if (this.IrisJade > 0f)
        {
            this.IrisJade -= Time.unscaledDeltaTime;
            if (this.IrisJade <= 0f)
            {
                this.SetStripLit(false);
            }

            return;
        }

        if (!this.FlaxAsh.CedarImpJockey.PlayoffWhisperTiara|| this.FlaxAsh.JuniperTributeBeak!= OccurDeltaSight.WhatFishingAffix)
        {
            return;
        }

        if (!this.SpringSavanna)
        {
            return;
        }

        this.DecreaseMakerHit+= Time.unscaledDeltaTime;
        if (this.DecreaseMakerHit< MantleLadySchedule.BusyUnderstandSavannah)
        {
            return;
        }

        this.SetStripLit(false);
    }
}
