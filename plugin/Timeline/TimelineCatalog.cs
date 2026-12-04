using System;
using System.Collections.Generic;
using System.Linq;
using Azem.Content;

namespace Azem.Timeline;

public static class TimelineCatalog
{
    /// <summary>
    /// Hand-tuned Normal/EX packs with ability-named cues + coaching tips.
    /// Declared before <see cref="Curated"/> so static init order is safe.
    /// </summary>
    private static readonly FightTimeline[] HandAuthored =
    [
        // ── Arcadion Normal (Light-heavyweight) ──────────────────────────────
        new()
        {
            FightId = "m1n",
            DisplayName = "Arcadion Normal — M1 (Black Cat)",
            DutyNameHints = ["AAC Light-heavyweight M1", "Light-heavyweight M1", "Black Cat"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m1n-rw", "Bloody Scratch", CueKind.Raidwide,
                    ["Bloody Scratch"], [CastCategory.Raidwide], 5500,
                    "You lived Bloody Scratch — party mit/heal window held.",
                    "Next try (M1): treat Bloody Scratch as a topped-up HP check, then feet."),
                Cue("m1n-cleave", "One-two Paw / Crossing", CueKind.Survive,
                    ["One-two Paw", "Black Cat Crossing", "Prowling Gale", "Grimalkin Gale"],
                    [CastCategory.Cleave], 7500,
                    "You lived a paw/Crossing safe-side window.",
                    "Next try (M1): glowing paw/line → commit to the safe side early; Crossing is two waves."),
                Cue("m1n-tb", "Biscuit Maker", CueKind.Survive,
                    ["Biscuit Maker", "Clawful"], [CastCategory.Tankbuster, CastCategory.Stack], 6000,
                    "You stayed up through Biscuit Maker / Clawful.",
                    "Next try (M1): tanks mit Biscuit Maker; Clawful is a stack — pile in."),
                Cue("m1n-mouser", "Mouser tiles", CueKind.Survive,
                    ["Mouser"], [CastCategory.Floor], 9000,
                    "You survived Mouser — you weren’t on a double-hit tile.",
                    "Next try (M1): Mouser hits tiles twice to break them — stand on once-safe / never-hit tiles."),
                Cue("m1n-elevate", "Elevate and Eviscerate", CueKind.Survive,
                    ["Elevate and Eviscerate"], [CastCategory.Knockback, CastCategory.Spread], 8500,
                    "You landed Elevate onto a healthy tile.",
                    "Next try (M1): aim the knock arrow onto an undamaged tile — red arrow = death."),
                Cue("m1n-kb", "Shockwave", CueKind.Survive,
                    ["Shockwave"], [CastCategory.Knockback], 6500,
                    "You lived Shockwave knockback.",
                    "Next try (M1): preposition so Shockwave lands you on safe ground (or resist)."),
                Cue("m1n-clone", "Copycat / Soulshade", CueKind.Survive,
                    ["Copycat", "Soulshade", "Nine Lives", "Overshadow", "Predaceous Pounce"],
                    [CastCategory.Cleave, CastCategory.Floor], 9000,
                    "You respected a clone/copy window.",
                    "Next try (M1): clone telegraphs count like the real cast — same feet answer.")
            ]
        },
        new()
        {
            FightId = "m2n",
            DisplayName = "Arcadion Normal — M2 (Honey B. Lovely)",
            DutyNameHints = ["AAC Light-heavyweight M2", "Light-heavyweight M2", "Honey B. Lovely", "Honey B Lovely"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m2n-rw", "Call Me Honey / Finale", CueKind.Raidwide,
                    ["Call Me Honey", "Honey B. Finale", "Honey B. Live"], [CastCategory.Raidwide], 6000,
                    "You lived a Honey B raidwide / Live transition.",
                    "Next try (M2): top before Call Me Honey / Live — hearts start after Live."),
                Cue("m2n-donut-line", "Tempting Twist / Beeline", CueKind.Survive,
                    ["Tempting Twist", "Honey Beeline", "Blow Kiss", "Loveseeker"],
                    [CastCategory.Cleave, CastCategory.Floor], 7500,
                    "You dodged Twist/Beeline/Blow Kiss telegraphs.",
                    "Next try (M2): Twist = donut (in), Beeline = line (flanks), Blow Kiss = late frontal cone."),
                Cue("m2n-tb", "Honeyed Breeze", CueKind.Survive,
                    ["Honeyed Breeze"], [CastCategory.Tankbuster], 5500,
                    "You stayed up through Honeyed Breeze.",
                    "Next try (M2): both tanks take narrow conal breezes — mit and don’t share."),
                Cue("m2n-hearts", "Love Me Tender / hearts", CueKind.Survive,
                    ["Love Me Tender", "Heartsore", "Heartsick", "Alarm Pheromones"],
                    [CastCategory.Spread, CastCategory.Floor], 9000,
                    "You kept heart stacks under control on Tender windows.",
                    "Next try (M2): each hit adds a heart — three charms you. Dodge first, hug never."),
                Cue("m2n-towers", "Fracture towers", CueKind.Survive,
                    ["Fracture"], [CastCategory.Tower], 7000,
                    "You soaked Fracture towers when needed.",
                    "Next try (M2): one body per tower — empty towers heart the whole party."),
                Cue("m2n-venom", "Splash / Drop of Venom", CueKind.Survive,
                    ["Splash of Venom", "Drop of Venom"], [CastCategory.Spread, CastCategory.Stack, CastCategory.Floor], 8500,
                    "You resolved venom enhancements without lethal overlaps.",
                    "Next try (M2): after Beeline poison globs, spread (Splash) or stack (Drop) — vul makes overlap lethal.")
            ]
        },
        new()
        {
            FightId = "m3n",
            DisplayName = "Arcadion Normal — M3 (Brute Bomber)",
            DutyNameHints = ["AAC Light-heavyweight M3", "Light-heavyweight M3", "Brute Bomber"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m3n-rw", "Brutal Impact", CueKind.Raidwide,
                    ["Brutal Impact"], [CastCategory.Raidwide], 6000,
                    "You lived Brutal Impact multi-hits.",
                    "Next try (M3): Impact is multi-hit raidwide — mit early, heal through the string."),
                Cue("m3n-tb", "Knuckle Sandwich", CueKind.Survive,
                    ["Knuckle Sandwich"], [CastCategory.Tankbuster, CastCategory.Stack], 5500,
                    "You survived Knuckle Sandwich.",
                    "Next try (M3): shared tankbuster — both tanks stack and mit."),
                Cue("m3n-lariat", "Brutal Lariat / Combo", CueKind.Survive,
                    ["Brutal Lariat", "Lariat Combo", "Murderous Mist"],
                    [CastCategory.Cleave], 8000,
                    "You lived Lariat / Mist cleaves.",
                    "Next try (M3): raised fist = that side dies; Mist = go behind; Combo = re-read after first dash."),
                Cue("m3n-towers", "Barbarous Barrage", CueKind.Survive,
                    ["Barbarous Barrage"], [CastCategory.Tower, CastCategory.Knockback], 7500,
                    "You soaked Barrage towers without yeeting into death.",
                    "Next try (M3): soak bomb towers — expect knock from center; land safe."),
                Cue("m3n-spin", "Fire / Infernal Spin", CueKind.Survive,
                    ["Fire Spin", "Infernal Spin", "Fuses of Fury"],
                    [CastCategory.Cleave, CastCategory.Floor], 8500,
                    "You rotated through Spin / fuse bombs.",
                    "Next try (M3): follow spin direction; short fuse before long; Infernal adds rings + bait circles."),
                Cue("m3n-stack", "Brutal Burn", CueKind.Survive,
                    ["Brutal Burn"], [CastCategory.Stack], 5500,
                    "You were in for Brutal Burn.",
                    "Next try (M3): Burn = stack — pile in, then feet.")
            ]
        },
        new()
        {
            FightId = "m4n",
            DisplayName = "Arcadion Normal — M4 (Wicked Thunder)",
            DutyNameHints = ["AAC Light-heavyweight M4", "Light-heavyweight M4", "Wicked Thunder"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m4n-rw", "Wrath of Zeus", CueKind.Raidwide,
                    ["Wrath of Zeus", "Wicked Hypercannon", "Soaring Soulpress", "Wicked Bolt"],
                    [CastCategory.Raidwide, CastCategory.Stack], 6500,
                    "You lived Zeus / stack / Hypercannon pressure.",
                    "Next try (M4): top for Wrath; Wicked Bolt / Soulpress = stacks; Hypercannon is soft enrage mit."),
                Cue("m4n-side", "Sidewise Spark / Sabbath", CueKind.Survive,
                    ["Sidewise Spark", "Shadows' Sabbath", "Shadows’ Sabbath"],
                    [CastCategory.Cleave], 8000,
                    "You lived Sidewise / Sabbath half-room cleaves.",
                    "Next try (M4): cubes gather = that half dies; Sabbath clone adds a second half-room — re-read."),
                Cue("m4n-tb", "Wicked Jolt", CueKind.Survive,
                    ["Wicked Jolt"], [CastCategory.Tankbuster], 5500,
                    "You stayed up through Wicked Jolt.",
                    "Next try (M4): line tankbuster — tanks mit; others off the line."),
                Cue("m4n-cannon", "Stampeding Thunder / Blast", CueKind.Survive,
                    ["Stampeding Thunder", "Threefold Blast", "Fourfold Blast", "Fivefold Blast"],
                    [CastCategory.Cleave, CastCategory.Floor], 9500,
                    "You survived cannon column + Blast half-rooms.",
                    "Next try (M4): safe column first (don’t fall); then watch cannon side markers for Blast flips."),
                Cue("m4n-spread", "Thunderslam / Thunderstorm", CueKind.Survive,
                    ["Thunderslam", "Thunderstorm", "Witch Hunt"],
                    [CastCategory.Spread, CastCategory.Floor], 7500,
                    "You resolved slam/storm/Witch Hunt baits.",
                    "Next try (M4): Thunderstorm spreads are vul’d — no overlap; Witch Hunt spirals = keep moving."),
                Cue("m4n-flight", "Bewitching Flight", CueKind.Survive,
                    ["Bewitching Flight"], [CastCategory.Floor], 8500,
                    "You stood in Flight gaps, then left Burst lines.",
                    "Next try (M4): gaps between wing sprays are safe; glowing lines Burst later — step off.")
            ]
        },

        // ── Arcadion Normal (Cruiserweight) ───────────────────────────────────
        new()
        {
            FightId = "m5n",
            DisplayName = "Arcadion Normal — M5 (Dancing Green)",
            DutyNameHints = ["AAC Cruiserweight M1", "Cruiserweight M1", "Dancing Green"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m5n-cleave", "Do the Hustle / Snap Twist", CueKind.Survive,
                    ["Do the Hustle", "2-snap Twist", "4-snap Twist"],
                    [CastCategory.Cleave], 8500,
                    "You lived Hustle / Snap Twist half-rooms.",
                    "Next try (M5): rainbow wall = that half dies; Snap Twist flips sides after the counted hits — re-commit."),
                Cue("m5n-tb", "Deep Cut", CueKind.Survive,
                    ["Deep Cut"], [CastCategory.Tankbuster], 5500,
                    "You stayed up through Deep Cut.",
                    "Next try (M5): both tanks take conal Deep Cut — mit and don’t share."),
                Cue("m5n-floor", "Funky Floor / Ride the Waves", CueKind.Survive,
                    ["Funky Floor", "Full Beat", "Ride the Waves"],
                    [CastCategory.Floor, CastCategory.Stack], 9000,
                    "You survived Funky Floor / Waves tile pressure.",
                    "Next try (M5): checker tiles → safe squares; Full Beat stacks on a safe tile; Waves leave one column open."),
                Cue("m5n-disco", "Disco Infernal / Burn Baby Burn", CueKind.Survive,
                    ["Disco Infernal", "Burn Baby Burn", "Celebrate Good Times"],
                    [CastCategory.Raidwide, CastCategory.Floor], 10000,
                    "You hit spotlights for Burn Baby Burn.",
                    "Next try (M5): be in a spotlight when your Burn timer hits — miss = stun + heavy damage."),
                Cue("m5n-dance", "Let's Dance! / Pose", CueKind.Survive,
                    ["Ensemble Assemble", "Arcady Night Fever", "Let's Dance!", "Let’s Dance!", "Let's Pose!", "Let’s Pose!"],
                    [CastCategory.Cleave, CastCategory.Raidwide], 12000,
                    "You followed the frog hand cleaves into Pose.",
                    "Next try (M5): raised hand = that side dies (same facing as boss); Grooviness rewards clean dodges."),
                Cue("m5n-frog", "Frogtourage / Eighth Beats", CueKind.Survive,
                    ["Frogtourage", "Moonburn", "Eighth Beats"],
                    [CastCategory.Floor, CastCategory.Stack], 8000,
                    "You stacked Eighth Beats off Moonburn paths.",
                    "Next try (M5): moonwalk columns die — first use middle is safe; stack after.")
            ]
        },
        new()
        {
            FightId = "m6n",
            DisplayName = "Arcadion Normal — M6 (Sugar Riot)",
            DutyNameHints = ["AAC Cruiserweight M2", "Cruiserweight M2", "Sugar Riot"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m6n-rw", "Mousse Mural", CueKind.Raidwide,
                    ["Mousse Mural"], [CastCategory.Raidwide], 5500,
                    "You lived Mousse Mural.",
                    "Next try (M6): top for Mural — it also resets the canvas after landscapes."),
                Cue("m6n-style", "Single / Double Style", CueKind.Survive,
                    ["Single Style", "Double Style", "Paint Bomb", "Heaven Bomb", "Sweet Shot", "Throw-up Target"],
                    [CastCategory.Floor, CastCategory.Cleave], 9000,
                    "You read Style drawings (bomb / wings / arrows / target).",
                    "Next try (M6): fuse bomb = big circle; winged = jumps across; arrows = lines; target redirects arrows."),
                Cue("m6n-party", "Pudding Party / Color Riot", CueKind.Survive,
                    ["Pudding Party", "Color Riot"], [CastCategory.Stack, CastCategory.Tankbuster], 6500,
                    "You resolved Pudding Party / Color Riot.",
                    "Next try (M6): Party = multi-hit healer stack; Color Riot = both tanks mit."),
                Cue("m6n-desert", "Sugarscape desert", CueKind.Survive,
                    ["Sugarscape", "Layer", "Sweltering", "Mousse Touch-up"],
                    [CastCategory.Floor, CastCategory.Spread, CastCategory.Dangerous], 9000,
                    "You survived desert Sugarscape pressure.",
                    "Next try (M6): watch the preview painting — cacti circles + mid quicksand; Touch-up = spreads."),
                Cue("m6n-river", "Taste of Thunder / Fire / Flood", CueKind.Survive,
                    ["Taste of Thunder", "Taste of Fire", "Flood", "Storm"],
                    [CastCategory.Spread, CastCategory.Stack, CastCategory.Floor], 9500,
                    "You lived river thunder/fire/flood windows.",
                    "Next try (M6): river = fire resist / lightning weak; Thunder = spreads; Fire = healer stacks; leave Flood water.")
            ]
        },
        new()
        {
            FightId = "m7n",
            DisplayName = "Arcadion Normal — M7 (Brute Abombinator)",
            DutyNameHints = ["AAC Cruiserweight M3", "Cruiserweight M3", "Brute Abombinator"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m7n-rw", "Brutal Impact / Powerslam", CueKind.Raidwide,
                    ["Brutal Impact", "Powerslam", "Revenge of the Vines", "Neo Bombarian Special"],
                    [CastCategory.Raidwide, CastCategory.Knockback], 7000,
                    "You lived Impact / arena-drop raidwides.",
                    "Next try (M7): Impact multi-hits; Neo Bombarian knocks north — stand north edge; Powerslam drops the floor."),
                Cue("m7n-stone", "Stoneringer / Brutish Swing", CueKind.Survive,
                    ["Stoneringer", "Stoneringer: The Bludgeoning", "Stoneringer: The Stabbing", "Brutish Swing", "Brutal Smash"],
                    [CastCategory.Floor, CastCategory.Tankbuster, CastCategory.Cleave], 8500,
                    "You read club/sword Stoneringer into Swing.",
                    "Next try (M7): club = point-blank, sword = donut; Swing often pairs with OT smash — mit + feet."),
                Cue("m7n-spore", "Spore Sac / Pulp Smash", CueKind.Survive,
                    ["Spore Sac", "Pulp Smash", "Pollen", "Blooming Abomination"],
                    [CastCategory.Floor, CastCategory.Stack, CastCategory.Cleave], 9000,
                    "You stacked Pulp then slipped spore cones.",
                    "Next try (M7): stack first, then stand between the eight cones; kill spore adds for later cover."),
                Cue("m7n-swamp", "Quarry Swamp / Explosion", CueKind.Survive,
                    ["Quarry Swamp", "Explosion"], [CastCategory.Floor, CastCategory.Dangerous], 8500,
                    "You LoS’d Swamp and rotated Explosions.",
                    "Next try (M7): hide behind a Blooming Abomination for Swamp; Explosions = start far and rotate away."),
                Cue("m7n-late", "Glower / Blink / Lariat", CueKind.Survive,
                    ["Glower Power", "Abominable Blink", "Lashing Lariat", "Slaminator", "Sporesplosion"],
                    [CastCategory.Spread, CastCategory.Floor, CastCategory.Cleave], 8500,
                    "You lived late-platform Glower/Blink pressure.",
                    "Next try (M7): Glower = line + spreads; Blink flare goes far; don’t gapclose off the edge.")
            ]
        },
        new()
        {
            FightId = "m8n",
            DisplayName = "Arcadion Normal — M8 (Howling Blade)",
            DutyNameHints = ["AAC Cruiserweight M4", "Cruiserweight M4", "Howling Blade"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m8n-rw", "Extraplanar / Ravenous Saber", CueKind.Raidwide,
                    ["Extraplanar Pursuit", "Ravenous Saber", "Tracking Tremors", "Titanic Pursuit"],
                    [CastCategory.Raidwide, CastCategory.Stack], 7000,
                    "You lived Pursuit / Saber / Tremors pressure.",
                    "Next try (M8): top for Pursuit; Ravenous Saber shrinks the arena; Tremors = multi-hit stack."),
                Cue("m8n-divide", "Great Divide", CueKind.Survive,
                    ["Great Divide"], [CastCategory.Tankbuster, CastCategory.Stack], 5500,
                    "You resolved Great Divide.",
                    "Next try (M8): line stack tankbuster — both tanks share it."),
                Cue("m8n-reign", "Wolves' Reign", CueKind.Survive,
                    ["Wolves' Reign", "Wolves’ Reign"],
                    [CastCategory.Floor, CastCategory.Cleave, CastCategory.Knockback], 9500,
                    "You survived Wolves' Reign combos.",
                    "Next try (M8): point-blank → edge circles → line from the jump → frontal knock cone (resist in P2)."),
                Cue("m8n-moon", "Beckon Moonlight", CueKind.Survive,
                    ["Beckon Moonlight", "Moonbeam's Bite", "Moonbeam’s Bite"],
                    [CastCategory.Cleave], 9000,
                    "You lived Moonlight half-room order.",
                    "Next try (M8): safe from the first two shades, then diagonal to the opposite quadrant."),
                Cue("m8n-chase", "Shadowchase / Bare Fangs", CueKind.Survive,
                    ["Shadowchase", "Bare Fangs", "Fanged Charge", "Terrestrial Rage", "Heavensearth", "Roaring Wind"],
                    [CastCategory.Floor, CastCategory.Cleave, CastCategory.Stack, CastCategory.Spread], 9000,
                    "You got behind Shadowchase heads and dodged Fangs.",
                    "Next try (M8): behind any clone; glowing fangs fire first; Rage baits + Heavensearth stack."),
                Cue("m8n-adds", "Tactical Pack / Titans", CueKind.Survive,
                    ["Tactical Pack", "Weal of Stone", "Weal of Wind", "Gust", "Terrestrial Titans"],
                    [CastCategory.Dangerous, CastCategory.Spread, CastCategory.Stack, CastCategory.Floor], 10000,
                    "You burned pack wolves / read Titan falls.",
                    "Next try (M8): kill both wolves before Saber Intensity 100; Titans fall on the cut line — step off.")
            ]
        },

        // ── Arcadion Normal (Heavyweight) ─────────────────────────────────────
        new()
        {
            FightId = "m9n",
            DisplayName = "Arcadion Normal — M9 (Vamp Fatale)",
            DutyNameHints = ["AAC Heavyweight M1", "Heavyweight M1", "Vamp Fatale"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m9n-rw", "Killer Voice / Crowd Kill", CueKind.Raidwide,
                    ["Killer Voice", "Crowd Kill", "Sadistic Screech", "Finale Fatale", "Insatiable Thirst", "Splattershed"],
                    [CastCategory.Raidwide], 6500,
                    "You lived Vamp Fatale raidwide / Screech arena cuts.",
                    "Next try (M9): top for Voice/Crowd Kill; Screech drops side columns — stay on the 2×4."),
                Cue("m9n-cleave", "Half Moon", CueKind.Survive,
                    ["Half Moon"], [CastCategory.Cleave], 7500,
                    "You lived Half Moon double half-rooms.",
                    "Next try (M9): orb side dies first, then the opposite; later versions add a hitbox line — opposite flank safe."),
                Cue("m9n-stomp", "Vamp Stomp", CueKind.Survive,
                    ["Vamp Stomp"], [CastCategory.Floor], 9000,
                    "You dodged Stomp bats as the ring expanded.",
                    "Next try (M9): mid circle first; bats explode mid → mid-outer → outer as the ring hits them."),
                Cue("m9n-tb", "Hardcore", CueKind.Survive,
                    ["Hardcore"], [CastCategory.Tankbuster], 5500,
                    "You stayed up through Hardcore.",
                    "Next try (M9): both tanks mit Hardcore — later hits get larger."),
                Cue("m9n-coffin", "Coffinmaker / Dead Wake", CueKind.Survive,
                    ["Dead Wake", "Coffinfiller", "Flaying Fry", "Penetrating Pitch"],
                    [CastCategory.Floor, CastCategory.Spread, CastCategory.Stack, CastCategory.Dangerous], 10000,
                    "You burned the Coffinmaker before the tiles ran out.",
                    "Next try (M9): kill Coffinmaker before Dead Wake eats the grid; Fry = spreads, Pitch = healer stacks (vul)."),
                Cue("m9n-finale", "Brutal Rain / Aetherletting", CueKind.Survive,
                    ["Brutal Rain", "Aetherletting", "Barbed Burst", "Fatal Flail"],
                    [CastCategory.Stack, CastCategory.Spread, CastCategory.Tower], 8500,
                    "You resolved Rain stacks / Aetherletting crosses.",
                    "Next try (M9): Rain = multi-hit stack; Aetherletting spreads leave +/X cracks; soak torment towers.")
            ]
        },
        new()
        {
            FightId = "m10n",
            DisplayName = "Arcadion Normal — M10 (Red Hot & Deep Blue)",
            DutyNameHints = ["AAC Heavyweight M2", "Heavyweight M2", "Red Hot", "Deep Blue", "The Xtremes"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m10n-fire", "Alley-oop Inferno / Cutback", CueKind.Survive,
                    ["Alley-oop Inferno", "Cutback Blaze", "Hot Aerial", "Pyrorotation"],
                    [CastCategory.Spread, CastCategory.Floor, CastCategory.Tower, CastCategory.Stack], 9000,
                    "You placed fire safely and soaked Aerial towers.",
                    "Next try (M10): Inferno spreads drop puddles; Cutback cones leave fire; Aerial = one body per tower."),
                Cue("m10n-wave", "Sickest Take-off / Deep Varial", CueKind.Survive,
                    ["Sick Swell", "Sickest Take-off", "Deep Varial"],
                    [CastCategory.Knockback, CastCategory.Cleave, CastCategory.Floor], 9000,
                    "You lived wave knockbacks and Varial cones.",
                    "Next try (M10): resist or land safe off the wave; mid third dies on Take-off; Varial arrow = wide cone destination."),
                Cue("m10n-tb", "Hot / Deep Impact", CueKind.Survive,
                    ["Hot Impact", "Deep Impact"], [CastCategory.Tankbuster], 5500,
                    "You survived Hot/Deep Impact.",
                    "Next try (M10): split tankbusters — mit; keep brothers stacked for AoE when both are up."),
                Cue("m10n-ult", "Xtreme Spectacular", CueKind.Raidwide,
                    ["Xtreme Spectacular", "Divers' Dare", "Divers’ Dare", "Firesnaking", "Watersnaking"],
                    [CastCategory.Raidwide, CastCategory.Dangerous], 8000,
                    "You lived Spectacular / Dare pressure.",
                    "Next try (M10): far from the proximity line, then heal the multi-hit; snaking tethers set Insane Air bait colors."),
                Cue("m10n-maelstrom", "Alley-oop Maelstrom / Insane Air", CueKind.Survive,
                    ["Alley-oop Maelstrom", "Insane Air", "Plunging Snap"],
                    [CastCategory.Cleave, CastCategory.Floor], 9500,
                    "You rotated Maelstrom cones and Insane Air boards.",
                    "Next try (M10): Maelstrom hits safe spots second — move twice; puddles explode; bait your color cones.")
            ]
        },
        new()
        {
            FightId = "m11n",
            DisplayName = "Arcadion Normal — M11 (The Tyrant)",
            DutyNameHints = ["AAC Heavyweight M3", "Heavyweight M3", "The Tyrant", "Tyrant"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m11n-rw", "Crown of Arcadia / Dance", CueKind.Raidwide,
                    ["Crown of Arcadia", "Dance of Domination", "One and Only", "Charybdistopia"],
                    [CastCategory.Raidwide], 7000,
                    "You lived Crown / Dance / One and Only checks.",
                    "Next try (M11): Dance leaves gashes — triangle middles safe; Charybdistopia is HP-to-1, then heal."),
                Cue("m11n-steel", "Draw Steel / Smashdown", CueKind.Survive,
                    ["Draw Steel", "Smashdown", "Trophy Weapons", "Assault Evolved", "Assault Apex", "Ultimate Trophy Weapons"],
                    [CastCategory.Floor, CastCategory.Cleave], 9500,
                    "You read weapon Smashdowns and Assault jumps.",
                    "Next try (M11): scythe = donut, axe = point-blank, sword = plus; follow tether/spawn order on Assault."),
                Cue("m11n-dust", "Void Stardust / Raw Steel", CueKind.Survive,
                    ["Void Stardust", "Raw Steel", "Raw Steel Trophy"],
                    [CastCategory.Spread, CastCategory.Tankbuster], 8000,
                    "You baited Stardust clean and resolved Raw Steel.",
                    "Next try (M11): Stardust = three spreads each — leave the puddles; Raw Steel = OT share + DPS spreads."),
                Cue("m11n-meteor", "Meteorain / Foregone Fatality", CueKind.Survive,
                    ["Meteorain", "Cosmic Kiss", "Foregone Fatality", "Unmitigated Explosion", "Double Tyrannihilation"],
                    [CastCategory.Tower, CastCategory.Tether, CastCategory.Stack, CastCategory.Floor], 10000,
                    "You soaked Meteorain and LoS’d Tyrannihilation.",
                    "Next try (M11): towers leave rocks; tanks grab rock tethers; hide behind the back rock for Double Tyrannihilation."),
                Cue("m11n-flat", "Flatliner / Avalanche", CueKind.Survive,
                    ["Flatliner", "Majestic Meteor", "Fire and Fury", "Mammoth Meteor", "Arcadion Avalanche", "Heartbreak Kick", "Great Wall of Fire"],
                    [CastCategory.Knockback, CastCategory.Floor, CastCategory.Cleave, CastCategory.Tower, CastCategory.Tankbuster], 10000,
                    "You split platforms and survived Avalanche throws.",
                    "Next try (M11): Flatliner knock to E/W (need bodies both sides); Avalanche destroys one platform — ride the knock.")
            ]
        },
        new()
        {
            FightId = "m12n",
            DisplayName = "Arcadion Normal — M12 (Lindwurm)",
            DutyNameHints = ["AAC Heavyweight M4", "Heavyweight M4", "Lindwurm"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("m12n-rw", "The Fixer / Splattershed", CueKind.Raidwide,
                    ["The Fixer", "Splattershed"], [CastCategory.Raidwide], 5500,
                    "You lived Fixer / Splattershed raidwides.",
                    "Next try (M12): top for Fixer; Splattershed also enlarges both arms for the next sequence."),
                Cue("m12n-arm", "Serpentine Scourge / Ravenous Reach", CueKind.Survive,
                    ["Bloodshed", "Serpentine Scourge", "Ravenous Reach", "Venomous Scourge"],
                    [CastCategory.Cleave, CastCategory.Spread], 8500,
                    "You dodged arm cleaves and Reach cones.",
                    "Next try (M12): enlarged arm side dies; Reach = get behind the arm; Burst puddles after."),
                Cue("m12n-coil", "Cruel Coil", CueKind.Survive,
                    ["Cruel Coil", "Constrictor"], [CastCategory.Floor, CastCategory.Dangerous], 9000,
                    "You escaped Cruel Coil before Constrictor.",
                    "Next try (M12): pulled mid + bind — leave through the rotating gap (corners, 90° CCW)."),
                Cue("m12n-tb", "Visceral Burst", CueKind.Survive,
                    ["Visceral Burst"], [CastCategory.Tankbuster], 5500,
                    "You stayed up through Visceral Burst.",
                    "Next try (M12): both tanks mit Visceral Burst."),
                Cue("m12n-grotesque", "Grotesquerie / Feral Fission", CueKind.Survive,
                    ["Grotesquerie", "Dramatic Lysis", "Feral Fission", "Grand Entrance", "Bring Down the House",
                     "Fourth-wall Fusion", "Mindless Flesh"],
                    [CastCategory.Spread, CastCategory.Floor, CastCategory.Knockback, CastCategory.Stack], 11000,
                    "You resolved Grotesquerie debuffs and snake floors.",
                    "Next try (M12): Lysis spreads on timer; Fission snakes destroy tiles; knock arrows / Directed cones — resist or aim safe.")
            ]
        },

        // ── Dawntrail trials ─────────────────────────────────────────────────
        new()
        {
            FightId = "valigarmanda-normal",
            DisplayName = "Worqor Lar Dor — Valigarmanda",
            DutyNameHints = ["Worqor Lar Dor"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("vali-n-hazard", "Nest / elemental hazard", CueKind.Survive,
                    ["Thunderous Breath", "Ice Talon", "Firestorm", "Blighted Bolt", "Strangling Cry", "Volcanic Drop"],
                    [CastCategory.Floor, CastCategory.Cleave], 8000,
                    "You lived a Valigarmanda nest hazard.",
                    "Next try (Vali): leave nest fire/ice/thunder as soon as you recognize the element."),
                Cue("vali-n-rw", "Skyruin / Ruinfall", CueKind.Raidwide,
                    ["Skyruin", "Ruinfall"], [CastCategory.Raidwide], 6000,
                    "You lived a Valigarmanda raidwide.",
                    "Next try (Vali): mit into Skyruin/Ruinfall without standing in leftover nest hazards."),
                Cue("vali-n-spread", "Personal / spread", CueKind.Survive,
                    ["Hail of Feathers", "Arcane Lightning", "Disaster Zone"],
                    [CastCategory.Spread, CastCategory.Floor], 7000,
                    "You resolved Vali personal/spread windows.",
                    "Next try (Vali): personal markers → empty space, then return.")
            ]
        },
        new()
        {
            FightId = "valigarmanda-ex",
            DisplayName = "Worqor Lar Dor (Extreme) — Valigarmanda",
            DutyNameHints = ["Worqor Lar Dor (Extreme)", "The Minstrel's Ballad: Worqor Lar Dor"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("vali-ex-hazard", "Nest / elemental hazard", CueKind.Survive,
                    ["Thunderous Breath", "Ice Talon", "Firestorm", "Blighted Bolt", "Strangling Cry", "Volcanic Drop"],
                    [CastCategory.Floor, CastCategory.Cleave], 7500,
                    "You lived a Vali EX nest hazard window.",
                    "Next try (Vali EX): preposition on elemental cues earlier than Normal — timing is tighter."),
                Cue("vali-ex-rw", "Skyruin / Ruinfall", CueKind.Raidwide,
                    ["Skyruin", "Ruinfall"], [CastCategory.Raidwide], 6000,
                    "You lived a Vali EX raidwide.",
                    "Next try (Vali EX): mit into the raidwide without standing in leftover nest fire."),
                Cue("vali-ex-spread", "Spreads / feathers", CueKind.Survive,
                    ["Hail of Feathers", "Arcane Lightning", "Disaster Zone", "Tulidisaster"],
                    [CastCategory.Spread, CastCategory.Stack, CastCategory.Floor], 8000,
                    "You resolved Vali EX personal responsibility windows.",
                    "Next try (Vali EX): spread means empty space — Extreme overlap is less forgiving."),
                Cue("vali-ex-add", "Adds / nest pressure", CueKind.Survive,
                    ["Strangling Cry", "Flame Magick", "Freezing Magick", "Levin Magick"],
                    [CastCategory.Dangerous, CastCategory.Floor], 8500,
                    "You stayed alive through nest add pressure.",
                    "Next try (Vali EX): kill/control nest adds without eating floor — feet still win.")
            ]
        },
        new()
        {
            FightId = "zoraal-ja-ex",
            DisplayName = "Everkeep (Extreme) — Zoraal Ja",
            DutyNameHints = ["Everkeep (Extreme)", "The Minstrel's Ballad: Everkeep"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("zja-ex-rw", "Actualize / Dawn of an Age", CueKind.Raidwide,
                    ["Actualize", "Dawn of an Age"], [CastCategory.Raidwide], 6500,
                    "You lived Actualize / Dawn raidwides.",
                    "Next try (Zoraal EX): top for Actualize; Dawn shrinks the arena — expect falling deaths after."),
                Cue("zja-ex-half", "Half Full / Forward-Backward", CueKind.Survive,
                    ["Half Full", "Forward Half", "Backward Half", "Half Circuit"],
                    [CastCategory.Cleave], 8000,
                    "You lived glowing-sword half-room cleaves.",
                    "Next try (Zoraal EX): glowing sword side dies; Forward Half turns after the jump — re-check facing."),
                Cue("zja-ex-divide", "Multidirectional Divide", CueKind.Survive,
                    ["Multidirectional Divide"], [CastCategory.Floor], 7500,
                    "You found safe space in Multidirectional Divide.",
                    "Next try (Zoraal EX): read the full cross + protruding lines before you commit."),
                Cue("zja-ex-swords", "Vollok / Gateway / Forged Track", CueKind.Survive,
                    ["Vollok", "Sync", "Greater Gateway", "Blade Warp", "Forged Track", "Chasm of Vollok", "Drum of Vollok"],
                    [CastCategory.Floor, CastCategory.Knockback, CastCategory.Stack], 9500,
                    "You survived sword-platform / gateway windows.",
                    "Next try (Zoraal EX): fire gateway widens, wind knocks — plan the tile before Forged Track runs."),
                Cue("zja-ex-proj", "Projection of Triumph / Turmoil", CueKind.Survive,
                    ["Projection of Triumph", "Projection of Turmoil"],
                    [CastCategory.Floor, CastCategory.Stack], 9000,
                    "You resolved Projection windows.",
                    "Next try (Zoraal EX): Triumph = donut/circle when swords meet; Turmoil = don’t cross the stack line with Projection."),
                Cue("zja-ex-tb", "Bitter Whirlwind / Regicidal Rage", CueKind.Survive,
                    ["Bitter Whirlwind", "Regicidal Rage"], [CastCategory.Tankbuster, CastCategory.Tether], 7000,
                    "You handled tank tether / Whirlwind pressure.",
                    "Next try (Zoraal EX): tanks take Regicidal; Whirlwind is 3-hit — swap or invuln."),
                Cue("zja-ex-stack", "Duty's Edge / Burning Chains", CueKind.Survive,
                    ["Duty's Edge", "Duty’s Edge", "Burning Chains", "Aero III"],
                    [CastCategory.Stack, CastCategory.Tether, CastCategory.Knockback], 8000,
                    "You lived Duty's Edge / chains / Aero platforms.",
                    "Next try (Zoraal EX): Edge = 4-hit stack mit; stretch Burning Chains; Aero swaps platforms once.")
            ]
        },
        new()
        {
            FightId = "queen-eternal-ex",
            DisplayName = "Sphene's Burden (Extreme) — Queen Eternal",
            DutyNameHints =
            [
                "Sphene's Burden",
                "Sphene’s Burden",
                "The Minstrel's Ballad: Sphene's Burden",
                "Queen Eternal"
            ],
            TrackAllDangerousCasts = true,
            Cues =
            [
                Cue("qe-ex-rw", "Aethertithe / Royal Domain / Dying Memory", CueKind.Raidwide,
                    ["Aethertithe", "Royal Domain", "Dying Memory", "World Shatter", "Virtual Shift", "Authority Eternal"],
                    [CastCategory.Raidwide], 6500,
                    "You lived Queen Eternal raidwide / arena-shift pressure.",
                    "Next try (Queen EX): top through Aethertithe; Virtual Shift / World Shatter change the stage — reorient feet."),
                Cue("qe-ex-cleave", "Legitimate Force", CueKind.Survive,
                    ["Legitimate Force", "Retribute"], [CastCategory.Cleave], 7500,
                    "You lived Legitimate Force half-rooms.",
                    "Next try (Queen EX): Force hits one half then the other — don’t dodge once and freeze."),
                Cue("qe-ex-tb", "Prosecution of War", CueKind.Survive,
                    ["Prosecution of War"], [CastCategory.Tankbuster], 6500,
                    "You survived Prosecution of War.",
                    "Next try (Queen EX): double tankbuster with vul — swap mid or invuln."),
                Cue("qe-ex-laws", "Laws of Wind / Earth / Ice", CueKind.Survive,
                    ["Laws of Wind", "Laws of Earth", "Laws of Ice", "Aeroquell", "Gravitational Empire", "Meteor Impact", "Weighty Blow"],
                    [CastCategory.Tower, CastCategory.Knockback, CastCategory.Floor, CastCategory.Spread], 9500,
                    "You resolved a Laws phase window.",
                    "Next try (Queen EX): Wind = shared + knock later; Earth = towers + meteors; Ice = keep moving on bridges."),
                Cue("qe-ex-coronation", "Coronation / Absolute Authority", CueKind.Survive,
                    ["Coronation", "Atomic Ray", "Ruthless Regalia", "Absolute Authority"],
                    [CastCategory.Spread, CastCategory.Stack, CastCategory.Knockback, CastCategory.Floor], 10000,
                    "You lived Coronation → Absolute Authority.",
                    "Next try (Queen EX): place your laser pair cleanly, then Absolute Authority stack-walk + knockback resist."),
                Cue("qe-ex-lines", "Divide and Conquer / Rush", CueKind.Survive,
                    ["Divide and Conquer", "Rush", "Missing Link", "Drear Rising", "Royal Banishment"],
                    [CastCategory.Floor, CastCategory.Tether, CastCategory.Spread], 8000,
                    "You resolved line/tether pressure.",
                    "Next try (Queen EX): Divide repeats on the same lines; stretch Missing Link; Rush tethers must stretch.")
            ]
        }
    ];

    /// <summary>
    /// All hand ability packs: authored Normals/EX + Arcadion Savage twins + DT extras.
    /// </summary>
    public static readonly FightTimeline[] Curated = BuildCurated();

    private static FightTimeline[] BuildCurated()
    {
        var packs = new List<FightTimeline>(HandAuthored.Length + 40);
        packs.AddRange(HandAuthored);
        packs.AddRange(ArcadionSavagePacks.FromNormals(HandAuthored));
        packs.AddRange(DawntrailExtraPacks.All);
        return packs.ToArray();
    }

    internal static TimelineCue Cue(
        string id,
        string display,
        CueKind kind,
        string[] names,
        CastCategory[] categories,
        int windowMs,
        string survived,
        string watch)
        => new()
        {
            Id = id,
            DisplayName = display,
            Kind = kind,
            MatchNames = names,
            MatchCategories = categories,
            WindowMs = windowMs,
            SurvivedTip = survived,
            WatchTip = watch
        };

    public static FightTimeline? ForFightId(string? fightId)
    {
        if (string.IsNullOrWhiteSpace(fightId))
            return null;
        return Curated.FirstOrDefault(t => t.FightId.Equals(fightId, StringComparison.OrdinalIgnoreCase));
    }

    public static FightTimeline? ForDutyName(string? dutyName)
    {
        if (string.IsNullOrWhiteSpace(dutyName))
            return null;

        FightTimeline? best = null;
        var bestScore = 0;
        foreach (var timeline in Curated)
        {
            var score = ScoreDutyMatch(dutyName, timeline);
            if (score > bestScore)
            {
                bestScore = score;
                best = timeline;
            }
        }

        return bestScore > 0 ? best : null;
    }

    /// <summary>
    /// Always returns a dense timeline for every duty:
    /// hand ability packs when authored, else fight-branded buckets + brief cues
    /// for every FightCatalog entry, else branded universal for unknown duties.
    /// </summary>
    public static (FightTimeline Timeline, bool UniversalOnly) Resolve(string dutyName)
    {
        var fight = FindFight(dutyName);
        var hand = ForDutyName(dutyName) ?? (fight is null ? null : ForFightId(fight.Id));
        var fightId = hand?.FightId ?? fight?.Id ?? Slug(dutyName);
        var contentType = FightCatalog.ContentTypeFor(fightId)
                          ?? GuessContentType(dutyName)
                          ?? "dungeon";

        // Ability-named hand pack wins.
        if (hand is not null)
            return (UniversalTimelineFactory.MergeCurated(hand), false);

        // Every catalog fight gets a dense pack (branded buckets + brief-derived cues).
        if (fight is not null)
            return (DenseTimelineFactory.FromFight(fight, contentType), false);

        // Unknown duty name — still branded, but no catalog brief hooks.
        var display = dutyName;
        return (DenseTimelineFactory.FromDutyName(display, fightId, contentType), true);
    }

    /// <summary>Dense timeline for a known fight id (PF / manual arm).</summary>
    public static FightTimeline ForFightOrDense(string fightId)
    {
        var hand = ForFightId(fightId);
        if (hand is not null)
            return UniversalTimelineFactory.MergeCurated(hand);

        var fight = FightCatalog.Find(fightId);
        var contentType = FightCatalog.ContentTypeFor(fightId) ?? "normal_raid";
        if (fight is not null)
            return DenseTimelineFactory.FromFight(fight, contentType);

        return DenseTimelineFactory.FromDutyName(fightId, fightId, contentType);
    }

    private static int ScoreDutyMatch(string dutyName, FightTimeline timeline)
    {
        var score = 0;
        if (timeline.DisplayName.Equals(dutyName, StringComparison.OrdinalIgnoreCase))
            return 10_000;

        if (timeline.DisplayName.Contains(dutyName, StringComparison.OrdinalIgnoreCase)
            || dutyName.Contains(timeline.DisplayName, StringComparison.OrdinalIgnoreCase))
            score = Math.Max(score, 500 + timeline.DisplayName.Length);

        foreach (var hint in timeline.DutyNameHints)
        {
            if (dutyName.Equals(hint, StringComparison.OrdinalIgnoreCase))
                score = Math.Max(score, 2_000 + hint.Length);
            else if (dutyName.Contains(hint, StringComparison.OrdinalIgnoreCase))
                score = Math.Max(score, 800 + hint.Length);
            else if (hint.Contains(dutyName, StringComparison.OrdinalIgnoreCase))
                score = Math.Max(score, 200 + dutyName.Length);
        }

        if (score <= 0)
            return 0;

        var dutyEx = dutyName.Contains("Extreme", StringComparison.OrdinalIgnoreCase)
                     || dutyName.Contains("Minstrel", StringComparison.OrdinalIgnoreCase);
        var dutySav = dutyName.Contains("Savage", StringComparison.OrdinalIgnoreCase);
        var dutyHighEnd = dutyEx || dutySav;
        var packType = FightCatalog.ContentTypeFor(timeline.FightId);

        if (dutySav && packType == "savage")
            score += 500;
        else if (dutyEx && packType == "extreme")
            score += 500;
        else if (dutyHighEnd && packType is "extreme" or "savage")
            score += 200;
        else if (!dutyHighEnd && packType is "extreme" or "savage")
            score -= 600; // don't arm EX/Savage pack on Normal duties
        else if (!dutyHighEnd && packType is "trial" or "normal_raid")
            score += 200;

        return score;
    }

    private static FightOption? FindFight(string dutyName)
    {
        var all = FightCatalog.ContentTypes.SelectMany(FightCatalog.ForContent)
            .Where(f => !f.Id.EndsWith("-any", StringComparison.OrdinalIgnoreCase));

        return all.FirstOrDefault(f => f.DisplayName.Equals(dutyName, StringComparison.OrdinalIgnoreCase))
               ?? all.Where(f => f.DisplayName.Contains(dutyName, StringComparison.OrdinalIgnoreCase)
                                 || dutyName.Contains(Strip(f.DisplayName), StringComparison.OrdinalIgnoreCase))
                   .OrderBy(f => f.DisplayName.Length)
                   .FirstOrDefault();
    }

    private static string? GuessContentType(string dutyName)
    {
        var n = dutyName.ToLowerInvariant();
        if (n.Contains("savage")) return "savage";
        if (n.Contains("ultimate") || n.Contains("unending") || n.Contains("protocol") || n.Contains("futures rewritten") || n.Contains("dancing mad"))
            return "ultimate";
        if (n.Contains("extreme") || n.Contains("minstrel")) return "extreme";
        if (n.Contains("alliance") || n.Contains("jeuno") || n.Contains("labyrinth") || n.Contains("syrcus"))
            return "alliance";
        if (n.Contains("raid") || n.Contains("arcadion") || n.Contains("alexander") || n.Contains("omega") || n.Contains("eden") || n.Contains("pand") || n.Contains("light-heavyweight") || n.Contains("cruiserweight") || n.Contains("heavyweight"))
            return "normal_raid";
        if (n.Contains("trial") || n.Contains("howling") || n.Contains("navel") || n.Contains("embers") || n.Contains("everkeep") || n.Contains("worqor") || n.Contains("interphos"))
            return "trial";
        return "dungeon";
    }

    private static string Strip(string display)
    {
        var cut = display.IndexOf(" — ", StringComparison.Ordinal);
        return cut > 0 ? display[..cut].Trim() : display;
    }

    private static string Slug(string name)
    {
        var chars = name.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--", StringComparison.Ordinal))
            slug = slug.Replace("--", "-", StringComparison.Ordinal);
        return string.IsNullOrWhiteSpace(slug) ? "duty" : slug.Trim('-');
    }
}
