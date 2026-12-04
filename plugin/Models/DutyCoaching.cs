using System;
using System.Collections.Generic;

namespace Azem.Models;

public sealed class DutySessionSummary
{
    public string DutyName { get; set; } = "Duty";
    public string? FightId { get; set; }
    public string? ContentType { get; set; }
    public bool Cleared { get; set; }
    public int LocalDeaths { get; set; }
    public int PartyWipes { get; set; }
    public int Recommences { get; set; }
    public TimeSpan Duration { get; set; }
    public DateTimeOffset EndedAt { get; set; } = DateTimeOffset.Now;

    public string JobName { get; set; } = "Adventurer";
    public string Role { get; set; } = "Overview";
    public string PerformanceNote { get; set; } = string.Empty;

    public List<string> WhatWentWell { get; set; } = [];
    public List<string> WatchNextTry { get; set; } = [];

    /// <summary>Private timeline engine report when a fight pack was armed.</summary>
    public string TimelineSummary { get; set; } = string.Empty;
    public bool TimelineActive { get; set; }
    public List<string> TimelineCueLines { get; set; } = [];
}

public sealed class LocalReflection
{
    public string PrideSummary { get; set; } = string.Empty;
    public string? FightId { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Coaching lines saved with the reflection (private).</summary>
    public List<string> WentWell { get; set; } = [];
    public List<string> WatchNext { get; set; } = [];
}
