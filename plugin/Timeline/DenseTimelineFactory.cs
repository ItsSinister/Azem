using System;
using System.Collections.Generic;
using System.Linq;
using Azem.Content;

namespace Azem.Timeline;

/// <summary>
/// Builds a fight-branded dense timeline for every FightCatalog entry:
/// branded category buckets + brief-derived cues (WatchFor / IfYouSeeThis).
/// Hand-authored ability packs still overlay on top via <see cref="TimelineCatalog"/>.
/// </summary>
public static class DenseTimelineFactory
{
    public static FightTimeline FromFight(FightOption fight, string contentType)
    {
        var baseTimeline = UniversalTimelineFactory.Create(fight.DisplayName, fight.Id, contentType);
        var shortName = UniversalTimelineFactory.ShortLabel(fight.DisplayName);
        var cues = new List<TimelineCue>(baseTimeline.Cues);

        var cards = BriefCatalog.ForFight(fight.Id);
        var overview = cards.FirstOrDefault(c => c.Role.Equals("Overview", StringComparison.OrdinalIgnoreCase))
                       ?? cards.FirstOrDefault();

        if (overview is not null)
        {
            AddBriefLines(cues, fight.Id, shortName, overview.WatchFor, "watch");
            AddBriefLines(cues, fight.Id, shortName, overview.IfYouSeeThis, "see");
            // Cap DoTheseThings — fewer, still fight-specific coaching.
            AddBriefLines(cues, fight.Id, shortName, overview.DoTheseThings?.Take(4).ToArray(), "do");
        }

        AddContentFlavor(cues, fight.Id, shortName, contentType);

        return new FightTimeline
        {
            FightId = fight.Id,
            DisplayName = fight.DisplayName,
            DutyNameHints = [fight.DisplayName, shortName],
            TrackAllDangerousCasts = true,
            Cues = cues.ToArray()
        };
    }

    /// <summary>Dense pack for an unknown duty name (outside FightCatalog).</summary>
    public static FightTimeline FromDutyName(string dutyName, string fightId, string contentType)
    {
        var fight = new FightOption(fightId, dutyName);
        return FromFight(fight, contentType);
    }

    private static void AddBriefLines(
        List<TimelineCue> cues,
        string fightId,
        string shortName,
        string[]? lines,
        string kind)
    {
        if (lines is null || lines.Length == 0)
            return;

        var index = 0;
        foreach (var raw in lines)
        {
            if (string.IsNullOrWhiteSpace(raw))
                continue;

            var line = raw.Trim();
            var categories = InferCategories(line);
            if (categories.Length == 0)
                categories = [CastCategory.Dangerous];

            var id = $"{fightId}-brief-{kind}-{index++}";
            if (cues.Any(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase)))
                continue;

            var label = Truncate(line, 42);
            cues.Add(new TimelineCue
            {
                Id = id,
                DisplayName = $"{shortName} · {label}",
                Kind = CueKind.Survive,
                MatchCategories = categories,
                WindowMs = 7500,
                SurvivedTip = $"You lived a {shortName} window: {Truncate(line, 80)}",
                WatchTip = $"Next try ({shortName}): {line}"
            });
        }
    }

    private static void AddContentFlavor(List<TimelineCue> cues, string fightId, string shortName, string contentType)
    {
        void Add(string suffix, string display, CueKind kind, CastCategory[] cats, string survived, string watch)
        {
            var id = $"{fightId}-{suffix}";
            if (cues.Any(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase)))
                return;
            cues.Add(new TimelineCue
            {
                Id = id,
                DisplayName = display,
                Kind = kind,
                MatchCategories = cats,
                WindowMs = 7000,
                SurvivedTip = survived,
                WatchTip = watch
            });
        }

        switch (contentType)
        {
            case "extreme":
                Add("ex-timing", $"{shortName} · Extreme timing", CueKind.Phase,
                    [CastCategory.Cleave, CastCategory.Spread, CastCategory.Floor],
                    $"You kept up with {shortName} Extreme telegraph timing.",
                    $"Next try ({shortName}): move when you recognize the cue — earlier than Normal.");
                break;
            case "savage":
                Add("sav-wall", $"{shortName} · Prog wall", CueKind.Phase,
                    [CastCategory.Dangerous, CastCategory.Floor, CastCategory.Cleave],
                    $"You stayed alive through a {shortName} Savage prog window.",
                    $"Next try ({shortName}): own ONE wipe cue before the pull — ask which wall.");
                break;
            case "ultimate":
                Add("ult-door", $"{shortName} · Door / phase", CueKind.Phase,
                    [CastCategory.Dangerous, CastCategory.Raidwide, CastCategory.Floor],
                    $"You respected a {shortName} Ultimate phase door.",
                    $"Next try ({shortName}): phase clear first — celebrate the door, then the next.");
                break;
            case "alliance":
                Add("ally-local", $"{shortName} · Local soaks", CueKind.Survive,
                    [CastCategory.Tower, CastCategory.Stack, CastCategory.Floor],
                    $"You helped with local soaks/towers in {shortName}.",
                    $"Next try ({shortName}): your party of eight first — soak what’s near you.");
                break;
            case "dungeon":
                Add("dung-boss", $"{shortName} · Boss telegraph", CueKind.Survive,
                    [CastCategory.Floor, CastCategory.Cleave, CastCategory.Dangerous],
                    $"You respected {shortName} boss telegraphs.",
                    $"Next try ({shortName}): cast bars + glowing floor beat greed GCDs.");
                break;
        }
    }

    internal static CastCategory[] InferCategories(string line)
    {
        var t = line.ToLowerInvariant();
        var set = new HashSet<CastCategory>();

        void Hit(CastCategory c, params string[] needles)
        {
            foreach (var n in needles)
            {
                if (t.Contains(n, StringComparison.Ordinal))
                {
                    set.Add(c);
                    return;
                }
            }
        }

        Hit(CastCategory.Cleave, "cleave", "safe side", "frontal", "cone", "half-room", "half room", "left safe", "right safe");
        Hit(CastCategory.Spread, "spread", "personal", "bait", "space", "away from");
        Hit(CastCategory.Stack, "stack", "share", "pile", "stand on");
        Hit(CastCategory.Tower, "tower", "soak");
        Hit(CastCategory.Tether, "tether", "chain", "partner", "heart");
        Hit(CastCategory.Knockback, "knockback", "knock back", "yeet", "land safe", "knock");
        Hit(CastCategory.Tankbuster, "tankbuster", "tank buster", "buster", "mitigate");
        Hit(CastCategory.Raidwide, "raidwide", "raid-wide", "party-wide", "party wide", "group heal");
        Hit(CastCategory.Floor, "floor", "glowing", "ground", "arena", "hazard", "tile", "donut", "line", "puddle", "meteor");

        return set.Count == 0 ? [] : set.ToArray();
    }

    private static string Truncate(string text, int max)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length <= max)
            return text;
        return text[..(max - 1)].TrimEnd() + "…";
    }
}
