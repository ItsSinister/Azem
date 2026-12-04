using System;
using System.Collections.Generic;

namespace Azem.Content;

/// <summary>Optional job-specific callouts for high-traffic fights. Role briefs stay the door; these are depth.</summary>
public static class JobNotesCatalog
{
    public static string[]? For(string fightId, string role)
    {
        if (ByFight.TryGetValue(fightId, out var map)
            && map.TryGetValue(NormalizeRole(role), out var notes))
            return notes;

        if (ByFight.TryGetValue(fightId, out map)
            && map.TryGetValue("Overview", out var overview)
            && NormalizeRole(role) == "Overview")
            return overview;

        return null;
    }

    private static string NormalizeRole(string role) => role switch
    {
        "DPS" => "DPS",
        "Melee" => "Melee",
        "Ranged" => "Ranged",
        "Caster" => "Caster",
        "Tank" => "Tank",
        "Healer" => "Healer",
        _ => "Overview"
    };

    private static readonly Dictionary<string, Dictionary<string, string[]>> ByFight = new(StringComparer.OrdinalIgnoreCase)
    {
        ["m1n"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Any tank — keep Black Cat centered so cleave sides stay readable for first-timers",
                "Any healer — safe side first; raises after bait mistakes, not during the cleave",
                "Melee — drop uptime for safe side; don’t clip the party with mouse baits",
                "Ranged / Caster — you can bait farther from mid; use that space, then return"
            ],
            ["Tank"] =
            [
                "PLD / GNB — save invuln-style tools for the loudest buster if your group is learning",
                "WAR / DRK — mit early on telegraphed busters; don’t hold everything for a ‘perfect’ window on Normal"
            ],
            ["Healer"] =
            [
                "WHM / AST — raise when the floor is clear; don’t Holy/Macrocosmos from death side",
                "SCH / SGE — pre-shield the obvious raidwide; still dodge cleaves yourself"
            ],
            ["Melee"] =
            [
                "All melee — cleave safe side beats positional perfection while learning",
                "SAM / MNK / DRG / RPR / NIN / VPR — take baits to an empty edge, then snap back"
            ],
            ["Ranged"] =
            [
                "BRD / MCH / DNC — bait to the far edge; you have the range, use it"
            ],
            ["Caster"] =
            [
                "SMN / RDM / PCT — slide or drop the cast for cleave sides; uptime after you’re safe",
                "BLM — preposition harder; don’t fire through a cleave for one GCD"
            ]
        },
        ["m2n"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Any role — hearts/partners: know your answer before the pull",
                "Melee — knockback aim matters; don’t yeet into the wall of death for uptime",
                "Ranged / Caster — you can start partner resolves from farther out; still finish on time"
            ],
            ["Tank"] =
            [
                "All tanks — hold still during heart resolves so partners can find mid"
            ],
            ["Healer"] =
            [
                "All healers — resolve your own heart/knockback before topping the party"
            ],
            ["Melee"] =
            [
                "All melee — preposition knockbacks; landing spot is the mechanic"
            ],
            ["Ranged"] =
            [
                "Physical ranged — help show clean partner spacing for first-timers"
            ],
            ["Caster"] =
            [
                "Casters — drop casts for knockback aim; a live caster beats a clipped Fire"
            ]
        },
        ["m3n"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Any role — own your tether answer (stretch / stack / swap) before pull",
                "Melee — dashes clip mid hard; leave the line early",
                "Ranged / Caster — stretch tethers cleanly without dragging melee into danger"
            ],
            ["Tank"] =
            [
                "All tanks — stable ring + mit; call tether plan if you’re Teaching"
            ],
            ["Healer"] =
            [
                "WHM / AST — raises after dashes clear",
                "SCH / SGE — shield into bomber raidwides; still move for tethers"
            ],
            ["Melee"] =
            [
                "All melee — tether first, positional second"
            ],
            ["Ranged"] =
            [
                "Physical ranged — you’re often free to show the tether stretch distance"
            ],
            ["Caster"] =
            [
                "Casters — don’t finish a cast on a dash line"
            ]
        },
        ["m4n"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Any role — lightning lines and towers are the finale language",
                "Melee — leave lines early even if it costs a hit",
                "Ranged / Caster — cover far towers when the plan says so"
            ],
            ["Tank"] =
            [
                "All tanks — readable mid makes lines fair for everyone"
            ],
            ["Healer"] =
            [
                "All healers — tower/soak on you beats finishing a GCD in a line"
            ],
            ["Melee"] =
            [
                "All melee — tower on time, then boss"
            ],
            ["Ranged"] =
            [
                "Physical ranged — take distant towers so melee can stay in"
            ],
            ["Caster"] =
            [
                "Casters — pre-move to towers; don’t cast through line telegraphs"
            ]
        },
        ["m1s"] = M1Savage(),
        ["m2s"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Same M2 job habits, tighter timing — hearts and knockbacks punish late feet",
                "Casters / BLM — preposition harder than Normal",
                "Tanks — stillness during partner mecs is a Teaching tool"
            ]
        },
        ["m3s"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Tether answers are job-agnostic but timing is not — move earlier than Normal",
                "Melee — dash lines are wipe conditions; leave first",
                "Healers — raise only after the dash clears"
            ]
        },
        ["m4s"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Tower plan before pull — say who takes what",
                "Ranged often cover outer towers; melee cover inner — follow your static’s map",
                "Casters — lines first, Weaver’s/Fire second"
            ]
        },
        ["valigarmanda-ex"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Tanks — mit every buster; keep nest readable",
                "Healers — WHM/AST raise on safe ground; SCH/SGE pre-mit raidwides",
                "Melee — drop for feather/safe-side cues early",
                "Ranged — use range for spreads/flares without clipping mid",
                "Casters — slide-cast or drop for arena hazards; BLM prepositions harder"
            ],
            ["Tank"] =
            [
                "PLD/GNB — discuss invuln with co-tank before Teaching pulls",
                "WAR/DRK — mit on telegraph, not after the hit"
            ],
            ["Healer"] =
            [
                "All healers — your spread assignment is not optional because you’re healing"
            ],
            ["Melee"] =
            [
                "All melee — Extreme timing: start moving when you recognize the cue"
            ],
            ["Ranged"] =
            [
                "Physical ranged — spreads can be wider; don’t drop flare on mid"
            ],
            ["Caster"] =
            [
                "RDM/SMN/PCT — mobility is part of the Extreme kit",
                "BLM — plan slides before the nest gets busy"
            ]
        },
        ["zoraal-ja-ex"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Tanks — own platform/facing calls",
                "Healers — platform first, heal second",
                "Melee — don’t greed death-side platforms",
                "Ranged/Caster — you can adjust sides earlier; model it for the group"
            ],
            ["Tank"] =
            [
                "All tanks — add pickup rules belong in the pre-pull plan"
            ],
            ["Healer"] =
            [
                "WHM/AST — raises after cleaves, not during platform swaps",
                "SCH/SGE — shield the known raidwide windows"
            ],
            ["Melee"] =
            [
                "All melee — safe platform beats positional"
            ],
            ["Ranged"] =
            [
                "Physical ranged — help burn adds from safe ground when called"
            ],
            ["Caster"] =
            [
                "Casters — drop casts on half-room cleaves; live for the next window"
            ]
        },
        ["queen-eternal-ex"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "All jobs — crown/authority assignments beat job optimization on first learns",
                "Tanks — keep stage position stable for Teaching",
                "Healers — personal mit + raise discipline on dense patterns",
                "DPS — know whether you’re melee/ranged for bait distances before pull"
            ]
        },
        ["valigarmanda-normal"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "Job differences are small on Normal — safe nest first",
                "Casters — practice dropping casts for feathers now; Extreme will demand it",
                "Tanks — centered bird = kinder room"
            ]
        },
        ["zoraal-ja-normal"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Overview"] =
            [
                "All jobs — platforms and half-rooms matter more than openers",
                "Ranged/Caster — model early side swaps for melee friends",
                "Healers — don’t heal from the death platform"
            ]
        }
    };

    private static Dictionary<string, string[]> M1Savage() => new(StringComparer.OrdinalIgnoreCase)
    {
        ["Overview"] =
        [
            "Same job habits as M1 Normal, less forgiveness — bait and cleave timing tighten",
            "Melee — empty-space baits or you wipe friends",
            "Casters — preposition; don’t Fire through cleaves",
            "Tanks/Healers — Teaching calls > perfect mit graphs on first walls"
        ],
        ["Tank"] =
        [
            "Discuss buster mit / invuln plan in the Teaching static before pulls"
        ],
        ["Healer"] =
        [
            "Raise after safe side is established — not during the cleave"
        ],
        ["Melee"] =
        [
            "Baits to empty edge, then back — Savage clips harder than Normal"
        ],
        ["Ranged"] =
        [
            "Use max range to keep baits out of mid"
        ],
        ["Caster"] =
        [
            "Drop or slide for every cleave side until it’s muscle memory"
        ]
    };
}
