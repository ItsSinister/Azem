namespace Azem.Timeline;

/// <summary>Remaining Dawntrail Normal/EX hand packs beyond the first authored set.</summary>
internal static class DawntrailExtraPacks
{
    public static readonly FightTimeline[] All =
    [
        // ── Story trials (Normal) ────────────────────────────────────────────
        new()
        {
            FightId = "zoraal-ja-normal",
            DisplayName = "Everkeep — Zoraal Ja",
            DutyNameHints = ["Everkeep"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("zja-n-rw", "Actualize", CueKind.Raidwide,
                    ["Actualize", "Dawn of an Age"], [CastCategory.Raidwide], 6000,
                    "You lived Actualize / Dawn raidwides.",
                    "Next try (Everkeep): top for Actualize; Dawn shrinks space — watch edges."),
                TimelineCatalog.Cue("zja-n-half", "Half Full / Forward-Backward", CueKind.Survive,
                    ["Half Full", "Forward Half", "Backward Half"], [CastCategory.Cleave], 7500,
                    "You lived glowing-sword half-rooms.",
                    "Next try (Everkeep): glowing sword side dies; re-check facing on Forward Half."),
                TimelineCatalog.Cue("zja-n-divide", "Multidirectional Divide", CueKind.Survive,
                    ["Multidirectional Divide"], [CastCategory.Floor], 7000,
                    "You found safe space in Divide.",
                    "Next try (Everkeep): read the full cross before committing."),
                TimelineCatalog.Cue("zja-n-swords", "Vollok / Forged Track", CueKind.Survive,
                    ["Vollok", "Sync", "Forged Track", "Chasm of Vollok"], [CastCategory.Floor], 8500,
                    "You survived sword-tile windows.",
                    "Next try (Everkeep): plan tiles before swords copy/track across.")
            ]
        },
        new()
        {
            FightId = "queen-eternal-normal",
            DisplayName = "The Interphos — Queen Eternal",
            DutyNameHints = ["The Interphos", "Interphos"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("qe-n-rw", "Aethertithe / Royal Domain", CueKind.Raidwide,
                    ["Aethertithe", "Royal Domain", "World Shatter", "Virtual Shift"], [CastCategory.Raidwide], 6000,
                    "You lived Interphos raidwide / stage shifts.",
                    "Next try (Interphos): top through Aethertithe; reorient after Virtual Shift."),
                TimelineCatalog.Cue("qe-n-force", "Legitimate Force", CueKind.Survive,
                    ["Legitimate Force"], [CastCategory.Cleave], 7000,
                    "You lived Legitimate Force half-rooms.",
                    "Next try (Interphos): one half then the other — don’t freeze after the first."),
                TimelineCatalog.Cue("qe-n-tb", "Prosecution of War", CueKind.Survive,
                    ["Prosecution of War"], [CastCategory.Tankbuster], 6000,
                    "You survived Prosecution of War.",
                    "Next try (Interphos): double TB with vul — swap or invuln."),
                TimelineCatalog.Cue("qe-n-laws", "Laws / Authority", CueKind.Survive,
                    ["Laws of Wind", "Laws of Earth", "Laws of Ice", "Absolute Authority", "Coronation"],
                    [CastCategory.Tower, CastCategory.Floor, CastCategory.Knockback, CastCategory.Spread], 9000,
                    "You resolved a Laws / Authority window.",
                    "Next try (Interphos): soaks and personal cues first — Authority is a heal check.")
            ]
        },
        new()
        {
            FightId = "zelenia-normal",
            DisplayName = "Recollection — Zelenia",
            DutyNameHints = ["Recollection"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("zel-n-rw", "Thorned Catharsis / Quietus", CueKind.Raidwide,
                    ["Thorned Catharsis", "Perfumed Quietus"], [CastCategory.Raidwide], 6000,
                    "You lived Catharsis / Quietus raidwides.",
                    "Next try (Zelenia): top for Catharsis; Quietus scales with leftover adds — kill roses."),
                TimelineCatalog.Cue("zel-n-shock", "Shock / Escelons' Fall", CueKind.Survive,
                    ["Shock", "Escelons' Fall", "Escelon’s Fall"], [CastCategory.Spread, CastCategory.Floor, CastCategory.Cleave], 8500,
                    "You resolved Shock / Escelon baits.",
                    "Next try (Zelenia): supports vs DPS get opposite Shock shapes; diamonds = close or far baits."),
                TimelineCatalog.Cue("zel-n-holy", "Alexandrian Holy / Stock Break", CueKind.Survive,
                    ["Alexandrian Holy", "Stock Break", "Specter of the Lost"],
                    [CastCategory.Tower, CastCategory.Stack, CastCategory.Tether], 8000,
                    "You soaked Holy and resolved Stock/Specter.",
                    "Next try (Zelenia): Holy towers apply lightning vul briefly; tanks take Specter tethers.")
            ]
        },
        new()
        {
            FightId = "zelenia-ex",
            DisplayName = "Recollection (Extreme) — Zelenia",
            DutyNameHints = ["Recollection (Extreme)", "The Minstrel's Ballad: Recollection"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("zel-ex-rw", "Thorned Catharsis / Quietus", CueKind.Raidwide,
                    ["Thorned Catharsis", "Perfumed Quietus", "Valorous Ascension"], [CastCategory.Raidwide], 6500,
                    "You lived Zelenia EX raidwide / Quietus checks.",
                    "Next try (Zelenia EX): burn Roseblood Drops before Quietus — gauge damage hurts."),
                TimelineCatalog.Cue("zel-ex-shock", "Shock / Escelons' Fall", CueKind.Survive,
                    ["Shock", "Escelons' Fall", "Thunder Slash", "Alexandrian Thunder II", "Alexandrian Thunder III", "Alexandrian Thunder IV"],
                    [CastCategory.Spread, CastCategory.Cleave, CastCategory.Floor], 9000,
                    "You lived Shock / Thunder bloom windows.",
                    "Next try (Zelenia EX): role Shock shapes; Escelon diamonds = close/far; don’t pop rose tiles wrong."),
                TimelineCatalog.Cue("zel-ex-bloom", "Roseblood Bloom / Emblazon", CueKind.Survive,
                    ["Roseblood Bloom", "Bud of Valor", "Emblazon", "Encircling Thorns", "Holy Hazard", "Alexandrian Banish II", "Power Break"],
                    [CastCategory.Floor, CastCategory.Tower, CastCategory.Stack, CastCategory.Spread], 10000,
                    "You survived Bloom tile / Emblazon windows.",
                    "Next try (Zelenia EX): rose tiles amplify hits; Emblazon marks tiles under you — drop safe."),
                TimelineCatalog.Cue("zel-ex-adds", "Blessed Barricade / Spearpoint", CueKind.Survive,
                    ["Blessed Barricade", "Spearpoint Push", "Specter of the Lost", "Stock Break", "Alexandrian Holy"],
                    [CastCategory.Tower, CastCategory.Cleave, CastCategory.Tether, CastCategory.Stack], 9500,
                    "You soaked Barricade towers and Spearpoint cleaves.",
                    "Next try (Zelenia EX): 3 per multi-tower; Shade Spearpoint half-room follows the sword hand.")
            ]
        },
        new()
        {
            FightId = "necron-normal",
            DisplayName = "The Ageless Necropolis — Necron",
            DutyNameHints = ["The Ageless Necropolis", "Ageless Necropolis", "Necron"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("nec-n-rw", "Necron raidwide", CueKind.Raidwide,
                    ["Blue Shockwave", "Memento Mori", "Cold Grip"], [CastCategory.Raidwide], 6000,
                    "You lived Necron raidwide pressure.",
                    "Next try (Necron): top for big party hits, then feet on floor cues."),
                TimelineCatalog.Cue("nec-n-floor", "Floor / adds", CueKind.Survive,
                    ["Soulshatter", "Gravestone", "Darkness Comes"], [CastCategory.Floor, CastCategory.Dangerous], 8000,
                    "You survived Necron floor/add windows.",
                    "Next try (Necron): leave glowing ground; help adds when called."),
                TimelineCatalog.Cue("nec-n-spread", "Markers", CueKind.Survive,
                    ["Spread", "Stack", "Fear Itself"], [CastCategory.Spread, CastCategory.Stack], 7500,
                    "You resolved Necron marker windows.",
                    "Next try (Necron): personal markers first — then regroup.")
            ]
        },
        new()
        {
            FightId = "necron-ex",
            DisplayName = "Necron's Embrace (Extreme) — Necron",
            DutyNameHints = ["Necron's Embrace", "Necron’s Embrace", "The Minstrel's Ballad: Necron"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("nec-ex-rw", "Embrace raidwide", CueKind.Raidwide,
                    ["Blue Shockwave", "Memento Mori", "Cold Grip", "Grand Cross"], [CastCategory.Raidwide], 6500,
                    "You lived Necron EX raidwides.",
                    "Next try (Necron EX): mit early — Extreme party hits are less forgiving."),
                TimelineCatalog.Cue("nec-ex-floor", "Arena / adds", CueKind.Survive,
                    ["Soulshatter", "Gravestone", "Darkness Comes", "Inevitable End"], [CastCategory.Floor, CastCategory.Dangerous], 8500,
                    "You lived Necron EX arena pressure.",
                    "Next try (Necron EX): preposition on floor telegraphs; adds before gauge pain."),
                TimelineCatalog.Cue("nec-ex-mark", "Personal responsibility", CueKind.Survive,
                    ["Fear Itself", "Mass Fear", "Circle of Impurity"], [CastCategory.Spread, CastCategory.Stack, CastCategory.Floor], 8000,
                    "You resolved Necron EX personal windows.",
                    "Next try (Necron EX): empty space on spreads — Extreme overlap kills.")
            ]
        },
        new()
        {
            FightId = "arkveld-normal",
            DisplayName = "The Windward Wilds — Guardian Arkveld",
            DutyNameHints = ["The Windward Wilds", "Windward Wilds", "Guardian Arkveld", "Arkveld"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("ark-n-rw", "Roar / Forged Fury", CueKind.Raidwide,
                    ["Roar", "Forged Fury"], [CastCategory.Raidwide], 5500,
                    "You lived Arkveld roar pressure.",
                    "Next try (Arkveld): top for Roar / Fury, then chainblade feet."),
                TimelineCatalog.Cue("ark-n-blade", "Chainblade / Rush", CueKind.Survive,
                    ["Chainblade Blow", "Chainblade Charge", "Rush", "Wyvern Ouroblade", "Steeltail Thrust"],
                    [CastCategory.Cleave, CastCategory.Floor], 8000,
                    "You dodged chainblade / rush lines.",
                    "Next try (Arkveld): leave charge lines early; Ouroblade sweeps need a commit."),
                TimelineCatalog.Cue("ark-n-spark", "Dragonspark / White Flash", CueKind.Survive,
                    ["Dragonspark", "White Flash", "Wild Energy", "Wyvern's Siegeflight", "Wyvern’s Siegeflight"],
                    [CastCategory.Spread, CastCategory.Floor, CastCategory.Dangerous], 8500,
                    "You survived spark / flight windows.",
                    "Next try (Arkveld): sparks and flashes are move-now cues — don’t greed.")
            ]
        },
        new()
        {
            FightId = "arkveld-ex",
            DisplayName = "The Windward Wilds (Extreme) — Guardian Arkveld",
            DutyNameHints = ["The Windward Wilds (Extreme)", "The Minstrel's Ballad: Windward Wilds"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("ark-ex-rw", "Roar / Forged Fury", CueKind.Raidwide,
                    ["Roar", "Forged Fury", "Wrathful Rattle"], [CastCategory.Raidwide], 6000,
                    "You lived Arkveld EX raidwides.",
                    "Next try (Arkveld EX): mit into Roar/Fury — Extreme hitboxes punish late heals."),
                TimelineCatalog.Cue("ark-ex-blade", "Chainblade / Chase", CueKind.Survive,
                    ["Chainblade Blow", "Chainblade Charge", "Rush", "Clamorous Chase", "Wyvern Ouroblade", "Steeltail Thrust"],
                    [CastCategory.Cleave, CastCategory.Floor], 9000,
                    "You lived chainblade / Chase windows.",
                    "Next try (Arkveld EX): Chase + charges stack — preposition, then commit."),
                TimelineCatalog.Cue("ark-ex-weal", "Wyvern's Weal / towers", CueKind.Survive,
                    ["Wyvern's Weal", "Wyvern’s Weal", "Wyvern's Vengeance", "Wyvern’s Vengeance", "Wild Energy", "Dragonspark", "White Flash"],
                    [CastCategory.Tower, CastCategory.Spread, CastCategory.Floor], 9000,
                    "You soaked Weal/Vengeance pressure.",
                    "Next try (Arkveld EX): towers on time; sparks to empty space.")
            ]
        },
        new()
        {
            FightId = "doomtrain-normal",
            DisplayName = "Hell on Rails — Doomtrain",
            DutyNameHints = ["Hell on Rails", "Doomtrain"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("doom-n-rw", "Lightning Burst / Plasma", CueKind.Raidwide,
                    ["Lightning Burst", "Hyperexplosive Plasma", "Hyperconductive Plasma", "Unmitigated Explosion"],
                    [CastCategory.Raidwide], 6500,
                    "You lived Doomtrain raidwide / plasma hits.",
                    "Next try (Doomtrain): top for Burst/Plasma — explosions punish low HP."),
                TimelineCatalog.Cue("doom-n-rail", "Runaway / Third Rail", CueKind.Survive,
                    ["Runaway Train", "Third Rail", "Derailment Siege", "Turret Crossing", "Plummet"],
                    [CastCategory.Floor, CastCategory.Cleave], 8500,
                    "You left rail / crossing telegraphs.",
                    "Next try (Doomtrain): rails and crossings are hard lines — step off early."),
                TimelineCatalog.Cue("doom-n-pipe", "Dead Man's Express / pipes", CueKind.Survive,
                    ["Dead Man's Express", "Dead Man’s Express", "Dead Man's Blastpipe", "Dead Man’s Blastpipe", "Dead Man's Windpipe", "Dead Man’s Windpipe", "Thunderous Breath", "Hail of Thunder", "Shockwave"],
                    [CastCategory.Knockback, CastCategory.Floor, CastCategory.Spread], 9000,
                    "You survived Express / pipe windows.",
                    "Next try (Doomtrain): Express and pipes need preposition; Thunder hail = keep moving.")
            ]
        },
        new()
        {
            FightId = "doomtrain-ex",
            DisplayName = "Hell on Rails (Extreme) — Doomtrain",
            DutyNameHints = ["Hell on Rails (Extreme)", "The Minstrel's Ballad: Hell on Rails"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("doom-ex-rw", "Lightning Burst / Plasma", CueKind.Raidwide,
                    ["Lightning Burst", "Hyperexplosive Plasma", "Hyperconductive Plasma", "Unmitigated Explosion", "Dead Man's Overdraught", "Dead Man’s Overdraught"],
                    [CastCategory.Raidwide], 7000,
                    "You lived Doomtrain EX plasma checks.",
                    "Next try (Doomtrain EX): Overdraught / Plasma are heal walls — mit early."),
                TimelineCatalog.Cue("doom-ex-rail", "Runaway / Derailment", CueKind.Survive,
                    ["Runaway Train", "Third Rail", "Derailment Siege", "Turret Crossing", "Plummet", "Psychokinesis"],
                    [CastCategory.Floor, CastCategory.Cleave, CastCategory.Dangerous], 9000,
                    "You lived Extreme rail density.",
                    "Next try (Doomtrain EX): more rails overlap — commit earlier than Normal."),
                TimelineCatalog.Cue("doom-ex-pipe", "Dead Man's suite", CueKind.Survive,
                    ["Dead Man's Express", "Dead Man’s Express", "Dead Man's Blastpipe", "Dead Man’s Blastpipe", "Dead Man's Windpipe", "Dead Man’s Windpipe", "Thunderous Breath", "Hail of Thunder", "Shockwave"],
                    [CastCategory.Knockback, CastCategory.Floor, CastCategory.Spread], 9500,
                    "You resolved Extreme Express/pipe pressure.",
                    "Next try (Doomtrain EX): knock resist ready; hail + pipes = feet before GCDs.")
            ]
        },
        new()
        {
            FightId = "enuo-normal",
            DisplayName = "The Unmaking — Enuo",
            DutyNameHints = ["The Unmaking", "Enuo"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("enuo-n-rw", "Naught Wakes / Almagest", CueKind.Raidwide,
                    ["Naught Wakes", "Almagest", "All for Naught"], [CastCategory.Raidwide], 6000,
                    "You lived Enuo raidwide / phase doors.",
                    "Next try (Enuo): top for Wakes/Almagest; All for Naught starts adds."),
                TimelineCatalog.Cue("enuo-n-void", "Gaze / Vacuum", CueKind.Survive,
                    ["Gaze of the Void", "Vacuum", "Naught Grows", "Voidal Turbulence"],
                    [CastCategory.Cleave, CastCategory.Floor], 8500,
                    "You rotated Gaze and cleared Vacuum orbs.",
                    "Next try (Enuo): Gaze cones fire in order — rotate; Vacuum lines then orb pops."),
                TimelineCatalog.Cue("enuo-n-dim", "Dimension Zero / Lightless", CueKind.Survive,
                    ["Dimension Zero", "Lightless World", "Naught Hunts"], [CastCategory.Floor, CastCategory.Dangerous], 8000,
                    "You survived Dimension / Lightless windows.",
                    "Next try (Enuo): void portals change origins — read tethers before you plant.")
            ]
        },
        new()
        {
            FightId = "enuo-ex",
            DisplayName = "The Unmaking (Extreme) — Enuo",
            DutyNameHints = ["The Unmaking (Extreme)", "The Minstrel's Ballad: The Unmaking"],
            TrackAllDangerousCasts = true,
            Cues =
            [
                TimelineCatalog.Cue("enuo-ex-rw", "Naught Wakes / Almagest", CueKind.Raidwide,
                    ["Naught Wakes", "Almagest", "All for Naught"], [CastCategory.Raidwide], 6500,
                    "You lived Enuo EX raidwide / add-door pressure.",
                    "Next try (Enuo EX): Unbecoming DoT during adds — kill shadows before Power of the Void."),
                TimelineCatalog.Cue("enuo-ex-void", "Gaze / Vacuum / Grows", CueKind.Survive,
                    ["Gaze of the Void", "Vacuum", "Naught Grows", "Voidal Turbulence"],
                    [CastCategory.Cleave, CastCategory.Floor, CastCategory.Tower], 9000,
                    "You lived Extreme voidgate windows.",
                    "Next try (Enuo EX): Grows tethers portals — read direction; towers in Turbulence on time."),
                TimelineCatalog.Cue("enuo-ex-dim", "Dimension Zero / Hunts", CueKind.Survive,
                    ["Dimension Zero", "Lightless World", "Naught Hunts"], [CastCategory.Floor, CastCategory.Dangerous, CastCategory.Spread], 8500,
                    "You survived Extreme Dimension pressure.",
                    "Next try (Enuo EX): more vacuums in P2 — leave orbs, then personal cues.")
            ]
        }
    ];
}
