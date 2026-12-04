using System;
using System.Collections.Generic;
using System.Linq;

namespace Azem.Content;

/// <summary>
/// Fills Overview + Tank/Healer/Melee/Ranged/Caster cards for every FightCatalog entry
/// that does not already have a hand-written card for that role.
/// Also fills deeper “what happens / watch for / job notes” when missing.
/// </summary>
public static class BriefGenerator
{
    private static readonly string[] Roles = ["Overview", "Tank", "Healer", "Melee", "Ranged", "Caster"];

    public static IReadOnlyList<BriefCard> ForFight(string fightId, string displayName, string contentType)
    {
        var handwritten = BriefCatalog.HandWritten
            .Where(b => b.FightId.Equals(fightId, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var result = new List<BriefCard>();
        var have = handwritten.Select(b => b.Role).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var card in handwritten)
            result.Add(Enrich(card, displayName, contentType));

        foreach (var role in Roles)
        {
            if (have.Contains(role))
                continue;
            // If a general DPS card exists, still add Melee/Ranged/Caster for clearer feet advice.
            result.Add(Generate(fightId, displayName, contentType, role));
        }

        return result
            .OrderBy(c => RoleSort(c.Role))
            .ToList();
    }

    private static int RoleSort(string role) => role switch
    {
        "Overview" => 0,
        "Tank" => 1,
        "Healer" => 2,
        "DPS" => 3,
        "Melee" => 4,
        "Ranged" => 5,
        "Caster" => 6,
        _ => 9
    };

    public static BriefCard Enrich(BriefCard card, string displayName, string contentType)
    {
        var seed = Generate(card.FightId, displayName, contentType, MapRoleForSeed(card.Role));
        var jobNotes = card.JobNotes is { Length: > 0 }
            ? card.JobNotes
            : JobNotesCatalog.For(card.FightId, card.Role)
              ?? JobNotesCatalog.For(card.FightId, "Overview")
              ?? seed.JobNotes;

        return card with
        {
            WhatHappens = string.IsNullOrWhiteSpace(card.WhatHappens) ? seed.WhatHappens : card.WhatHappens,
            WatchFor = card.WatchFor is { Length: > 0 } ? card.WatchFor : seed.WatchFor,
            JobNotes = jobNotes
        };
    }

    private static string MapRoleForSeed(string role) => role switch
    {
        "DPS" => "Melee", // general DPS handwritten cards get melee-leaning seed for happens/watch; job notes still keyed by DPS/Overview
        _ => Roles.Contains(role) ? role : "Overview"
    };

    public static BriefCard Generate(string fightId, string displayName, string contentType, string role)
    {
        var kind = DescribeContent(contentType);
        var jobNotes = JobNotesCatalog.For(fightId, role) ?? DefaultJobNotes(role);

        return role switch
        {
            "Tank" => new(
                fightId, displayName, "Tank",
                $"In {displayName}, you are the party’s anchor. Hold the boss or packs in a readable place, mitigate heavy hits, and make frontals safe so everyone else can learn the arena.",
                [
                    "Establish threat as soon as a pack or boss is engaged",
                    "Use mitigation on every obvious tankbuster and on big shared damage when you can",
                    "Face cleaves away from the group; keep the hitbox still during marker resolves when possible",
                    "If you’re Teaching, call the next cue in plain language (“left safe”, “stack mid”)"
                ],
                [
                    "New pack / boss → pick it up before DPS spreads it",
                    "Tankbuster telegraph / glowing tank marker → mitigation",
                    "Wide frontal or conal → turn the boss away from allies",
                    "Party needs space for baits → hold center/edge as agreed, don’t chase"
                ],
                [
                    "Soloing pulls the party didn’t ask for",
                    "Spinning the boss during stack/spread resolves",
                    "Parse talk as the measure of a good tank"
                ],
                $"A calm tank makes {kind} feel smaller. Soft engage.",
                true,
                WhatHappensFor(displayName, contentType, "Tank"),
                WatchForFor(contentType, "Tank"),
                jobNotes),

            "Healer" => new(
                fightId, displayName, "Healer",
                $"In {displayName}, you are the second-chance role. Expect raidwides on a rhythm, spike damage after failed dodges, and the need to move before you finish a cast.",
                [
                    "Plan heals/shields for obvious party-wide hits — don’t wait until bars are empty",
                    "Resolve your own stack, spread, tower, or tether before greed-casting",
                    "Raise after the floor clears, not during the hit that killed them",
                    "Use personal mitigation on heavy raidwides if your kit has it"
                ],
                [
                    "Party HP drops together → group heal / shield window",
                    "Someone down after a bait or cleave → raise when ground is safe",
                    "Marker on you → feet first, then GCD",
                    "Tank spikes → spot heal / tank mit tools if you have them"
                ],
                [
                    "Standing in danger to finish a cast",
                    "Blaming first-timers in party chat",
                    "Ignoring your own safe side because someone else is low"
                ],
                $"Calm raises teach the room it’s safe to try again in {kind}.",
                true,
                WhatHappensFor(displayName, contentType, "Healer"),
                WatchForFor(contentType, "Healer"),
                jobNotes),

            "Melee" => new(
                fightId, displayName, "Melee",
                $"In {displayName}, you live on the boss’s hitbox — until a cleave, bait, or safe-side cue says otherwise. Dropping a GCD to live is correct melee play while learning.",
                [
                    "Stay on the boss when the floor is safe; leave immediately for cleaves and baits",
                    "Take personal AoEs to empty space so you don’t clip ranged/healers",
                    "Hit towers/tethers on time even if it costs a positional",
                    "Come back to the boss after the resolve — don’t wander"
                ],
                [
                    "Cleave / safe-side cue → move first, positional second",
                    "Bait circle on you → empty edge, then return",
                    "Stack / tower → be there on time",
                    "Boss jump / disengage → don’t eat the leftover telegraph mid"
                ],
                [
                    "Greeding positionals through room cleaves",
                    "Dropping baits on the party heap",
                    "Ignoring towers because ‘melee uptime’"
                ],
                $"Live melee does more than dead perfect positionals. Soft engage.",
                true,
                WhatHappensFor(displayName, contentType, "Melee"),
                WatchForFor(contentType, "Melee"),
                jobNotes),

            "Ranged" => new(
                fightId, displayName, "Ranged",
                $"In {displayName}, physical ranged (BRD/MCH/DNC) should use distance as a kindness — baits, spreads, and far towers are often yours to make easy for melee.",
                [
                    "Keep the boss in range, but use max distance when a bait or spread appears",
                    "Cover outer towers/soaks when the plan needs someone flexible",
                    "Model clean safe-side movement for first-timers",
                    "Don’t stand in melee’s bait pocket out of habit"
                ],
                [
                    "Spread / flare on you → go wide, not into mid",
                    "Tower far from boss → you may be the right answer",
                    "Line AoE → step early; you rarely need to clip mid",
                    "Add priority called → burn from safe ground"
                ],
                [
                    "Standing on melee during spreads because it’s comfy",
                    "Ignoring far towers ‘because DPS’",
                    "Greeding through cleaves you could walk"
                ],
                $"Your range is a Teaching tool. Soft engage.",
                true,
                WhatHappensFor(displayName, contentType, "Ranged"),
                WatchForFor(contentType, "Ranged"),
                jobNotes),

            "Caster" => new(
                fightId, displayName, "Caster",
                $"In {displayName}, casters win by dropping or sliding casts for mechanics. A canceled Fire that keeps you alive is a correct cast.",
                [
                    "Preposition before busy patterns so you aren’t mid-cast on a cleave",
                    "Slide-cast or hard-drop for safe sides, knockbacks, and towers",
                    "Take spreads/baits with your range — don’t drop them on melee",
                    "BLM especially: plan movement windows before the pull if the fight is new"
                ],
                [
                    "Cleave / half-room → move or slide; don’t finish the cast in death",
                    "Tower / stack → arrive early enough to cast afterward",
                    "Knockback → aim first, cast second",
                    "Raidwide → personal mit if you have it, then resume"
                ],
                [
                    "Firing through known cleaves for one more GCD",
                    "Clipping the party with late baits",
                    "Shame for dropped casts — living is the opener"
                ],
                $"Mobility is part of caster DPS. Soft engage.",
                true,
                WhatHappensFor(displayName, contentType, "Caster"),
                WatchForFor(contentType, "Caster"),
                jobNotes),

            _ => new(
                fightId, displayName, "Overview",
                OverviewBlurb(displayName, contentType),
                OverviewDos(contentType),
                OverviewSees(contentType),
                OverviewIgnore(contentType),
                OverviewTip(displayName, kind),
                true,
                WhatHappensFor(displayName, contentType, "Overview"),
                WatchForFor(contentType, "Overview"),
                jobNotes)
        };
    }

    private static string[] DefaultJobNotes(string role) => role switch
    {
        "Tank" =>
        [
            "PLD / GNB — talk invuln / strong mit plan with your co-tank on Teaching pulls",
            "WAR / DRK — mit on the telegraph; don’t wait for ‘perfect’ if the party is learning",
            "All tanks — readable boss position helps every job in the room"
        ],
        "Healer" =>
        [
            "WHM / AST — raises when safe; you’re often the clean raise kit",
            "SCH / SGE — pre-shield known raidwides; still dodge like a DPS",
            "All healers — your marker assignment is not optional because you’re healing"
        ],
        "Melee" =>
        [
            "MNK / DRG / NIN / SAM / RPR / VPR — safe side / bait beats positional while learning",
            "All melee — towers and tethers on time are part of melee DPS"
        ],
        "Ranged" =>
        [
            "BRD / MCH / DNC — use max range for spreads, flares, and far towers",
            "Physical ranged — you can show first-timers what ‘empty space’ looks like"
        ],
        "Caster" =>
        [
            "SMN / RDM / PCT — slide or drop casts for mecs without shame",
            "BLM — preposition; your movement plan is the mechanic",
            "All casters — a canceled cast that saves a wipe is a win"
        ],
        "Overview" =>
        [
            "Tanks — hold readable mid and mit busters",
            "Healers — feet first, then heals/raises",
            "Melee — drop uptime for cleaves/baits",
            "Ranged — take far baits and outer towers when needed",
            "Casters — drop or slide casts; live for the next window"
        ],
        _ =>
        [
            "Play your role’s feet first; job optimization comes after you’re living"
        ]
    };

    private static string DescribeContent(string contentType) => contentType switch
    {
        "dungeon" => "dungeons",
        "trial" => "trials",
        "alliance" => "alliance raids",
        "normal_raid" => "normal raids",
        "extreme" => "Extremes",
        "savage" => "Savage",
        "ultimate" => "Ultimates",
        _ => "duties"
    };

    private static string WhatHappensFor(string name, string contentType, string role) => contentType switch
    {
        "dungeon" => role switch
        {
            "Overview" =>
                $"{name} plays out as trash pulls and boss rooms. The tank sets the pace; bosses telegraph floor danger, cleaves, and sometimes stack/spread markers. Between bosses you reset, then learn the next room’s pattern.",
            "Tank" =>
                $"You’ll pull trash in chunks the party can handle, park bosses where telegraphs are readable, and eat the loud tank hits.",
            "Healer" =>
                $"Trash is usually steady damage; bosses add raidwide bursts and avoidable spikes when people stand in bad.",
            "Melee" =>
                $"You’ll stay on targets in trash and bosses, leaving floor glow and respecting frontal cleaves. Dungeons teach melee when to drop a hit for safety.",
            "Ranged" =>
                $"You’ll attack from comfortable range, help with scattered adds if called, and use distance on boss markers.",
            "Caster" =>
                $"You’ll learn which boss casts force a slide or hard move. Dungeons are where caster mobility habits form.",
            _ =>
                $"You’ll follow the tank, leave glowing floor, and answer markers like mini-raids."
        },
        "trial" => role switch
        {
            "Overview" =>
                $"{name} is a single-arena (or small multi-platform) fight. The boss cycles raidwides, cleaves, personal markers, and floor patterns. Early pulls learn the cue order; later pulls answer on time.",
            "Melee" =>
                $"You’ll hug the boss until a safe-side or bait cue appears, then leave and return. Trials punish greed positionals hard.",
            "Ranged" =>
                $"You’ll keep uptime from safer distances and often take the wider spreads/baits.",
            "Caster" =>
                $"You’ll weave casts between arena patterns. Dropping a cast for a half-room cleave is correct.",
            "Tank" =>
                $"You’ll hold the practiced mid/north spot, mitigate tankbusters, and stay with the party on safe-side swaps.",
            "Healer" =>
                $"Expect raidwide heartbeats and spike healing after failed dodges. Move with the party — healers die to the same cleaves.",
            _ =>
                $"Burn the boss from safe ground and preposition for arena shapes."
        },
        "alliance" => role switch
        {
            "Overview" =>
                $"{name} is 24 players in three parties of eight. Most wipes are local to your party’s soaks, cleaves, and pathing — not a failure of all 24.",
            "Melee" =>
                $"You’ll DPS your route’s targets and step into nearby soaks. Don’t chase distant alliance drama.",
            "Ranged" or "Caster" =>
                $"You’ll cover flexible soaks and keep attacking from safe ground on your path.",
            "Tank" =>
                $"You’ll grab packs/bosses on your alliance route and face frontals out.",
            "Healer" =>
                $"Your party of eight is your world. Raises stay local unless someone dies on top of you.",
            _ =>
                $"Local party focus, floor honesty, soaks within reach."
        },
        "normal_raid" => role switch
        {
            "Overview" =>
                $"{name} teaches arena language you’ll reuse in Savage: cleave sides, baits, towers, tethers, knockbacks — with kinder timing.",
            "Melee" =>
                $"You’ll learn each bait/side once, then repeat cleaner. Normal is melee raid school.",
            "Ranged" =>
                $"You’ll often demonstrate clean bait distance and outer tower takes.",
            "Caster" =>
                $"You’ll practice dropping casts for raid patterns before Savage demands it.",
            "Tank" =>
                $"Readable center and honest mit while the room learns.",
            "Healer" =>
                $"Raidwides and bait mistakes define your windows.",
            _ =>
                $"Learn each mechanic once, then repeat it cleaner."
        },
        "extreme" => role switch
        {
            "Overview" =>
                $"{name} is Extreme: familiar cues, less late-feet forgiveness. Teaching tags keep first learns kind.",
            "Melee" =>
                $"Preposition earlier than Normal. Baits need emptier space.",
            "Ranged" =>
                $"Use range to make Extreme spreads/baits safer for the room.",
            "Caster" =>
                $"Slide/drop discipline separates living casters from wipe GCDs.",
            "Tank" =>
                $"Tighter busters and safer mid stillness for Teaching.",
            "Healer" =>
                $"Stricter raidwide windows; don’t heal from death side.",
            _ =>
                $"Survive the pattern, then tighten one habit."
        },
        "savage" => role switch
        {
            "Overview" =>
                $"{name} is Savage prog with real walls. Soft engage belongs in Teaching statics.",
            "Melee" or "Ranged" or "Caster" =>
                $"Own the wall’s assignments for your job type. Damage second until the sequence is consistent.",
            "Tank" =>
                $"Facing, swaps, and mit plans are part of the strat.",
            "Healer" =>
                $"Planned raidwide mit and safe-ground raises.",
            _ =>
                $"Hold checkpoints; celebrate doors."
        },
        "ultimate" => role switch
        {
            "Overview" =>
                $"{name} is Ultimate multi-phase prog. One phase at a time.",
            "Melee" or "Ranged" or "Caster" =>
                $"Study the phase you’re on for your job’s movement windows. Marathon pacing.",
            "Tank" or "Healer" =>
                $"Phase plans include mit, facing, raises, and LB windows — ask for plain-language cues.",
            _ =>
                $"Doors, not day-one full clears."
        },
        _ =>
            $"{name} is a group duty. Learn the cues for your role and job type. Soft engage."
    };

    private static string[] WatchForFor(string contentType, string role)
    {
        var shared = contentType switch
        {
            "dungeon" => new[]
            {
                "Boss cast bar + glowing floor — move before it finishes",
                "Orange/red circles and lines — leave unless soaking",
                "Tank pull direction — that’s your next pack"
            },
            "trial" => new[]
            {
                "Half-room / donut / pie shapes — preposition early",
                "Raidwide — healers top; personal mit if you can",
                "Personal circle — spread/flare away, stack means people come to you"
            },
            "alliance" => new[]
            {
                "Path / alliance calls — stay with your route",
                "Nearby empty soak — help if free",
                "Your party’s HP first"
            },
            "normal_raid" => new[]
            {
                "Safe-side / cleave tells — learn which cue means which side",
                "Bait circles — empty space, then return",
                "Towers and tethers — on time > perfect rotation"
            },
            "extreme" => new[]
            {
                "Same Normal cue, earlier — move on recognition",
                "Combined patterns — solve feet in order",
                "Teaching calls — follow the plan for that pull"
            },
            "savage" => new[]
            {
                "Named walls — know tonight’s sequence",
                "Assignments — ask before pull if unclear",
                "Late tower/tether — usually the wipe"
            },
            "ultimate" => new[]
            {
                "Phase transition cues — the next door",
                "Static callouts — learn their language",
                "LB / raise windows — not in active floor"
            },
            _ => new[]
            {
                "Glowing floor — usually leave",
                "Stack / spread / tower / tether — resolve, then regroup"
            }
        };

        var roleExtra = role switch
        {
            "Melee" => "Melee-specific — if mid is death, leave even mid-combo",
            "Ranged" => "Ranged-specific — far bait/tower might be yours",
            "Caster" => "Caster-specific — mid-cast on a cleave telegraph means drop/slide",
            "Tank" => "Tank-specific — buster mit on telegraph",
            "Healer" => "Healer-specific — marker on you before finishing the heal cast",
            _ => "Any job — feet before optimization"
        };

        return shared.Concat([roleExtra]).ToArray();
    }

    private static string OverviewBlurb(string name, string contentType) => contentType switch
    {
        "dungeon" =>
            $"{name} is a 4-player dungeon: trash, bosses, clear telegraphs. Practice role + job feet here — tank pace, healer raises, melee/ranged/caster movement habits.",
        "trial" =>
            $"{name} is an 8-player trial. Raidwides, cleaves, markers, safe shapes. Role first; job notes deepen how you move.",
        "alliance" =>
            $"{name} is a 24-player alliance raid. Local party focus. Job type mainly changes who can flex soaks and bait distance.",
        "normal_raid" =>
            $"{name} is a normal raid floor teaching Savage language. Melee, ranged, and casters practice different feet on the same cues.",
        "extreme" =>
            $"{name} is Extreme — tighter timing. Teaching tags for first learns. Job movement discipline matters more than openers.",
        "savage" =>
            $"{name} is Savage prog. Role assignments plus job-specific movement windows. Soft engage in Teaching statics.",
        "ultimate" =>
            $"{name} is Ultimate multi-phase prog. Role plans and job notes per phase — one door at a time.",
        _ =>
            $"{name} is a group duty. Soft engage."
    };

    private static string[] OverviewDos(string contentType) => contentType switch
    {
        "dungeon" =>
        [
            "Let the tank set pull size",
            "Attack the focus target",
            "Leave boss ground AoEs",
            "Practice your job’s movement (melee leave, ranged bait far, caster slide)"
        ],
        "alliance" =>
        [
            "Stay on your alliance path",
            "Play for your party of eight first",
            "Help nearby soaks",
            "Mute mean chat — don’t match it"
        ],
        "extreme" or "savage" or "ultimate" =>
        [
            "Agree wall / phase goal before pull",
            "Survive first while learning",
            "Ask job/role assignment questions plainly",
            "Use Teaching / First Clear / No Parse when new"
        ],
        "normal_raid" =>
        [
            "Learn each cue once, then cleaner",
            "Melee: safe sides; Ranged: far baits; Casters: drop casts",
            "Towers/tethers on time",
            "Stay curious — Normal teaches Savage"
        ],
        _ =>
        [
            "Watch the floor",
            "Resolve markers on time",
            "Stay with safe-side plans",
            "Name the cue after wipes, not the player"
        ]
    };

    private static string[] OverviewSees(string contentType) =>
    [
        "Big circle → out unless soaking",
        "Stack → share on the marked player",
        "Spread → space, then regroup",
        "Tankbuster → tanks mit; others avoid frontals",
        "Raidwide → healers top; personal mit if you can",
        "Tether → stretch, stack, or break per plan",
        contentType is "extreme" or "savage" or "ultimate"
            ? "Familiar cue, earlier timing → move on recognition"
            : "Cast + glow → safe spot is during the cast, not after"
    ];

    private static string[] OverviewIgnore(string contentType) => contentType switch
    {
        "extreme" or "savage" or "ultimate" =>
        [
            "Parse as worth",
            "Hostile reclear PFs for first learn",
            "Shame for new walls"
        ],
        "alliance" =>
        [
            "Carrying all 24 alone",
            "Perfect meters",
            "Chasing distant deaths while your party melts"
        ],
        _ =>
        [
            "Parse culture",
            "Shame for learning wipes",
            "Skipping questions — ask anyway"
        ]
    };

    private static string OverviewTip(string name, string kind)
        => $"{name} is a door into {kind}. Role first, job notes second. Soft engage.";
}
