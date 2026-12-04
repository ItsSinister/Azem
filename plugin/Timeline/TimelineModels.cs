using System.Collections.Generic;

namespace Azem.Timeline;

public enum CueKind
{
    Survive,
    Raidwide,
    Phase
}

public enum CueOutcome
{
    NotSeen,
    Survived,
    DiedInWindow,
    WipedInWindow
}

/// <summary>One teachable moment in a fight (curated or universal category bucket).</summary>
public sealed class TimelineCue
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public CueKind Kind { get; init; } = CueKind.Survive;

    public string[] MatchNames { get; init; } = [];
    public uint[] ActionIds { get; init; } = [];
    public CastCategory[] MatchCategories { get; init; } = [];

    public int WindowMs { get; init; } = 6000;
    public string SurvivedTip { get; init; } = string.Empty;
    public string WatchTip { get; init; } = string.Empty;

    /// <summary>True for live per-action cues created during the pull.</summary>
    public bool IsDynamic { get; init; }
}

public sealed class FightTimeline
{
    public required string FightId { get; init; }
    public required string DisplayName { get; init; }
    public string[] DutyNameHints { get; init; } = [];

    /// <summary>When true, every classified enemy cast also becomes a named dynamic cue.</summary>
    public bool TrackAllDangerousCasts { get; init; } = true;

    public required TimelineCue[] Cues { get; init; }
}

public sealed class CueResult
{
    public required TimelineCue Cue { get; init; }
    public CueOutcome Outcome { get; set; } = CueOutcome.NotSeen;
    public int TimesSeen { get; set; }
    public int TimesSurvived { get; set; }
    public int TimesDied { get; set; }
    public string LastActionName { get; set; } = string.Empty;
}

public sealed class TimelineSessionReport
{
    public string FightId { get; set; } = string.Empty;
    public string FightName { get; set; } = string.Empty;
    public bool EngineActive { get; set; }
    public bool UniversalMode { get; set; }
    public List<CueResult> Cues { get; set; } = [];
    public List<string> WhatWentWell { get; set; } = [];
    public List<string> WatchNextTry { get; set; } = [];
    public string SummaryLine { get; set; } = string.Empty;
}
