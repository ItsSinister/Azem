using System;
using System.Collections.Generic;
using System.Linq;

namespace Azem.Content;

public sealed record BriefCard(
    string FightId,
    string Title,
    string Role,
    string WhatYourRoleMeans,
    string[] DoTheseThings,
    string[] IfYouSeeThis,
    string[] YouCanIgnore,
    string KindTip,
    bool IsDraft,
    string? WhatHappens = null,
    string[]? WatchFor = null,
    string[]? JobNotes = null);

public static class BriefCatalog
{
    /// <summary>Hand-authored cards (preferred over auto-generated drafts).</summary>
    public static readonly BriefCard[] HandWritten =
    [
        // ---- Alliance: Jeuno ----
        new("jeuno-the-first-walk", "Jeuno: The First Walk", "Overview",
            "A 24-player Dawntrail alliance raid. You’ll move through several encounters with telegraphed floor danger and group soaks. The alliance is three parties of eight — you mostly worry about your own party’s health and the mechanics near you.",
            [
                "Watch the floor and move out of glowing danger",
                "Help with nearby soaks/towers if people are missing",
                "Stay with your party when the alliance splits paths"
            ],
            [
                "Big circle on the ground → usually get out unless it’s a soak that needs people in it",
                "Stack marker on someone → stand on them",
                "Spread markers → give space, then regroup"
            ],
            [
                "Calling strategy for all 24 players",
                "Perfect damage meters"
            ],
            "If the alliance is chaotic, staying alive still helps. Soft engage.",
            false),

        new("jeuno-the-first-walk", "Jeuno: The First Walk", "Healer",
            "You’re responsible for your party of eight first — not the entire alliance.",
            [
                "Keep your party’s health stable through raidwides",
                "Revive fallen party members when the ground looks safe",
                "Save big heals for obvious party-wide hits"
            ],
            [
                "Your party’s bars drop together → heal the group",
                "Someone in your party is down → raise when safe",
                "Stack/spread markers → resolve them with everyone else first, then heal"
            ],
            [
                "Healing random players two alliances away unless they’re about to die next to you",
                "Parsing"
            ],
            "Alive healers create more second chances than perfect numbers.",
            false),

        new("jeuno-the-first-walk", "Jeuno: The First Walk", "Tank",
            "Grab enemies your party is supposed to hold and point dangerous frontals away from friends when you can.",
            [
                "Pick up trash packs and bosses your route is fighting",
                "Use mitigation on heavy tank hits and big shared damage",
                "Stay visible so your healers can find you"
            ],
            [
                "New pack spawns → establish threat",
                "Tankbuster telegraph → mitigate",
                "Cleave in front of a boss → face it away from the group"
            ],
            [
                "Soloing the whole alliance’s pulls",
                "Teaching every mechanic mid-combat"
            ],
            "Stable tanks make alliance chaos feel manageable.",
            false),

        new("jeuno-the-first-walk", "Jeuno: The First Walk", "DPS",
            "Hit the correct targets and survive the floor. In alliance raids, living through telegraphs matters as much as damage.",
            [
                "Attack the enemy your party is focusing",
                "Move immediately for floor danger and markers",
                "Help soak nearby circles if they’re understaffed"
            ],
            [
                "Orange/red floor → leave it",
                "Stack → go to the person",
                "Spread → make space"
            ],
            [
                "Pulling extra enemies the tanks aren’t ready for",
                "Standing in front of bosses for uptime"
            ],
            "Dead DPS does zero. Movement is part of your job.",
            false),

        // ---- Alliance classic on-ramp ----
        new("labyrinth-of-the-ancients", "Labyrinth of the Ancients", "Overview",
            "The first Crystal Tower alliance raid. Older, slower, and a great first 24-man. Telegraphs are clear. Follow the group and don’t stand in obvious danger.",
            [
                "Stay with your alliance path",
                "Kill add priorities when tanks/healers call them",
                "Leave glowing floor effects"
            ],
            [
                "Boss starts casting with a ground telegraph → move to safe ground",
                "Adds spawn → help burn them if that’s the plan"
            ],
            [
                "Modern savage-level optimization",
                "Memorizing every older raid’s lore mid-fight"
            ],
            "This is one of the kindest first alliance experiences in the game.",
            false),

        // ---- Arcadion M1 Normal (Black Cat) ----
        new("m1n", "Arcadion Normal — M1 (Black Cat)", "Overview",
            "First Dawntrail normal raid floor. Black Cat uses directional cleaves, baited AoEs, and clone/copy patterns. Normal is meant to teach the arena — take your time.",
            [
                "Learn left/right cleave safe sides",
                "Bait mouse/AoE patterns away from the group when it’s your turn",
                "Watch for the clone/copycat cues and don’t stand in repeated danger"
            ],
            [
                "Paw/cleave telegraph to one side → stand on the safe side",
                "Bait circle on you → take it to a clear edge, then return",
                "Clone repeats an attack → treat the copy like the real telegraph"
            ],
            [
                "Savage timelines",
                "Parse rankings"
            ],
            "If you clear the room without panic, you’re already winning M1 Normal.",
            false),

        new("m1n", "Arcadion Normal — M1 (Black Cat)", "Healer",
            "Keep the party topped for raidwides and be ready after cleave mistakes.",
            [
                "Shield or heal into party-wide hits",
                "Raise promptly after avoidable deaths once safe",
                "Stand in the correct safe side for cleaves — healers die to the same cleaves"
            ],
            [
                "Party HP drops together → group heal",
                "Cleave telegraph → safe side first, then heal",
                "Someone down after a bait → raise when ground is clear"
            ],
            [
                "Ignoring your own safe spot to finish a cast",
                "Blaming first-timers in party chat"
            ],
            "Your calm is contagious. Soft engage.",
            false),

        new("m1n", "Arcadion Normal — M1 (Black Cat)", "Tank",
            "Hold the boss, mitigate tankbusters, and help the room stay readable.",
            [
                "Keep the boss centered/stable when the party needs space",
                "Mitigate heavy tank hits",
                "Call or model safe sides if your group is learning"
            ],
            [
                "Tankbuster → mitigation",
                "Cleave → safe side with everyone else",
                "Party stacked wrong → adjust boss facing only if it helps and won’t cleave them"
            ],
            [
                "Dragging the boss into bait AoEs",
                "Speed-running before the group understands cleaves"
            ],
            "A patient tank turns M1 into a classroom, not a stress test.",
            false),

        new("m1n", "Arcadion Normal — M1 (Black Cat)", "DPS",
            "Do damage from safe ground. Bait cleanly when marked.",
            [
                "Stop attacking for a beat if you need to reach a safe side",
                "Take personal baits to empty space",
                "Come back to the boss after resolving markers"
            ],
            [
                "Cleave → safe side",
                "AoE bait on you → edge of arena, not the heap of players",
                "Clone telegraph → respect it like the boss cast"
            ],
            [
                "Clipping the party with your bait",
                "Greeding casts through cleaves"
            ],
            "Clean baits make you look like a veteran even on your first clear.",
            false),

        // ---- Extreme first step ----
        new("valigarmanda-ex", "Worqor Lar Dor (Extreme) — Valigarmanda", "Overview",
            "Dawntrail’s first Extreme. Faster and less forgiving than the story trial. Expect tighter personal responsibility for spreads, stacks, and arena hazards. Join Teaching / First Clear / No Parse groups for your first prog.",
            [
                "Study one role brief and one visual guide before pulling",
                "Survive first — damage second while learning",
                "Ask which mecs your group wants called"
            ],
            [
                "Stack → go in",
                "Spread → get out",
                "Arena hazard → preposition early; Extreme timing is tighter"
            ],
            [
                "Silence from fear — questions are welcome in Teaching parties",
                "Comparing yourself to reclear groups"
            ],
            "Your first Extreme clear is a door, not a final exam.",
            false),

        new("zoraal-ja-ex", "Everkeep (Extreme) — Zoraal Ja", "Overview",
            "Second Dawntrail Extreme. More pattern density than Normal Everkeep. Bring patience and a Teaching tag if you’re new.",
            [
                "Know your role’s biggest wipe conditions",
                "Call when you have a marker you’re unsure about",
                "Reset calmly — prog nights are supposed to wipe"
            ],
            [
                "Personal marker → resolve your assignment first",
                "Party stack → be there on time",
                "Floor pattern → move before the hit, not after"
            ],
            [
                "Parse talk in learning parties",
                "Skipping the Normal clear mindset check"
            ],
            "If Normal felt okay, Extreme is the same language spoken faster.",
            false),

        // ---- Dungeon on-ramp ----
        new("holminster", "Holminster Switch", "Overview",
            "Early Shadowbringers dungeon. Great warm-up for reading telegraphs in a small party.",
            [
                "Let the tank pull",
                "Attack what the party is attacking",
                "Move out of boss ground AoEs"
            ],
            [
                "Orange floor under you → walk out",
                "Tank moves to a new pack → follow after enemies are dead or when they call"
            ],
            [
                "Pulling extra packs",
                "Skipping cutscenes shame — watch if you want"
            ],
            "Dungeons are where raid instincts start. You’re practicing already.",
            false),

        new("extreme-any", "Extremes (general)", "Any role",
            "Extremes are the usual first step into ‘real’ high-end. Harder than story trials, kinder than Savage.",
            [
                "Use Teaching / First Clear / No Parse tags",
                "Learn markers in Azem Lingo before the pull",
                "Celebrate phase progress, not just the clear"
            ],
            [
                "Wipe → take a breath, ask what the cue was",
                "Assignment confusion → ask before the next pull"
            ],
            [
                "Joining reclear PFs for your very first learn",
                "Public parse pressure"
            ],
            "Azem’s whole point: you are allowed to learn here.",
            false),

        new("savage-any", "Savage (general)", "Overview",
            "Savage is weekly high-end raiding. Much stricter than Extreme. Soft engage still matters — especially in Teaching statics and first-timer friendly groups.",
            [
                "Clear the matching Extreme/Normal first when possible",
                "Prog with people who agree on Teaching norms",
                "Expect multi-week learning for new tiers"
            ],
            [
                "Wall/checkpoint → that’s progress",
                "Same wipe twice → change one thing, not everything"
            ],
            [
                "Shame for not knowing day-one strats",
                "Parse scoreboards as a measure of worth"
            ],
            "Savage tests preparation and patience. You’re allowed both.",
            false),

        new("ultimate-any", "Ultimate (general)", "Overview",
            "Ultimates are long, multi-phase fights for players who already clear Savage. This is late-game pride content — still doable with the right Teaching static, not a personality test.",
            [
                "Have the required Savage unlock clear",
                "Join a dedicated prog group, not a random reclear",
                "Study one phase at a time"
            ],
            [
                "Phase clear → celebrate, then learn the next door",
                "Confusion → ask for the timeline cue in plain language"
            ],
            [
                "Skipping straight here with no Savage experience",
                "Toxic ‘git gud’ culture — leave those rooms"
            ],
            "Ultimates are marathons. Azem still backs the runner.",
            false),

        // ---- More Dawntrail / on-ramps ----
        new("m2n", "Arcadion Normal — M2 (Honey B. Lovely)", "Overview",
            "Second Arcadion normal floor. Expect heart/partner patterns, knockbacks, and flirtatious chaos that still reads as clear telegraphs once you’ve seen them once.",
            [
                "Watch for partner/heart pairings and resolve them cleanly",
                "Respect knockback directions — preposition before the hit",
                "Leave baited AoEs at the edge, then return"
            ],
            [
                "Heart / partner cue → find your person or spot",
                "Knockback telegraph → stand so you land safe",
                "Spread or stack marker → resolve, then regroup"
            ],
            [
                "Savage heart timelines",
                "Parse talk in a first clear"
            ],
            "M2 Normal is a dance lesson. Missing a step once is how you learn the song.",
            false),

        new("m2n", "Arcadion Normal — M2 (Honey B. Lovely)", "Healer",
            "Plan heals around raidwides and the moments people mis-resolve hearts.",
            [
                "Top the party before obvious raidwides",
                "Be ready to raise after knockback mistakes",
                "Resolve your own partner/spread cues — healers get marked too"
            ],
            [
                "Raidwide cast → group heal window",
                "Someone yeeted into danger → raise when safe",
                "Stack marker → go in, then heal"
            ],
            [
                "Standing still through a knockback to finish a GCD",
                "Shame for first-timer hearts"
            ],
            "Your raises teach the room it’s safe to try again.",
            false),

        new("syrcus-tower", "Syrcus Tower", "Overview",
            "Second Crystal Tower alliance raid. Still friendly to first-timers. Floor telegraphs and add priorities matter more than perfect optimization.",
            [
                "Stay with your alliance’s assigned path",
                "Help burn adds when the party focuses them",
                "Leave glowing danger; soak only what the group is soaking"
            ],
            [
                "Ground telegraph → safe ground",
                "Tower / soak circle understaffed → step in if you’re free",
                "Tankbuster on a tank → everyone else stay out of frontal cleaves"
            ],
            [
                "Carrying all three alliances’ strategy alone",
                "Parse culture"
            ],
            "Crystal Tower is how a generation learned 24-man. You’re in good company.",
            false),

        new("the-world-of-darkness", "The World of Darkness", "Overview",
            "Third Crystal Tower alliance. Longer and a bit spicier than Labyrinth, still a classic soft on-ramp into alliance habits.",
            [
                "Follow your alliance’s route calls",
                "Treat cloud/floor patterns as real danger",
                "Help with soaks near you — don’t sprint past an empty tower"
            ],
            [
                "Spread markers → give space",
                "Stack → pile on",
                "Add spawn → swap DPS to the add if tanks/healers need it"
            ],
            [
                "Skipping Labyrinth/Syrcus practice if you’re brand new to 24-man",
                "Yelling at sprouts in alliance chat"
            ],
            "Finishing Crystal Tower is a real milestone. Soft engage the whole way.",
            false),

        new("dohn-mheg", "Dohn Mheg", "Overview",
            "Shadowbringers dungeon with playful telegraphs and clear boss patterns. Great middle step after Holminster.",
            [
                "Let the tank establish pulls",
                "Watch boss cast bars and floor cues",
                "Stack or spread when marked — same language as raids"
            ],
            [
                "Orange floor → leave it",
                "Stack marker → stand on the person",
                "Boss turns for a cleave → don’t stand in front unless you’re the tank"
            ],
            [
                "Pulling wall-to-wall before the tank is ready",
                "Skipping the fun of the zone because you’re rushing"
            ],
            "If Dohn Mheg feels readable, you’re ready for harder dungeons and trials.",
            false),

        new("m1s", "Arcadion Savage — M1S (Black Cat)", "Overview",
            "Savage version of Black Cat. Same arena language as Normal, much tighter timing and less room for mis-baits. Teaching / First Clear / No Parse tags matter here.",
            [
                "Clear M1 Normal first so cleaves and baits feel familiar",
                "Prog one wall at a time with agreed Teaching norms",
                "Call when you have a bait you’re unsure about"
            ],
            [
                "Cleave → exact safe side, early",
                "Personal bait → empty space, not the party heap",
                "Wipe at the same spot twice → change one habit"
            ],
            [
                "Day-one parse pressure in a learning static",
                "Joining reclear PFs for your first learn"
            ],
            "Hitting a new wall in M1S is progress wearing a scary costume.",
            false),

        new("savage-any", "Savage (general)", "Healer",
            "You’re the party’s second chance machine. Mitigate raidwides, raise on safe ground, and keep your own feet honest.",
            [
                "Plan mitigation tools for known raidwides",
                "Raise after the floor clears, not during the hit",
                "Resolve your own stack/spread/tether before finishing a cast"
            ],
            [
                "Raidwide → shields/heals in the window you practiced",
                "Tankbuster → help if your kit supports the tank",
                "Someone down after a bait → raise when safe"
            ],
            [
                "Greeding a cast through a cleave",
                "Carrying shame for a wipe that taught the room"
            ],
            "Calm heals make Savage feel possible.",
            false),

        new("savage-any", "Savage (general)", "Tank",
            "Stable boss position and honest mitigation. In Teaching groups, your calm positioning is a lesson.",
            [
                "Agree on boss north/center before pulls",
                "Mitigate every tankbuster you can see coming",
                "Don’t drag the hitbox through bait puddles"
            ],
            [
                "Tankbuster telegraph → mitigation",
                "Cleave → face away from the pile",
                "Party needs space → adjust only if it helps"
            ],
            [
                "Speed pulls before the group owns the mec",
                "Tilt after a tankbuster death — reset kindly"
            ],
            "A steady tank is a Teaching tool.",
            false),

        new("savage-any", "Savage (general)", "DPS",
            "Damage from safe ground. Your job in Teaching Savage is clean resolves first, number second.",
            [
                "Drop uptime for a beat if a cleave/bait needs your feet",
                "Take personal markers to empty space",
                "Ask which wall the group is holding tonight"
            ],
            [
                "Spread → make space early",
                "Stack / tower → be there on time",
                "Same wipe twice → change one habit, not your whole rotation"
            ],
            [
                "Parse talk as a measure of belonging",
                "Greeding casts through room-wipes"
            ],
            "Clean feet make you look ready even on a first wall clear.",
            false),

        // ---- M2 complete roles ----
        new("m2n", "Arcadion Normal — M2 (Honey B. Lovely)", "Tank",
            "Hold a readable center and mitigate the big tank hits while the party solves hearts and knockbacks.",
            [
                "Keep the boss still when people need to find partners",
                "Mitigate tankbusters",
                "Don’t drag Honey B through bait puddles"
            ],
            [
                "Tankbuster → mitigation",
                "Knockback on you → land where the party expects",
                "Party clustered wrong → adjust only if it helps"
            ],
            [
                "Spinning the boss during heart resolves",
                "Rushing before the group owns knockback aim"
            ],
            "A calm tank turns M2 into choreography practice.",
            false),

        new("m2n", "Arcadion Normal — M2 (Honey B. Lovely)", "DPS",
            "Resolve hearts and knockbacks cleanly, then return to the boss.",
            [
                "Identify your partner/spot early when hearts appear",
                "Aim knockbacks so you land safe, not into the wall of death",
                "Bring bait AoEs to empty edges"
            ],
            [
                "Heart cue → move to assignment",
                "Knockback telegraph → preposition",
                "Spread marker → give space, then regroup"
            ],
            [
                "Dragging hearts through the melee heap",
                "Ignoring knockback aim for one more GCD"
            ],
            "Good knockback aim is a DPS skill. Soft engage.",
            false),

        // ---- M3 Normal (Brute Bomber) ----
        new("m3n", "Arcadion Normal — M3 (Brute Bomber)", "Overview",
            "Boxing-themed floor. Expect chains/tethers, divebombs, and tag-team style bursts. Telegraphs are loud — respect the ring.",
            [
                "Break or stretch tethers the way your group agreed",
                "Leave divebomb/line telegraphs early",
                "Help soak shared hits when marked as a group"
            ],
            [
                "Tether on you → follow the Teaching call (stretch, stack, or swap)",
                "Dive / dash telegraph → off the line",
                "Stack marker → pile in"
            ],
            [
                "Savage chain timelines on your first Normal clear",
                "Standing in the front row for every dash"
            ],
            "M3 Normal teaches tether literacy. That’s a gift for later Savage.",
            false),

        new("m3n", "Arcadion Normal — M3 (Brute Bomber)", "Healer",
            "Raidwides and tether mistakes create your busy windows.",
            [
                "Shield/heal into obvious party hits",
                "Resolve your own tether before finishing a cast",
                "Raise after the dash clears, not during it"
            ],
            [
                "Raidwide → group heal",
                "Tether → move first",
                "Downed DPS after a dive → raise when safe"
            ],
            [
                "Tanking a dash to finish a GCD",
                "Tilting at first-timer tether swaps"
            ],
            "Your calm after a messy tether teaches the next pull.",
            false),

        new("m3n", "Arcadion Normal — M3 (Brute Bomber)", "Tank",
            "Stable ring position and honest mitigation through bomber bursts.",
            [
                "Pick a home spot and keep the boss readable",
                "Mitigate tankbusters and shared tank hits",
                "Call or model tether answers if you’re Teaching"
            ],
            [
                "Tankbuster → mitigate",
                "Dash through your hitbox → step if needed so the party isn’t clipped",
                "Tether → resolve with everyone else"
            ],
            [
                "Dragging the boss across bait lanes",
                "Speed clears before tethers are understood"
            ],
            "A still ring makes Bomber readable.",
            false),

        new("m3n", "Arcadion Normal — M3 (Brute Bomber)", "DPS",
            "Tethers and dashes are your homework. Damage comes back after feet are done.",
            [
                "Know whether your tether stretches, stacks, or swaps",
                "Leave dash lines immediately",
                "Return to the boss after resolves"
            ],
            [
                "Tether appears → move to answer",
                "Line/dive → off it",
                "Stack → go in"
            ],
            [
                "Clipping the party with a bad tether answer",
                "Greeding through a dash"
            ],
            "Clean tether answers feel like winning even before the clear.",
            false),

        // ---- M4 Normal (Wicked Thunder) ----
        new("m4n", "Arcadion Normal — M4 (Wicked Thunder)", "Overview",
            "Light-heavyweight finale. Lightning lines, towers/soaks, and witchy telegraphs. Normal still telegraphs generously — learn the arena language here.",
            [
                "Dodge line AoEs early; lightning is not a suggestion",
                "Fill towers/soaks near you when understaffed",
                "Spread when marked; stack when called"
            ],
            [
                "Line telegraph → step off",
                "Tower up → step in if it’s your job",
                "Spread markers → make space"
            ],
            [
                "Memorizing Savage-only timelines first",
                "Standing in every pretty lightning VFX"
            ],
            "Clearing M4 Normal is a real Arcadion door. Soft engage.",
            false),

        new("m4n", "Arcadion Normal — M4 (Wicked Thunder)", "Healer",
            "Lightning raidwides and tower misses define your panic windows — prepare them.",
            [
                "Top before obvious raidwides",
                "Resolve your own spread/tower before healing",
                "Raise after lines clear"
            ],
            [
                "Raidwide → heal window",
                "Tower understaffed → help if free",
                "Someone fried by a line → raise when safe"
            ],
            [
                "Standing in lines to finish a cast",
                "Blaming tower first-timers"
            ],
            "Alive healers clear M4 more often than perfect ones.",
            false),

        new("m4n", "Arcadion Normal — M4 (Wicked Thunder)", "Tank",
            "Hold a clean mid/north and mitigate through thunder bursts.",
            [
                "Keep Wicked Thunder centered for line readability",
                "Mitigate tankbusters",
                "Help model tower takes if Teaching"
            ],
            [
                "Tankbuster → mitigate",
                "Lines through mid → adjust only if it helps the party",
                "Tower → take assigned soaks"
            ],
            [
                "Spinning the boss during line dodges",
                "Leaving towers empty as a joke"
            ],
            "Readable mid is half of M4 Normal.",
            false),

        new("m4n", "Arcadion Normal — M4 (Wicked Thunder)", "DPS",
            "Lines and towers first. Uptime second.",
            [
                "Leave lightning lines early",
                "Take your tower when it’s yours",
                "Spread cleanly, then regroup on the boss"
            ],
            [
                "Line → move",
                "Tower → soak",
                "Spread → space"
            ],
            [
                "Clipping friends with late spreads",
                "Skipping towers for uptime"
            ],
            "Tower discipline here pays off in every later raid.",
            false),

        // ---- Dawntrail trials (Normal) ----
        new("valigarmanda-normal", "Worqor Lar Dor — Valigarmanda", "Overview",
            "Dawntrail’s first major trial. Feather/arena hazards, elemental bursts, and clear floor language. Story Extreme is harder; Normal teaches the nest.",
            [
                "Watch the nest edges and feather/ice/fire patterns",
                "Resolve spreads and stacks on time",
                "Leave glowing danger even if the cast bar is pretty"
            ],
            [
                "Spread → give space",
                "Stack → go in",
                "Half-room / line hazard → preposition to the safe side"
            ],
            [
                "Extreme-only assignments on your first Normal clear",
                "Standing still for cutscene brain"
            ],
            "If Normal feels readable, you’re already practicing Extreme literacy.",
            false),

        new("valigarmanda-normal", "Worqor Lar Dor — Valigarmanda", "Healer",
            "Raidwides hit on a rhythm — plan heals, keep your own feet honest.",
            [
                "Heal into party-wide bursts",
                "Raise after hazards clear",
                "Don’t eat a feather/line to finish a GCD"
            ],
            [
                "Raidwide → group heal",
                "Spread on you → move first",
                "Downed player → raise when safe"
            ],
            [
                "Ignoring your spread because someone else is low",
                "Parse talk in a story clear"
            ],
            "Your raises make first-timers brave enough to try Extreme later.",
            false),

        new("valigarmanda-normal", "Worqor Lar Dor — Valigarmanda", "Tank",
            "Hold Valigarmanda steady and mitigate the obvious tank hits.",
            [
                "Keep the boss centered when the nest needs space",
                "Mitigate tankbusters",
                "Face cleaves away from the pile"
            ],
            [
                "Tankbuster → mitigate",
                "Cleave → face out",
                "Party needs a safe half → don’t drag them into it"
            ],
            [
                "Spinning during spreads",
                "Rushing Extreme the same night if the party is shaky"
            ],
            "Stable tanks make the nest feel smaller.",
            false),

        new("valigarmanda-normal", "Worqor Lar Dor — Valigarmanda", "DPS",
            "Dodge the nest. Hit the bird from safe ground.",
            [
                "Leave floor hazards immediately",
                "Take spreads to empty space",
                "Come back after stacks resolve"
            ],
            [
                "Hazard → move",
                "Spread → space",
                "Stack → in"
            ],
            [
                "Clipping the party with late spreads",
                "Standing in pretty feathers"
            ],
            "Clean Normal clears are how Extreme groups get born.",
            false),

        new("zoraal-ja-normal", "Everkeep — Zoraal Ja", "Overview",
            "Second Dawntrail trial. Platforms, sword patterns, adds, and half-room danger. Busier than Valigarmanda — still very learnable.",
            [
                "Know when the arena splits or shifts platforms",
                "Kill or ignore adds based on the Teaching call",
                "Respect half-room and line cleaves early"
            ],
            [
                "Platform / safe-side cue → preposition",
                "Add spawn → swap if that’s the plan",
                "Stack/spread → resolve, then return"
            ],
            [
                "Skipping Valigarmanda comfort before learning this",
                "Arguing strats mid-cast"
            ],
            "Everkeep Normal is denser, not meaner. Soft engage.",
            false),

        new("zoraal-ja-normal", "Everkeep — Zoraal Ja", "Healer",
            "Platform mistakes and raidwides create your raises — budget for them.",
            [
                "Top before big party hits",
                "Resolve your own platform/side before healing",
                "Raise after the cleave passes"
            ],
            [
                "Raidwide → heal",
                "Wrong platform death → raise when safe",
                "Stack → go in"
            ],
            [
                "Healing from the death side of a half-room cleave",
                "Shame for first-timer platform swaps"
            ],
            "Calm heals turn Everkeep into a classroom.",
            false),

        new("zoraal-ja-normal", "Everkeep — Zoraal Ja", "Tank",
            "Hold Zoraal Ja on the agreed platform/center and mitigate.",
            [
                "Agree facing and home spot before pull",
                "Mitigate tankbusters",
                "Pick up adds when that’s your job"
            ],
            [
                "Tankbuster → mitigate",
                "Add → establish threat if assigned",
                "Half-room cleave → safe side with everyone"
            ],
            [
                "Dragging the boss across platform gaps",
                "Speed pulls before sides are understood"
            ],
            "Clear calls from a tank are Teaching.",
            false),

        new("zoraal-ja-normal", "Everkeep — Zoraal Ja", "DPS",
            "Platforms and cleaves first. Boss second.",
            [
                "Preposition for safe sides",
                "Swap to adds when the plan says so",
                "Don’t greed through half-room hits"
            ],
            [
                "Safe-side cue → move early",
                "Add → burn if called",
                "Spread → space"
            ],
            [
                "Staying on the death platform for uptime",
                "Ignoring add calls"
            ],
            "Good platform feet look like veterans.",
            false),

        new("queen-eternal-normal", "The Interphos — Queen Eternal", "Overview",
            "Later Dawntrail trial with crown/authority themes, stage changes, and denser telegraph stacks. Still Normal — telegraphs tell the truth.",
            [
                "Watch for crown/authority markers and follow the group answer",
                "Leave floor patterns early during stage changes",
                "Stack and soak when the party is assigned to share"
            ],
            [
                "Personal marker → resolve your job",
                "Stage hazard → safe ground",
                "Raidwide → healers top; everyone mitigate if you can"
            ],
            [
                "Extreme crown timelines on pull one of Normal",
                "Parse scoreboards in a story group"
            ],
            "Interphos Normal is a confidence check. You’re allowed to pass slowly.",
            false),

        // ---- Extremes with roles ----
        new("valigarmanda-ex", "Worqor Lar Dor (Extreme) — Valigarmanda", "Healer",
            "Same nest language as Normal, less forgiveness. Mitigate raidwides and raise on safe ground.",
            [
                "Study one visual for feather/element order before Teaching pulls",
                "Heal into raidwides; personal mit if you have it",
                "Resolve your spread before finishing a cast"
            ],
            [
                "Raidwide → heal window",
                "Spread → move first",
                "Wipe → ask which cue you missed, kindly"
            ],
            [
                "Joining silent reclear PFs for first learn",
                "Shame for Normal-brain on pull two"
            ],
            "Your first Extreme heal clear is a door. Soft engage.",
            false),

        new("valigarmanda-ex", "Worqor Lar Dor (Extreme) — Valigarmanda", "Tank",
            "Stable nest, honest mitigation, model safe sides if Teaching.",
            [
                "Keep Valigarmanda where the party practiced",
                "Mitigate every tankbuster",
                "Call feather/side answers if your group wants calls"
            ],
            [
                "Tankbuster → mitigate",
                "Safe-side cue → be there early",
                "Party scattered → hold still so they can find mid"
            ],
            [
                "Silent tilt after a tank death",
                "Dragging into feather lanes"
            ],
            "Teaching tanks make first Extremes possible.",
            false),

        new("valigarmanda-ex", "Worqor Lar Dor (Extreme) — Valigarmanda", "DPS",
            "Survive the nest faster. Damage second while learning.",
            [
                "Preposition earlier than Normal instincts tell you",
                "Take spreads farther than feels dramatic",
                "Ask assignments before the pull if unsure"
            ],
            [
                "Hazard → early move",
                "Spread → wide space",
                "Stack → on time"
            ],
            [
                "Normal uptime greed in Extreme timing",
                "Quiet confusion — questions are welcome in Teaching"
            ],
            "Living through a new Extreme phase is the parse that matters.",
            false),

        new("zoraal-ja-ex", "Everkeep (Extreme) — Zoraal Ja", "Healer",
            "Platform density goes up. Budget raises and keep your own side honest.",
            [
                "Know the big heal windows from your group’s plan",
                "Platform first, heal second",
                "Raise after cleaves, not during"
            ],
            [
                "Raidwide → heal",
                "Wrong side → fix feet, then heal",
                "Stack → in"
            ],
            [
                "Carrying shame for a platform wipe",
                "Healing from death side"
            ],
            "Extreme Everkeep rewards calm more than hero GCDs.",
            false),

        new("zoraal-ja-ex", "Everkeep (Extreme) — Zoraal Ja", "Tank",
            "Platform ownership and mitigation. Teaching hosts: say the wall out loud.",
            [
                "Agree platforms and facing before pull",
                "Mitigate tankbusters",
                "Pick up adds on the plan"
            ],
            [
                "Tankbuster → mitigate",
                "Platform swap → move with the party",
                "Add → threat if assigned"
            ],
            [
                "Silent reposition fights mid-pull",
                "Reclear pace in a First Clear group"
            ],
            "A spoken wall is a kindness.",
            false),

        new("zoraal-ja-ex", "Everkeep (Extreme) — Zoraal Ja", "DPS",
            "Sides and adds on Extreme timing. Drop uptime when feet need it.",
            [
                "Preposition harder than Normal",
                "Burn adds when called",
                "Call if your marker confuses you"
            ],
            [
                "Safe side → early",
                "Add → swap",
                "Spread → space"
            ],
            [
                "Death-platform greed",
                "Quiet wrong-side syndrome"
            ],
            "Asking a marker question is a DPS tool.",
            false),

        new("queen-eternal-ex", "Sphene's Burden (Extreme) — Queen Eternal", "Overview",
            "Dawntrail Extreme with denser crown/authority patterns than Interphos Normal. Join Teaching / First Clear / No Parse for the learn.",
            [
                "Clear Queen Eternal Normal first when you can",
                "Learn one phase wall at a time",
                "Credit visual creators if you share links in Guides"
            ],
            [
                "Personal authority/crown cue → your assignment",
                "Stage hazard → safe ground early",
                "Wipe → name the cue, not the player"
            ],
            [
                "Day-one reclear PFs for first pulls",
                "Parse as personality"
            ],
            "Sphene’s Burden Extreme is a pride fight. Take the door kindly.",
            false),

        new("endsinger-ex", "Endsinger's Aria (Extreme)", "Overview",
            "Beloved Endwalker Extreme. Planets, knockbacks, and big readable patterns. Still one of the best first “real” Extremes for many players.",
            [
                "Study planet/knockback answers your group uses",
                "Personal mit on big hits if you have it",
                "Celebrate phase progress"
            ],
            [
                "Planet / safe spot cue → preposition",
                "Knockback → aim to live",
                "Stack → in"
            ],
            [
                "Shame for needing a guide",
                "Skipping Teaching tags on first learn"
            ],
            "Endsinger Extreme has carried a lot of firsts. You can be next.",
            false),

        // ---- Alliance expansions ----
        new("labyrinth-of-the-ancients", "Labyrinth of the Ancients", "Healer",
            "Heal your party of eight. Alliance is large — your job is local.",
            [
                "Keep your party topped through trash and bosses",
                "Raise your party members first",
                "Leave floor telegraphs even while casting"
            ],
            [
                "Party HP drops → heal",
                "Ally down in your party → raise",
                "Orange floor → move"
            ],
            [
                "Chasing every distant alliance death",
                "Skipping your own dodge"
            ],
            "Local heals clear Labyrinth.",
            false),

        new("labyrinth-of-the-ancients", "Labyrinth of the Ancients", "Tank",
            "Hold your route’s packs and face bosses away from friends.",
            [
                "Establish threat on your pulls",
                "Mitigate obvious tank hits",
                "Follow alliance path calls"
            ],
            [
                "New pack → pickup",
                "Cleave → face out",
                "Path split → stay with your alliance"
            ],
            [
                "Pulling three alliances’ trash alone",
                "Tilt in alliance chat"
            ],
            "Patient tanks make Labyrinth kind.",
            false),

        new("labyrinth-of-the-ancients", "Labyrinth of the Ancients", "DPS",
            "Hit the focus target and leave the glow.",
            [
                "Attack what your party is attacking",
                "Move for telegraphs",
                "Help soaks near you if empty"
            ],
            [
                "Floor glow → leave",
                "Stack → in",
                "Add → burn if called"
            ],
            [
                "Pulling extra packs",
                "Standing in boss frontals"
            ],
            "Alive DPS clears Labyrinth. Soft engage.",
            false),

        new("san-doria-the-second-walk", "San d'Oria: The Second Walk", "Overview",
            "Second Dawntrail alliance raid. Same 24-man habits as Jeuno — local party focus, floor honesty, soak help near you.",
            [
                "Stay with your alliance path",
                "Resolve markers near your party",
                "Help understaffed soaks beside you"
            ],
            [
                "Floor danger → out (unless it’s a soak)",
                "Stack → on the marked player",
                "Spread → space"
            ],
            [
                "Calling strategy for all 24 alone",
                "Mean alliance chat — leave or mute, don’t match it"
            ],
            "Second Walk is still a soft door. Hold it for someone else.",
            false),

        new("jeuno-the-first-walk", "Jeuno: The First Walk", "Any role",
            "Quick reminder card if you only need the soft rules of Jeuno.",
            [
                "Your party of eight is your home",
                "Floor first, damage second",
                "Soaks near you are community service"
            ],
            [
                "Glow under you → usually leave",
                "Stack → share",
                "Spread → space"
            ],
            [
                "Parse culture in alliance",
                "Carrying shame for a first wipe"
            ],
            "Jeuno forgives learning. Soft engage.",
            false),

        // ---- DT dungeon on-ramps ----
        new("worqor-zormor", "Worqor Zormor", "Overview",
            "Early Dawntrail dungeon. Practice tank-led pulls, telegraph reading, and small-party stack/spread language.",
            [
                "Let the tank pull",
                "Attack the focus target",
                "Leave boss floor AoEs"
            ],
            [
                "Orange floor → out",
                "Stack marker → in",
                "Tank moves on → follow when safe"
            ],
            [
                "Wall-to-wall before the tank is ready",
                "Skipping every cutscene shame — watch if you want"
            ],
            "DT dungeons are raid practice in a smaller room.",
            false),

        new("alexandria", "Alexandria", "Overview",
            "Later Dawntrail dungeon with denser boss patterns. Great bridge toward trial confidence.",
            [
                "Read cast bars and floor together",
                "Resolve markers like a mini-trial",
                "Stay with the party’s safe side"
            ],
            [
                "Cleave / half-room → safe side",
                "Spread → space",
                "Stack → share"
            ],
            [
                "Pulling before raises are done",
                "Quiet confusion — ask in party chat"
            ],
            "If Alexandria feels fair, trials will feel fairer.",
            false),

        new("vanguard", "Vanguard", "Overview",
            "Dawntrail dungeon with clear boss telegraphs and good practice for following the tank’s pace.",
            [
                "Match the tank’s pull size",
                "Burn the correct target",
                "Dodge first, GCD second"
            ],
            [
                "Floor telegraph → move",
                "Tankbuster on tank → don’t stand in frontals",
                "Party stack → be there"
            ],
            [
                "Yanking extra packs",
                "Blaming sprouts for learning pulls"
            ],
            "Kind dungeon pace is Soft Engage training.",
            false),

        // ---- Savage next doors ----
        new("m2s", "Arcadion Savage — M2S (Honey B. Lovely)", "Overview",
            "Savage Honey B. Same heart/knockback language as Normal, tighter timing and harsher mistakes. Teaching tags recommended.",
            [
                "Clear M2 Normal first",
                "Prog hearts/knockbacks as named walls",
                "Call when your partner answer is unclear"
            ],
            [
                "Heart → assignment early",
                "Knockback → aimed landing",
                "Same wipe twice → change one thing"
            ],
            [
                "Reclear PF for first learn",
                "Parse pressure in Teaching statics"
            ],
            "A new M2S wall is still progress.",
            false),

        new("m3s", "Arcadion Savage — M3S (Brute Bomber)", "Overview",
            "Savage Bomber. Tethers and dashes punish late feet. Bring Normal tether literacy with you.",
            [
                "Own your tether answer before the pull",
                "Leave dashes earlier than Normal",
                "Hold one wall per night if the group is new"
            ],
            [
                "Tether → planned answer",
                "Dash → off the line",
                "Raidwide → mitigate + heal"
            ],
            [
                "Silent wrong tether syndrome",
                "Skipping M3 Normal comfort"
            ],
            "Tether confidence is the real M3S unlock.",
            false),

        new("m4s", "Arcadion Savage — M4S (Wicked Thunder)", "Overview",
            "Light-heavyweight Savage finale. Lines and towers on Extreme-adjacent timing. Soft engage still belongs here.",
            [
                "Clear M4 Normal so lines/towers feel familiar",
                "Agree tower plan before pulls",
                "Celebrate first hit of enrage walls"
            ],
            [
                "Line → early dodge",
                "Tower → on time",
                "Wipe → name the mechanic, not the person"
            ],
            [
                "Day-one toxicity",
                "Parse as worth"
            ],
            "M4S clears are pride. Take the door with Teaching friends.",
            false),
    ];

    public static IReadOnlyList<BriefCard> ForFight(string fightId)
    {
        var fight = FightCatalog.Find(fightId);
        var contentType = FightCatalog.ContentTypeFor(fightId) ?? "dungeon";
        var title = fight?.DisplayName ?? fightId;
        return BriefGenerator.ForFight(fightId, title, contentType);
    }

    /// <summary>Every FightCatalog duty with merged hand-written + generated cards.</summary>
    public static IEnumerable<(string ContentType, FightOption Fight, IReadOnlyList<BriefCard> Cards)> AllDuties()
    {
        for (var i = 0; i < FightCatalog.ContentTypes.Length; i++)
        {
            var type = FightCatalog.ContentTypes[i];
            foreach (var fight in FightCatalog.ForContent(type))
                yield return (type, fight, ForFight(fight.Id));
        }
    }
}
