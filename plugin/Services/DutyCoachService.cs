using System;
using System.Collections.Generic;
using System.Linq;
using Azem.Content;
using Azem.Models;
using Azem.Timeline;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.DutyState;
using Dalamud.Plugin.Services;

namespace Azem.Services;

/// <summary>
/// Soft coaching from YOUR night: job/role, deaths, wipes, clear quality.
/// Picks “did well” + “watch next” from that pattern + the fight brief.
/// No party ranks / parse scoreboards.
/// </summary>
public sealed class DutyCoachService : IDisposable
{
    private readonly Plugin plugin;
    private DateTimeOffset? sessionStartedAt;
    private int localDeaths;
    private int partyWipes;
    private int recommences;
    private bool wasDead;
    private string dutyName = "Duty";
    private string? fightId;
    private string? contentType;
    private bool inDutySession;
    private string jobName = "Adventurer";
    private string role = "Overview";

    public DutySessionSummary? Latest { get; private set; }
    public event Action<DutySessionSummary>? SessionCoached;

    public DutyCoachService(Plugin plugin)
    {
        this.plugin = plugin;
        Plugin.DutyState.DutyStarted += OnDutyStarted;
        Plugin.DutyState.DutyRecommenced += OnDutyRecommenced;
        Plugin.DutyState.DutyWiped += OnDutyWiped;
        Plugin.DutyState.DutyCompleted += OnDutyCompleted;
        Plugin.Framework.Update += OnFrameworkUpdate;
        Plugin.ClientState.TerritoryChanged += OnTerritoryChanged;
    }

    public void Dispose()
    {
        Plugin.DutyState.DutyStarted -= OnDutyStarted;
        Plugin.DutyState.DutyRecommenced -= OnDutyRecommenced;
        Plugin.DutyState.DutyWiped -= OnDutyWiped;
        Plugin.DutyState.DutyCompleted -= OnDutyCompleted;
        Plugin.Framework.Update -= OnFrameworkUpdate;
        Plugin.ClientState.TerritoryChanged -= OnTerritoryChanged;
    }

    private void OnDutyStarted(IDutyStateEventArgs args) => BeginSession(args, resetCounters: true);

    private void OnDutyRecommenced(IDutyStateEventArgs args)
    {
        if (!inDutySession)
            BeginSession(args, resetCounters: false);
        else
            RefreshDutyIdentity(args);

        recommences++;
        CaptureJob();
    }

    private void OnDutyWiped(IDutyStateEventArgs args)
    {
        if (!inDutySession)
            BeginSession(args, resetCounters: false);
        partyWipes++;
        wasDead = false;
        CaptureJob();
    }

    private void OnDutyCompleted(IDutyStateEventArgs args)
    {
        if (!inDutySession)
            BeginSession(args, resetCounters: false);

        RefreshDutyIdentity(args);
        CaptureJob();
        FinishSession(cleared: true);
    }

    private void OnTerritoryChanged(uint territory)
    {
        // Left the instance after prog without a clear — still coach kindly.
        if (inDutySession && partyWipes + localDeaths > 0 && !Plugin.DutyState.IsDutyStarted)
            FinishSession(cleared: false);
    }

    private void BeginSession(IDutyStateEventArgs args, bool resetCounters)
    {
        inDutySession = true;
        sessionStartedAt ??= DateTimeOffset.Now;
        if (resetCounters)
        {
            localDeaths = 0;
            partyWipes = 0;
            recommences = 0;
            sessionStartedAt = DateTimeOffset.Now;
        }

        wasDead = false;
        RefreshDutyIdentity(args);
        CaptureJob();
    }

    private void RefreshDutyIdentity(IDutyStateEventArgs args)
    {
        try
        {
            if (args.ContentFinderCondition.IsValid)
            {
                var row = args.ContentFinderCondition.Value;
                dutyName = row.Name.ToString();
                if (string.IsNullOrWhiteSpace(dutyName))
                    dutyName = "Duty";
            }
        }
        catch
        {
            dutyName = "Duty";
        }

        var match = MatchFight(dutyName);
        fightId = match?.Id;
        contentType = match is null ? null : FightCatalog.ContentTypeFor(match.Id);
    }

    private void CaptureJob()
    {
        try
        {
            var player = Plugin.ObjectTable.LocalPlayer;
            if (player is null)
                return;

            var job = player.ClassJob;
            if (job.IsValid)
            {
                var abbr = job.Value.Abbreviation.ToString();
                var name = job.Value.Name.ToString();
                jobName = !string.IsNullOrWhiteSpace(abbr) ? abbr : (name ?? "Adventurer");
                role = RoleFromJobId(job.RowId);
            }
        }
        catch
        {
            // keep previous
        }
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        if (!inDutySession)
            return;

        var player = Plugin.ObjectTable.LocalPlayer;
        if (player is null)
            return;

        CaptureJob();

        var dead = player.IsDead || player.CurrentHp == 0;
        if (dead && !wasDead)
        {
            // Only count combat deaths as performance signal when possible.
            var inCombat = Plugin.Condition[ConditionFlag.InCombat]
                           || Plugin.Condition[ConditionFlag.BoundByDuty]
                           || Plugin.Condition[ConditionFlag.BoundByDuty56];
            if (inCombat || Plugin.DutyState.IsDutyStarted)
                localDeaths++;
        }

        wasDead = dead;
    }

    private void FinishSession(bool cleared)
    {
        if (!inDutySession)
            return;

        var duration = sessionStartedAt is null
            ? TimeSpan.Zero
            : DateTimeOffset.Now - sessionStartedAt.Value;

        CaptureJob();

        var snap = new PerformanceSnap(
            cleared,
            localDeaths,
            partyWipes,
            recommences,
            duration,
            role,
            jobName,
            fightId,
            contentType,
            dutyName);

        var wentWell = BuildWentWell(snap);
        var watch = BuildWatchNext(snap);

        var timeline = plugin.CombatSense.CaptureReport();
        if (timeline.EngineActive)
        {
            // Timeline-specific coaching leads; soft death/wipe coaching still fills gaps.
            if (timeline.WhatWentWell.Count > 0)
                wentWell = timeline.WhatWentWell.Concat(wentWell).Distinct().Take(6).ToList();
            if (timeline.WatchNextTry.Count > 0)
                watch = timeline.WatchNextTry.Concat(watch).Distinct().Take(6).ToList();

            if (!string.IsNullOrWhiteSpace(timeline.FightId))
                fightId ??= timeline.FightId;
        }

        var summary = new DutySessionSummary
        {
            DutyName = dutyName,
            FightId = fightId,
            ContentType = contentType,
            Cleared = cleared,
            LocalDeaths = localDeaths,
            PartyWipes = partyWipes,
            Recommences = recommences,
            Duration = duration,
            EndedAt = DateTimeOffset.Now,
            JobName = jobName,
            Role = role,
            PerformanceNote = DescribePattern(snap),
            WhatWentWell = wentWell,
            WatchNextTry = watch,
            TimelineActive = timeline.EngineActive,
            TimelineSummary = timeline.SummaryLine,
            TimelineCueLines = timeline.Cues
                .Where(c => c.TimesSeen > 0)
                .Select(FormatCueLine)
                .ToList()
        };

        Latest = summary;
        inDutySession = false;
        sessionStartedAt = null;

        try
        {
            SessionCoached?.Invoke(summary);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "Azem coaching callback failed");
        }

        Plugin.Log.Information(
            $"Azem coaching: {(cleared ? "clear" : "prog end")} · {jobName}/{role} · deaths={localDeaths} · wipes={partyWipes} · {dutyName}");
    }

    public readonly record struct PerformanceSnap(
        bool Cleared,
        int Deaths,
        int Wipes,
        int Recommences,
        TimeSpan Duration,
        string Role,
        string JobName,
        string? FightId,
        string? ContentType,
        string DutyName);

    private static string FormatCueLine(CueResult c)
    {
        var mark = c.TimesDied > 0 ? "review" : "lived";
        return $"{c.Cue.DisplayName}: seen {c.TimesSeen} · lived {c.TimesSurvived} · died {c.TimesDied} ({mark})";
    }

    public static string DescribePattern(PerformanceSnap s)
    {
        if (s.Cleared && s.Deaths == 0 && s.Wipes == 0)
            return $"Clean clear on {s.JobName} — strong feet tonight.";
        if (s.Cleared && s.Deaths == 0 && s.Wipes > 0)
            return $"You stayed up on {s.JobName} while the room wiped {s.Wipes}× — that’s stabilizing.";
        if (s.Cleared && s.Deaths > 0)
            return $"Cleared on {s.JobName} after {s.Deaths} personal death{(s.Deaths == 1 ? "" : "s")} — recovery is part of raiding.";
        if (!s.Cleared && s.Wipes + s.Recommences > 0)
            return $"Prog night on {s.JobName} — {s.Wipes} wipe{(s.Wipes == 1 ? "" : "s")}, still showing up.";
        return $"Session on {s.JobName} ({s.Role}).";
    }

    public static List<string> BuildWentWell(PerformanceSnap s)
    {
        var lines = new List<string>();

        if (s.Cleared)
            lines.Add($"You cleared {s.DutyName} on {s.JobName}.");

        if (s.Cleared && s.Deaths == 0)
            lines.Add("You never went down — your survival answers held.");
        else if (s.Cleared && s.Deaths == 1)
            lines.Add("One death and you still finished. Getting raised and locking back in matters.");
        else if (s.Cleared && s.Deaths >= 2)
            lines.Add($"You died {s.Deaths} times and still cleared. That persistence is real performance.");

        if (s.Cleared && s.Deaths == 0 && s.Wipes > 0)
            lines.Add($"Party wiped {s.Wipes}× and you stayed standing — you were a calm anchor for the room.");
        else if (s.Cleared && s.Wipes > 0)
            lines.Add($"After {s.Wipes} wipe{(s.Wipes == 1 ? "" : "s")}, you recommenced and took the clear.");

        if (!s.Cleared && s.Wipes > 0)
            lines.Add($"You took {s.Wipes} wipe{(s.Wipes == 1 ? "" : "s")} and kept coming back — that’s prog performance.");

        if (s.Recommences >= 2)
            lines.Add($"You recommenced {s.Recommences} times. Showing up again is the skill.");

        if (s.Duration >= TimeSpan.FromMinutes(30))
            lines.Add("Long session focus — you didn’t bail when it got hard.");
        else if (s.Cleared && s.Deaths == 0 && s.Wipes == 0 && s.Duration < TimeSpan.FromMinutes(15) && s.Duration > TimeSpan.Zero)
            lines.Add("Clean and efficient clear — your reads were on time.");

        // Role-flavored pride
        lines.Add(s.Role switch
        {
            "Tank" when s.Cleared && s.Deaths == 0 =>
                "As tank, living the whole duty usually means your mit and facing helped the room read the arena.",
            "Healer" when s.Cleared && s.Deaths == 0 =>
                "As healer, staying up means your feet kept the second-chance machine online.",
            "Healer" when s.Cleared && s.Wipes > 0 =>
                "As healer, pushing a clear after wipes means your raises and calm mattered.",
            "Melee" when s.Cleared && s.Deaths == 0 =>
                "As melee, a no-death clear means you dropped uptime for cleaves/baits when it counted.",
            "Ranged" when s.Cleared && s.Deaths == 0 =>
                "As ranged, living through it often means your bait distance and safe sides were honest.",
            "Caster" when s.Cleared && s.Deaths == 0 =>
                "As caster, a no-death clear means you slid or dropped casts instead of greed-firing.",
            "Tank" when s.Deaths > 0 && s.Cleared =>
                "Tank deaths happen — clearing after means you reset mit and kept the boss readable.",
            _ when s.Cleared =>
                $"Playing {s.JobName} through a clear is the performance that matters tonight.",
            _ =>
                $"You put {s.JobName} into the arena. That counts."
        });

        return lines.Distinct().Take(5).ToList();
    }

    public static List<string> BuildWatchNext(PerformanceSnap s)
    {
        var focus = InferFocus(s);
        var role = string.IsNullOrWhiteSpace(s.Role) ? "Overview" : s.Role;
        var pool = CollectTipPool(s.FightId, s.ContentType, role);

        var ranked = pool
            .Select(tip => (tip, score: ScoreTip(tip, focus, role)))
            .OrderByDescending(t => t.score)
            .ThenBy(t => t.tip.Length)
            .Select(t => t.tip)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(4)
            .ToList();

        // Always lead with a performance-specific coaching line.
        var lead = focus switch
        {
            Focus.Survival =>
                $"Next try on {s.JobName}: treat the first telegraph you recognize as a move cue — don’t wait for the hit.",
            Focus.RoomSupport =>
                $"Next try on {s.JobName}: you lived — watch for understaffed soaks/towers and be the early body.",
            Focus.ProgOneCue =>
                $"Next try on {s.JobName}: pick ONE wipe cue to own before the pull (ask the group which wall).",
            Focus.Polish =>
                $"Next try on {s.JobName}: keep the clean feet, then add one job nicety (mit window, bait distance, or cast slide).",
            _ =>
                $"Next try on {s.JobName}: reread your {role} brief’s ‘watch for’ before you queue."
        };

        ranked.Insert(0, lead);
        return ranked.Distinct(StringComparer.OrdinalIgnoreCase).Take(5).ToList();
    }

    // Overload used by UI role combo
    public static List<string> BuildWatchNext(string? fightId, string? contentType, string role = "Overview")
        => BuildWatchNext(new PerformanceSnap(
            true, 0, 0, 0, TimeSpan.Zero, role, role, fightId, contentType, "Duty"));

    public static List<string> BuildWatchNextForUi(DutySessionSummary summary, string role)
    {
        var snap = new PerformanceSnap(
            summary.Cleared,
            summary.LocalDeaths,
            summary.PartyWipes,
            summary.Recommences,
            summary.Duration,
            role,
            summary.JobName,
            summary.FightId,
            summary.ContentType,
            summary.DutyName);
        return BuildWatchNext(snap);
    }

    private enum Focus
    {
        Survival,
        RoomSupport,
        ProgOneCue,
        Polish
    }

    private static Focus InferFocus(PerformanceSnap s)
    {
        if (!s.Cleared || s.Wipes >= 3)
            return Focus.ProgOneCue;
        if (s.Deaths > 0)
            return Focus.Survival;
        if (s.Wipes > 0 && s.Deaths == 0)
            return Focus.RoomSupport;
        return Focus.Polish;
    }

    private static List<string> CollectTipPool(string? fightId, string? contentType, string role)
    {
        var pool = new List<string>();

        if (!string.IsNullOrWhiteSpace(fightId))
        {
            var cards = BriefCatalog.ForFight(fightId);
            var card = cards.FirstOrDefault(c => c.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                       ?? cards.FirstOrDefault(c => c.Role == "Overview")
                       ?? cards.FirstOrDefault();

            if (card is not null)
            {
                if (card.WatchFor is { Length: > 0 })
                    pool.AddRange(card.WatchFor);
                if (card.IfYouSeeThis is { Length: > 0 })
                    pool.AddRange(card.IfYouSeeThis);
                if (card.DoTheseThings is { Length: > 0 })
                    pool.AddRange(card.DoTheseThings);
                if (card.JobNotes is { Length: > 0 })
                    pool.AddRange(card.JobNotes);
            }
        }

        if (pool.Count == 0)
        {
            pool.Add("Glowing floor → leave unless it’s a soak");
            pool.Add("Stack → share · Spread → space · Tower → step in if it’s yours");
            pool.Add("Tankbuster → tanks mitigate; others avoid frontals");
            if (contentType is "extreme" or "savage" or "ultimate")
                pool.Add("Move when you recognize the cue — earlier than Normal instincts");
        }

        return pool;
    }

    private static int ScoreTip(string tip, Focus focus, string role)
    {
        var t = tip.ToLowerInvariant();
        var score = 0;

        static bool Has(string hay, params string[] needles) => needles.Any(n => hay.Contains(n, StringComparison.Ordinal));

        switch (focus)
        {
            case Focus.Survival:
                if (Has(t, "floor", "cleave", "safe", "spread", "bait", "dodge", "move", "leave", "donut", "half-room", "line", "telegraph"))
                    score += 5;
                if (Has(t, "parse", "damage", "uptime", "gcd"))
                    score -= 2;
                break;
            case Focus.RoomSupport:
                if (Has(t, "soak", "tower", "help", "raise", "stack", "understaff", "party", "shield", "mit"))
                    score += 5;
                if (Has(t, "personal bait far"))
                    score += 1;
                break;
            case Focus.ProgOneCue:
                if (Has(t, "wall", "checkpoint", "ask", "assignment", "one", "call", "plan", "before the pull", "cue"))
                    score += 5;
                if (Has(t, "wipe", "recognize", "earlier"))
                    score += 3;
                break;
            case Focus.Polish:
                if (Has(t, "tower", "tether", "mit", "invuln", "slide", "preposition", "distance", "job"))
                    score += 4;
                if (Has(t, "cast", "bait", "outer"))
                    score += 2;
                break;
        }

        // Prefer tips that mention the player's role lane.
        if (role is "Tank" && Has(t, "tank", "buster", "face", "mit", "invuln"))
            score += 3;
        if (role is "Healer" && Has(t, "heal", "raise", "shield", "raidwide"))
            score += 3;
        if (role is "Melee" && Has(t, "melee", "positional", "uptime", "bait"))
            score += 2;
        if (role is "Ranged" && Has(t, "ranged", "far", "outer", "distance"))
            score += 2;
        if (role is "Caster" && Has(t, "cast", "slide", "blm", "caster"))
            score += 2;

        return score;
    }

    private static string RoleFromJobId(uint jobId) => jobId switch
    {
        19 or 21 or 32 or 37 => "Tank",          // PLD WAR DRK GNB
        24 or 28 or 33 or 40 => "Healer",        // WHM SCH AST SGE
        20 or 22 or 30 or 34 or 39 or 41 => "Melee", // MNK DRG NIN SAM RPR VPR
        23 or 31 or 38 => "Ranged",              // BRD MCH DNC
        25 or 27 or 35 or 42 => "Caster",        // BLM SMN RDM PCT
        1 or 3 => "Tank",                        // GLA MRD
        6 or 26 => "Healer",                     // CNJ ACN (SCH path — still healer-leaning early)
        _ => "Overview"
    };

    private static FightOption? MatchFight(string dutyName)
    {
        if (string.IsNullOrWhiteSpace(dutyName))
            return null;

        var all = FightCatalog.ContentTypes
            .SelectMany(t => FightCatalog.ForContent(t))
            .Where(f => !f.Id.EndsWith("-any", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var exact = all.FirstOrDefault(f =>
            f.DisplayName.Equals(dutyName, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
            return exact;

        var contains = all
            .Where(f => f.DisplayName.Contains(dutyName, StringComparison.OrdinalIgnoreCase)
                        || dutyName.Contains(StripSuffix(f.DisplayName), StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f.DisplayName.Length)
            .ToList();

        return contains.FirstOrDefault();
    }

    private static string StripSuffix(string display)
    {
        var cut = display.IndexOf(" — ", StringComparison.Ordinal);
        if (cut > 0)
            return display[..cut].Trim();
        cut = display.IndexOf(" - ", StringComparison.Ordinal);
        return cut > 0 ? display[..cut].Trim() : display;
    }
}
