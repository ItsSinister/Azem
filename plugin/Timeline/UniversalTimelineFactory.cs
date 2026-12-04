using System.Collections.Generic;
using System.Linq;
using Azem.Content;

namespace Azem.Timeline;

/// <summary>
/// Builds a timeline for any duty so Azem is never “unarmed.”
/// Category buckets + live dangerous-cast tracking provide accuracy everywhere;
/// curated / dense packs overlay richer tips when present.
/// </summary>
public static class UniversalTimelineFactory
{
    public static FightTimeline Create(string displayName, string fightId, string contentType)
    {
        var tag = ShortLabel(displayName);
        var cues = new List<TimelineCue>
        {
            Bucket("cleave", "Cleave / safe side", CastCategory.Cleave, CueKind.Survive,
                $"You lived {tag} cleave/safe-side windows.",
                $"Next try ({tag}): commit to safe sides early on cleave telegraphs."),
            Bucket("spread", "Spread / personal", CastCategory.Spread, CueKind.Survive,
                $"You survived {tag} spread/personal windows.",
                $"Next try ({tag}): take personal markers to empty space."),
            Bucket("stack", "Stack / share", CastCategory.Stack, CueKind.Survive,
                $"You were alive for {tag} stack/share windows.",
                $"Next try ({tag}): be on stacks on time."),
            Bucket("tankbuster", "Tankbuster", CastCategory.Tankbuster, CueKind.Survive,
                $"You stayed up through {tag} tankbuster windows.",
                $"Next try ({tag}): tanks mit on telegraph; others avoid frontals."),
            Bucket("raidwide", "Raidwide", CastCategory.Raidwide, CueKind.Raidwide,
                $"You lived {tag} raidwide windows.",
                $"Next try ({tag}): mit/heal into raidwides without ignoring follow-up floor."),
            Bucket("floor", "Floor / arena hazard", CastCategory.Floor, CueKind.Survive,
                $"You survived {tag} floor/hazard windows.",
                $"Next try ({tag}): leave glowing ground as soon as you recognize it."),
            Bucket("knockback", "Knockback", CastCategory.Knockback, CueKind.Survive,
                $"You lived {tag} knockback windows.",
                $"Next try ({tag}): preposition so knockbacks land safe."),
            Bucket("tower", "Tower / soak", CastCategory.Tower, CueKind.Survive,
                $"You were up through {tag} tower/soak windows.",
                $"Next try ({tag}): soaks on time beat uptime."),
            Bucket("tether", "Tether", CastCategory.Tether, CueKind.Survive,
                $"You lived {tag} tether windows.",
                $"Next try ({tag}): know stretch/stack/swap before the pull."),
            Bucket("dangerous", "Other dangerous casts", CastCategory.Dangerous, CueKind.Survive,
                $"You survived untyped dangerous casts in {tag}.",
                $"Next try ({tag}): treat long boss casts as move-or-mit cues until you know them.")
        };

        if (contentType is "extreme" or "savage" or "ultimate")
        {
            cues.Add(new TimelineCue
            {
                Id = $"{fightId}-timing",
                DisplayName = $"{tag} · High-end timing",
                Kind = CueKind.Phase,
                MatchCategories = [CastCategory.Cleave, CastCategory.Spread, CastCategory.Floor],
                WindowMs = 6500,
                SurvivedTip = $"You kept up with {tag} high-end telegraph timing.",
                WatchTip = $"Next try ({tag}): move when you recognize the cue — earlier than Normal instincts."
            });
        }

        return new FightTimeline
        {
            FightId = string.IsNullOrWhiteSpace(fightId) ? "universal" : fightId,
            DisplayName = displayName,
            DutyNameHints = [displayName],
            TrackAllDangerousCasts = true,
            Cues = cues.ToArray()
        };
    }

    public static FightTimeline MergeCurated(FightTimeline curated)
    {
        var contentType = FightCatalog.ContentTypeFor(curated.FightId) ?? GuessLoose(curated.FightId);
        var uni = Create(curated.DisplayName, curated.FightId, contentType);
        // Hand/dense cues first (richer tips), then universal buckets not already covered by id.
        var map = curated.Cues.ToDictionary(c => c.Id);
        foreach (var cue in uni.Cues)
            map.TryAdd(cue.Id, cue);

        return new FightTimeline
        {
            FightId = curated.FightId,
            DisplayName = curated.DisplayName,
            DutyNameHints = curated.DutyNameHints.Length > 0 ? curated.DutyNameHints : [curated.DisplayName],
            TrackAllDangerousCasts = true,
            Cues = map.Values.ToArray()
        };
    }

    public static string ShortLabel(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            return "Duty";

        var cut = displayName.IndexOf(" — ", System.StringComparison.Ordinal);
        if (cut > 0)
        {
            var right = displayName[(cut + 3)..].Trim();
            if (!string.IsNullOrWhiteSpace(right) && right.Length <= 28)
                return right;
            return displayName[..cut].Trim();
        }

        cut = displayName.IndexOf(" - ", System.StringComparison.Ordinal);
        if (cut > 0)
            return displayName[..cut].Trim();

        return displayName.Length <= 32 ? displayName : displayName[..29].TrimEnd() + "…";
    }

    private static string GuessLoose(string fightId)
    {
        var id = fightId.ToLowerInvariant();
        if (id.EndsWith('s') && id.Length <= 4) return "savage"; // a1s, m1s, p12s…
        if (id.EndsWith("-ex")) return "extreme";
        if (id is "ucob" or "uwu" or "tea" or "dsr" or "top" or "fru" or "dancing-mad") return "ultimate";
        return "normal_raid";
    }

    private static TimelineCue Bucket(
        string id,
        string display,
        CastCategory category,
        CueKind kind,
        string survived,
        string watch)
        => new()
        {
            Id = $"uni-{id}",
            DisplayName = display,
            Kind = kind,
            MatchCategories = [category],
            WindowMs = category is CastCategory.Raidwide ? 5500 : 7000,
            SurvivedTip = survived,
            WatchTip = watch
        };
}
