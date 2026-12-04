using System;
using System.Collections.Generic;
using System.Linq;

namespace Azem.Timeline;

/// <summary>
/// Matches live casts/deaths to curated + universal cues, and tracks each dangerous
/// cast by real action name for accurate After Duty coaching on every duty.
/// </summary>
public sealed class TimelineEngine
{
    private FightTimeline? active;
    private bool universalMode;
    private readonly Dictionary<string, CueResult> results = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<ActiveWindow> windows = [];

    private sealed class ActiveWindow
    {
        public required string ResultKey { get; init; }
        public required DateTime EndsAt { get; init; }
        public bool Resolved { get; set; }
    }

    public bool IsActive => active is not null;
    public string? ActiveFightId => active?.FightId;
    public string? ActiveFightName => active?.DisplayName;

    public void Start(FightTimeline timeline, bool universalMode = false)
    {
        active = timeline;
        this.universalMode = universalMode;
        results.Clear();
        windows.Clear();
        foreach (var cue in timeline.Cues)
        {
            results[cue.Id] = new CueResult
            {
                Cue = cue,
                Outcome = CueOutcome.NotSeen
            };
        }
    }

    public void Stop()
    {
        active = null;
        windows.Clear();
    }

    public void OnCastDetected(uint actionId, string actionName, float totalCastTime, DateTime now)
        => TrackAction(actionId, actionName, totalCastTime, now, source: "cast");

    /// <summary>ActionEffect packet — catches instant resolves / non-polled actions.</summary>
    public void OnNetworkAction(uint actionId, string actionName, bool hitsLocalPlayer, float castTimeGuess, DateTime now)
    {
        if (active is null)
            return;

        // Prefer tracking anything that hits you or looks dangerous by name.
        var category = CastClassifier.Classify(actionName, hitsLocalPlayer ? 2f : castTimeGuess);
        if (category == CastCategory.None && !hitsLocalPlayer)
            return;

        if (category == CastCategory.None && hitsLocalPlayer)
            category = CastCategory.Dangerous;

        TrackAction(actionId, actionName, Math.Max(castTimeGuess, hitsLocalPlayer ? 1.5f : 0.8f), now, source: "net", categoryOverride: category);
    }

    /// <summary>Ground/lockon telegraph VFX with no cast bar.</summary>
    public void OnVfxTelegraph(string path, string friendlyName, CastCategory category, DateTime now)
    {
        if (active is null || !active.TrackAllDangerousCasts)
            return;

        if (category == CastCategory.None)
            category = CastCategory.Floor;

        var key = $"vfx:{StableHash(path)}";
        if (!results.TryGetValue(key, out var dyn))
        {
            var label = string.IsNullOrWhiteSpace(friendlyName) ? CastClassifier.DisplayName(category) : friendlyName;
            var cue = new TimelineCue
            {
                Id = key,
                DisplayName = $"VFX · {label}",
                Kind = CueKind.Survive,
                MatchCategories = [category],
                WindowMs = 7500,
                SurvivedTip = $"You lived a ground telegraph ({label}).",
                WatchTip = $"Next try: leave/resolve the {label} telegraph earlier — that VFX means danger is coming.",
                IsDynamic = true
            };
            dyn = new CueResult { Cue = cue, Outcome = CueOutcome.NotSeen };
            results[key] = dyn;
        }

        dyn.LastActionName = friendlyName;
        NoteSeen(key, friendlyName, now, results[key].Cue.WindowMs);

        // Also bump matching category buckets.
        foreach (var cue in active.Cues)
        {
            if (cue.MatchCategories.Contains(category))
                NoteSeen(cue.Id, friendlyName, now, cue.WindowMs);
        }
    }

    private void TrackAction(
        uint actionId,
        string actionName,
        float totalCastTime,
        DateTime now,
        string source,
        CastCategory? categoryOverride = null)
    {
        if (active is null)
            return;

        var category = categoryOverride ?? CastClassifier.Classify(actionName, totalCastTime);

        foreach (var cue in active.Cues)
        {
            if (!Matches(cue, actionId, actionName, category))
                continue;

            NoteSeen(cue.Id, actionName, now, cue.WindowMs);
        }

        if (!active.TrackAllDangerousCasts || category == CastCategory.None)
            return;

        var key = $"dyn:{actionId}";
        if (!results.TryGetValue(key, out var dyn))
        {
            var label = string.IsNullOrWhiteSpace(actionName)
                ? CastClassifier.DisplayName(category)
                : actionName;
            var cue = new TimelineCue
            {
                Id = key,
                DisplayName = source == "net" ? $"{label}" : label,
                Kind = category == CastCategory.Raidwide ? CueKind.Raidwide : CueKind.Survive,
                MatchCategories = [category],
                ActionIds = [actionId],
                WindowMs = WindowFor(category, totalCastTime),
                SurvivedTip = CastClassifier.SurvivedTip(category, label),
                WatchTip = CastClassifier.WatchTip(category, label),
                IsDynamic = true
            };
            dyn = new CueResult { Cue = cue, Outcome = CueOutcome.NotSeen };
            results[key] = dyn;
        }

        dyn.LastActionName = actionName;
        NoteSeen(key, actionName, now, results[key].Cue.WindowMs);
    }

    private static string StableHash(string s)
    {
        unchecked
        {
            var hash = 23;
            foreach (var c in s.ToLowerInvariant())
                hash = (hash * 31) + c;
            return hash.ToString("x");
        }
    }

    private void NoteSeen(string key, string actionName, DateTime now, int windowMs)
    {
        if (!results.TryGetValue(key, out var result))
            return;

        result.TimesSeen++;
        result.LastActionName = actionName;
        if (result.Outcome == CueOutcome.NotSeen)
            result.Outcome = CueOutcome.Survived;

        windows.Add(new ActiveWindow
        {
            ResultKey = key,
            EndsAt = now.AddMilliseconds(windowMs)
        });
    }

    public void OnLocalDeath(DateTime now)
    {
        if (active is null)
            return;

        foreach (var window in windows.Where(w => !w.Resolved && now <= w.EndsAt))
        {
            window.Resolved = true;
            if (!results.TryGetValue(window.ResultKey, out var result))
                continue;
            result.TimesDied++;
            result.Outcome = CueOutcome.DiedInWindow;
        }
    }

    public void OnPartyWipe(DateTime now)
    {
        if (active is null)
            return;

        foreach (var window in windows.Where(w => !w.Resolved && now <= w.EndsAt))
        {
            window.Resolved = true;
            if (!results.TryGetValue(window.ResultKey, out var result))
                continue;
            if (result.Outcome != CueOutcome.DiedInWindow)
                result.Outcome = CueOutcome.WipedInWindow;
        }

        windows.Clear();
    }

    public void Tick(DateTime now)
    {
        if (active is null)
            return;

        foreach (var window in windows.Where(w => !w.Resolved && now > w.EndsAt))
        {
            window.Resolved = true;
            if (!results.TryGetValue(window.ResultKey, out var result))
                continue;
            if (result.Outcome != CueOutcome.DiedInWindow && result.Outcome != CueOutcome.WipedInWindow)
            {
                result.TimesSurvived++;
                result.Outcome = CueOutcome.Survived;
            }
        }

        windows.RemoveAll(w => w.Resolved || now > w.EndsAt);
    }

    public TimelineSessionReport BuildReport()
    {
        if (active is null)
        {
            return new TimelineSessionReport
            {
                EngineActive = false,
                SummaryLine = "Timeline was not armed."
            };
        }

        foreach (var window in windows.Where(w => !w.Resolved))
        {
            window.Resolved = true;
            if (!results.TryGetValue(window.ResultKey, out var result))
                continue;
            if (result.Outcome != CueOutcome.DiedInWindow && result.Outcome != CueOutcome.WipedInWindow)
            {
                result.TimesSurvived++;
                result.Outcome = CueOutcome.Survived;
            }
        }

        windows.Clear();

        var cues = results.Values.ToList();
        var dynamic = cues.Where(c => c.Cue.IsDynamic && c.TimesSeen > 0).ToList();
        var buckets = cues.Where(c => !c.Cue.IsDynamic && c.TimesSeen > 0).ToList();
        var diedDyn = dynamic.Where(c => c.TimesDied > 0).OrderByDescending(c => c.TimesDied).ToList();
        var livedDyn = dynamic.Where(c => c.TimesDied == 0).ToList();

        var wentWell = new List<string>();
        var watch = new List<string>();

        if (dynamic.Count > 0)
        {
            var lived = livedDyn.Sum(c => c.TimesSurvived + (c.TimesSeen - c.TimesDied));
            // simpler: count cues survived cleanly
            wentWell.Add($"Cast timeline: lived {livedDyn.Count}/{dynamic.Count} distinct dangerous casts Azem saw.");
            foreach (var s in livedDyn.OrderByDescending(c => c.TimesSeen).Take(3))
                wentWell.Add(s.Cue.SurvivedTip);
        }

        foreach (var b in buckets.Where(c => c.TimesDied == 0).Take(2))
            wentWell.Add(string.IsNullOrWhiteSpace(b.Cue.SurvivedTip) ? $"You lived {b.Cue.DisplayName}." : b.Cue.SurvivedTip);

        foreach (var d in diedDyn.Take(4))
            watch.Add(d.Cue.WatchTip);

        foreach (var b in buckets.Where(c => c.TimesDied > 0).OrderByDescending(c => c.TimesDied).Take(2))
            watch.Add(string.IsNullOrWhiteSpace(b.Cue.WatchTip) ? $"Next try: focus on {b.Cue.DisplayName}." : b.Cue.WatchTip);

        if (dynamic.Count == 0 && buckets.Count == 0)
        {
            wentWell.Add("Timeline armed — no enemy casts classified yet this pull (or pulls were too short).");
            watch.Add("Next try: keep Azem loaded through boss telegraphs so cast windows can register.");
        }
        else if (diedDyn.Count == 0 && buckets.All(b => b.TimesDied == 0))
        {
            wentWell.Insert(0, $"Clean cast survival on {active.DisplayName} — every tracked window you saw, you lived.");
        }

        var summary = dynamic.Count + buckets.Count == 0
            ? $"Timeline armed for {active.DisplayName} ({(universalMode ? "universal" : "curated+universal")})."
            : diedDyn.Count == 0
                ? $"Timeline: survived {livedDyn.Count} cast(s) cleanly on {active.DisplayName}."
                : $"Timeline: review {diedDyn.Count} cast(s) that caught you on {active.DisplayName}.";

        // Prefer dynamic cues in the detail list (real action names).
        var detailCues = dynamic.Count > 0
            ? dynamic.Concat(buckets).ToList()
            : cues.Where(c => c.TimesSeen > 0).ToList();

        return new TimelineSessionReport
        {
            FightId = active.FightId,
            FightName = active.DisplayName,
            EngineActive = true,
            UniversalMode = universalMode,
            Cues = detailCues,
            WhatWentWell = wentWell.Distinct().Take(6).ToList(),
            WatchNextTry = watch.Distinct().Take(5).ToList(),
            SummaryLine = summary
        };
    }

    private static int WindowFor(CastCategory category, float castTime)
    {
        var fromCast = (int)((castTime + 2.5f) * 1000);
        var floor = category switch
        {
            CastCategory.Raidwide => 5000,
            CastCategory.Tankbuster => 5500,
            _ => 6500
        };
        return Math.Clamp(Math.Max(fromCast, floor), 4500, 12000);
    }

    private static bool Matches(TimelineCue cue, uint actionId, string actionName, CastCategory category)
    {
        if (cue.ActionIds.Length > 0 && cue.ActionIds.Contains(actionId))
            return true;

        if (cue.MatchCategories.Length > 0 && cue.MatchCategories.Contains(category))
            return true;

        if (string.IsNullOrWhiteSpace(actionName) || cue.MatchNames.Length == 0)
            return false;

        return cue.MatchNames.Any(n =>
            actionName.Contains(n, StringComparison.OrdinalIgnoreCase)
            || n.Contains(actionName, StringComparison.OrdinalIgnoreCase));
    }
}
