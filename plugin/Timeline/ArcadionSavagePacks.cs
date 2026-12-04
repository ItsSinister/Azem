using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Azem.Content;

namespace Azem.Timeline;

/// <summary>
/// Builds Savage twins from Arcadion Normal hand packs (shared ability names + Savage tips).
/// Extra Savage-only cast names layered where documented.
/// </summary>
internal static class ArcadionSavagePacks
{
    public static IEnumerable<FightTimeline> FromNormals(IEnumerable<FightTimeline> hand)
    {
        foreach (var normal in hand)
        {
            var m = Regex.Match(normal.FightId, @"^m(\d+)n$", RegexOptions.IgnoreCase);
            if (!m.Success)
                continue;

            var num = m.Groups[1].Value;
            var savId = $"m{num}s";
            var catalog = FightCatalog.Find(savId);
            var display = catalog?.DisplayName
                          ?? normal.DisplayName.Replace("Normal", "Savage", StringComparison.OrdinalIgnoreCase);

            var cues = normal.Cues.Select(c => CloneCue(c, normal.FightId, savId, num)).ToList();
            foreach (var extra in ExtraCues(savId, num))
                cues.Add(extra);

            yield return new FightTimeline
            {
                FightId = savId,
                DisplayName = display,
                DutyNameHints = SavageHints(normal, num),
                TrackAllDangerousCasts = true,
                Cues = cues.ToArray()
            };
        }
    }

    private static string[] SavageHints(FightTimeline normal, string num)
    {
        var hints = new List<string>();
        foreach (var h in normal.DutyNameHints)
        {
            if (h.StartsWith("AAC ", StringComparison.OrdinalIgnoreCase))
            {
                hints.Add($"{h} (Savage)");
                hints.Add(h); // still useful partial match; Extreme/Savage scoring prefers (Savage)
            }
            else if (!h.Contains("Savage", StringComparison.OrdinalIgnoreCase))
            {
                hints.Add($"{h} (Savage)");
            }
        }

        hints.Add($"M{num}S");
        hints.Add($"m{num}s");
        return hints.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }

    private static TimelineCue CloneCue(TimelineCue c, string fromId, string toId, string num)
    {
        var tag = $"M{num}S";
        return new TimelineCue
        {
            Id = c.Id.Replace(fromId, toId, StringComparison.OrdinalIgnoreCase),
            DisplayName = c.DisplayName,
            Kind = c.Kind,
            MatchNames = c.MatchNames,
            MatchCategories = c.MatchCategories,
            ActionIds = c.ActionIds,
            WindowMs = Math.Max(4500, c.WindowMs - 500), // Savage windows are tighter
            SurvivedTip = Tighten(c.SurvivedTip, tag),
            WatchTip = TightenWatch(c.WatchTip, tag),
            IsDynamic = c.IsDynamic
        };
    }

    private static string Tighten(string tip, string tag)
    {
        if (string.IsNullOrWhiteSpace(tip))
            return $"You lived a {tag} window.";
        return tip.Contains("Savage", StringComparison.OrdinalIgnoreCase)
            ? tip
            : $"{tip} (Savage timing held.)";
    }

    private static string TightenWatch(string tip, string tag)
    {
        if (string.IsNullOrWhiteSpace(tip))
            return $"Next try ({tag}): move earlier than Normal instincts.";

        // Rewrite "Next try (M1):" → "Next try (M1S):"
        var rewritten = Regex.Replace(
            tip,
            @"Next try \(M(\d+)\):",
            $"Next try ({tag}):",
            RegexOptions.IgnoreCase);

        if (!rewritten.Contains("Savage", StringComparison.OrdinalIgnoreCase)
            && !rewritten.Contains("earlier", StringComparison.OrdinalIgnoreCase))
            rewritten += " Savage = earlier feet.";

        return rewritten;
    }

    private static IEnumerable<TimelineCue> ExtraCues(string savId, string num)
    {
        // Documented Savage-only / denser casts layered on top of Normal names.
        return num switch
        {
            "1" =>
            [
                TimelineCatalog.Cue($"{savId}-quad", "Quadruple Crossing / Swipe", CueKind.Survive,
                    ["Quadruple Crossing", "Leaping Quadruple Crossing", "Double Swipe", "Quadruple Swipe", "Nailchipper", "Splintering Nails", "Raining Cats"],
                    [CastCategory.Cleave, CastCategory.Spread, CastCategory.Stack], 9000,
                    "You lived Crossing/Swipe bait windows in Savage.",
                    "Next try (M1S): Crossing baits closest then repeats — don’t eat two; Swipes are partner/party stacks.")
            ],
            "5" =>
            [
                TimelineCatalog.Cue($"{savId}-flip", "Flip A/B-Side / Drop the Needle", CueKind.Survive,
                    ["Flip to A-Side", "Flip to B-Side", "Drop the Needle", "Inside Out", "Outside In", "Quarter Beats", "X-snap Twist"],
                    [CastCategory.Cleave, CastCategory.Stack, CastCategory.Floor], 9000,
                    "You resolved Flip → Needle / Inside-Outside windows.",
                    "Next try (M5S): A-Side = protean cones; B-Side = healer line stacks; Inside Out / Outside In = PB↔donut.")
            ],
            "9" =>
            [
                TimelineCatalog.Cue($"{savId}-cell", "Hell in a Cell / Undead Deathmatch", CueKind.Survive,
                    ["Hell in a Cell", "Undead Deathmatch", "Deadly Doornail", "Sanguine Scratch", "Buzzsaw"],
                    [CastCategory.Floor, CastCategory.Dangerous, CastCategory.Cleave], 9000,
                    "You lived Savage cell/deathmatch pressure.",
                    "Next try (M9S): Satisfied stacks raise damage — clean feet matter more each Crowd Kill.")
            ],
            _ => []
        };
    }
}
