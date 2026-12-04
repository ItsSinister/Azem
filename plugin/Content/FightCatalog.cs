using System;
using System.Collections.Generic;
using System.Linq;

namespace Azem.Content;

public sealed record FightOption(string Id, string DisplayName);

public static class FightCatalog
{
    public static readonly string[] ContentTypes =
        ["dungeon", "trial", "alliance", "normal_raid", "extreme", "savage", "ultimate"];

    public static readonly string[] ContentLabels =
        ["Dungeon", "Trial", "Alliance Raid", "Normal Raid", "Extreme", "Savage", "Ultimate"];

    public static IReadOnlyList<FightOption> ForContent(string contentType) => contentType switch
    {
        "dungeon" => Dungeons,
        "trial" => Trials,
        "alliance" => Alliance,
        "normal_raid" => NormalRaids,
        "extreme" => Extremes,
        "savage" => Savage,
        "ultimate" => Ultimates,
        _ => []
    };

    public static string? ContentTypeFor(string fightId)
    {
        foreach (var type in ContentTypes)
        {
            if (ForContent(type).Any(f => f.Id.Equals(fightId, StringComparison.OrdinalIgnoreCase)))
                return type;
        }

        return null;
    }

    public static FightOption? Find(string fightId)
    {
        foreach (var type in ContentTypes)
        {
            var match = ForContent(type).FirstOrDefault(f => f.Id.Equals(fightId, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                return match;
        }

        return null;
    }

    public static int CountAll() => ContentTypes.Sum(t => ForContent(t).Count);

    public static readonly FightOption[] Dungeons =
    [
        new("dungeon-any", "Any Dungeon / Roulette"),

        // ARR
        new("sastasha", "Sastasha"),
        new("tam-tara", "The Tam-Tara Deepcroft"),
        new("copperbell", "Copperbell Mines"),
        new("halatali", "Halatali"),
        new("thousand-maws", "The Thousand Maws of Toto-Rak"),
        new("haukke", "Haukke Manor"),
        new("brayflox", "Brayflox's Longstop"),
        new("sunken-temple", "The Sunken Temple of Qarn"),
        new("cutters-cry", "Cutter's Cry"),
        new("stone-vigil", "The Stone Vigil"),
        new("dzemael", "Dzemael Darkhold"),
        new("aurum-vale", "The Aurum Vale"),
        new("copperbell-hard", "Copperbell Mines (Hard)"),
        new("haukke-hard", "Haukke Manor (Hard)"),
        new("pharos-sirius", "Pharos Sirius"),
        new("halatali-hard", "Halatali (Hard)"),
        new("brayflox-hard", "Brayflox's Longstop (Hard)"),
        new("tam-tara-hard", "The Tam-Tara Deepcroft (Hard)"),
        new("stone-vigil-hard", "The Stone Vigil (Hard)"),
        new("snowcloak", "Snowcloak"),
        new("sastasha-hard", "Sastasha (Hard)"),
        new("qarn-hard", "The Sunken Temple of Qarn (Hard)"),
        new("keeper-of-the-lake", "The Keeper of the Lake"),
        new("wanderers-palace", "The Wanderer's Palace"),
        new("amdapor-keep", "Amdapor Keep"),
        new("wanderers-palace-hard", "The Wanderer's Palace (Hard)"),
        new("amdapor-keep-hard", "Amdapor Keep (Hard)"),

        // Heavensward
        new("aetherochemical", "The Aetherochemical Research Facility"),
        new("neverreap", "Neverreap"),
        new("fractal-continuum", "The Fractal Continuum"),
        new("saint-mocianne", "Saint Mocianne's Arboretum"),
        new("the-great-gubal-library", "The Great Gubal Library"),
        new("sohm-al", "Sohm Al"),
        new("the-aery", "The Aery"),
        new("the-vault", "The Vault"),
        new("the-antitower", "The Antitower"),
        new("sohm-al-hard", "Sohm Al (Hard)"),
        new("gubal-hard", "The Great Gubal Library (Hard)"),
        new("xelphatol", "Xelphatol"),
        new("baelsars-wall", "Baelsar's Wall"),

        // Stormblood
        new("sirensong", "The Sirensong Sea"),
        new("shisui", "Shisui of the Violet Tides"),
        new("bardams", "Bardam's Mettle"),
        new("doma-castle", "Doma Castle"),
        new("castrum-abania", "Castrum Abania"),
        new("ala-mhigo", "Ala Mhigo"),
        new("kugane-castle", "Kugane Castle"),
        new("temple-of-the-fist", "The Temple of the Fist"),
        new("drowned-city", "The Drowned City of Skalla"),
        new("hells-lid", "Hells' Lid"),
        new("fractal-continuum-hard", "The Fractal Continuum (Hard)"),
        new("swallow-s-compass", "The Swallow's Compass"),
        new("saint-mocianne-hard", "Saint Mocianne's Arboretum (Hard)"),
        new("the-burn", "The Burn"),
        new("ghimlyt-dark", "The Ghimlyt Dark"),

        // Shadowbringers
        new("holminster", "Holminster Switch"),
        new("dohn-mheg", "Dohn Mheg"),
        new("the-qitana-ravel", "The Qitana Ravel"),
        new("malikahs-well", "Malikah's Well"),
        new("mt-gulg", "Mt. Gulg"),
        new("akadaemia-anyder", "Akadaemia Anyder"),
        new("the-twinning", "The Twinning"),
        new("amaurot", "Amaurot"),
        new("the-grand-cosmos", "The Grand Cosmos"),
        new("anamnese", "Anamnesis Anyder"),
        new("the-heroes-gauntlet", "The Heroes' Gauntlet"),
        new("matoyas-relict", "Matoya's Relict"),
        new("paglthan", "Paglth'an"),

        // Endwalker
        new("the-tower-of-zot", "The Tower of Zot"),
        new("the-tower-of-babil", "The Tower of Babil"),
        new("vanaspati", "Vanaspati"),
        new("ktisis-hyperboreia", "Ktisis Hyperboreia"),
        new("the-aitiascope", "The Aitiascope"),
        new("the-dead-ends", "The Dead Ends"),
        new("smileton", "Smileton"),
        new("the-stigma-dreamscape", "The Stigma Dreamscape"),
        new("alzadaals-legacy", "Alzadaal's Legacy"),
        new("the-fell-court-of-troia", "The Fell Court of Troia"),
        new("lapis-manalis", "Lapis Manalis"),
        new("the-lunar-subterrane", "The Lunar Subterrane"),

        // Dawntrail
        new("ihuykatumu", "Ihuykatumu"),
        new("worqor-zormor", "Worqor Zormor"),
        new("the-skydeep-cenote", "The Skydeep Cenote"),
        new("vanguard", "Vanguard"),
        new("origenics", "Origenics"),
        new("alexandria", "Alexandria"),
        new("tender-valley", "Tender Valley"),
        new("the-underkeep", "The Underkeep"),
        new("yuweyawata", "Yuweyawata Field Station"),
        new("strayborough-deadwalk", "The Strayborough Deadwalk"),
    ];

    public static readonly FightOption[] Trials =
    [
        new("trial-any", "Any Trial / Roulette"),

        // ARR
        new("ifrit-normal", "The Bowl of Embers — Ifrit"),
        new("titan-normal", "The Navel — Titan"),
        new("garuda-normal", "The Howling Eye — Garuda"),
        new("leviathan-normal", "The Whorleater — Leviathan"),
        new("ramuh-normal", "The Striking Tree — Ramuh"),
        new("shiva-normal", "Akh Afah Amphitheatre — Shiva"),
        new("ultima-weapon", "The Porta Decum — Ultima Weapon"),
        new("chrysalis", "The Chrysalis — Nabriales"),
        new("steps-of-faith", "The Steps of Faith"),

        // Heavensward
        new("ravana-normal", "Thok ast Thok — Ravana"),
        new("bismarck-normal", "The Limitless Blue — Bismarck"),
        new("thordan-normal", "The Singularity Reactor — Thordan"),
        new("nidhogg-normal", "The Final Steps of Faith — Nidhogg"),
        new("sephirot-normal", "Containment Bay S1T7 — Sephirot"),
        new("sophia-normal", "Containment Bay P1T6 — Sophia"),
        new("zurvan-normal", "Containment Bay Z1T9 — Zurvan"),

        // Stormblood
        new("susano-normal", "The Pool of Tribute — Susano"),
        new("lakshmi-normal", "Emanation — Lakshmi"),
        new("shinryu-normal", "The Royal Menagerie — Shinryu"),
        new("byakko-normal", "The Jade Stoa — Byakko"),
        new("tsukuyomi-normal", "Castrum Fluminis — Tsukuyomi"),
        new("suzaku-normal", "Hells' Kier — Suzaku"),
        new("seiryu-normal", "The Wreath of Snakes — Seiryu"),

        // Shadowbringers
        new("titania-normal", "The Dancing Plague — Titania"),
        new("innocence-normal", "The Crown of the Immaculate — Innocence"),
        new("hades-normal", "The Dying Gasp — Hades"),
        new("ruby-weapon", "Cinder Drift — Ruby Weapon"),
        new("varis-yotsuyu", "The Seat of Sacrifice — Elidibus"),
        new("emerald-weapon-normal", "Castrum Marinum — Emerald Weapon"),
        new("diamond-weapon-normal", "The Cloud Deck — Diamond Weapon"),

        // Endwalker
        new("zodiark-normal", "The Dark Inside — Zodiark"),
        new("hydaelyn-normal", "The Mothercrystal — Hydaelyn"),
        new("endsinger-normal", "The Final Day — Endsinger"),
        new("barbariccia-normal", "Storm's Crown — Barbariccia"),
        new("rubicante-normal", "Mount Ordeals — Rubicante"),
        new("golbez-normal", "The Voidcast Dais — Golbez"),
        new("zeromus-normal", "The Abyssal Fracture — Zeromus"),

        // Dawntrail
        new("valigarmanda-normal", "Worqor Lar Dor — Valigarmanda"),
        new("zoraal-ja-normal", "Everkeep — Zoraal Ja"),
        new("queen-eternal-normal", "The Interphos — Queen Eternal"),
        new("zelenia-normal", "Recollection — Zelenia"),
        new("necron-normal", "The Ageless Necropolis — Necron"),
        new("arkveld-normal", "The Windward Wilds — Guardian Arkveld"),
        new("doomtrain-normal", "Hell on Rails — Doomtrain"),
        new("enuo-normal", "The Unmaking — Enuo"),
    ];

    public static readonly FightOption[] Alliance =
    [
        new("alliance-any", "Any Alliance Raid / Roulette"),
        new("labyrinth-of-the-ancients", "Labyrinth of the Ancients"),
        new("syrcus-tower", "Syrcus Tower"),
        new("the-world-of-darkness", "The World of Darkness"),
        new("the-void-ark", "The Void Ark"),
        new("weeping-city-of-mhach", "The Weeping City of Mhach"),
        new("dun-scaith", "Dun Scaith"),
        new("royal-city-of-rabanastre", "The Royal City of Rabanastre"),
        new("ridorana-lighthouse", "The Ridorana Lighthouse"),
        new("orbonne-monastery", "The Orbonne Monastery"),
        new("copied-factory", "The Copied Factory"),
        new("puppets-bunker", "The Puppets' Bunker"),
        new("tower-at-paradigms-breach", "The Tower at Paradigm's Breach"),
        new("aglaia", "Aglaia"),
        new("euphrosyne", "Euphrosyne"),
        new("thaleia", "Thaleia"),
        new("jeuno-the-first-walk", "Jeuno: The First Walk"),
        new("san-doria-the-second-walk", "San d'Oria: The Second Walk"),
        new("windurst-the-third-walk", "Windurst: The Third Walk"),
    ];

    public static readonly FightOption[] NormalRaids =
    [
        new("normal-any", "Any Normal Raid / Roulette"),
        new("a1n", "Alexander — A1 Normal"),
        new("a2n", "Alexander — A2 Normal"),
        new("a3n", "Alexander — A3 Normal"),
        new("a4n", "Alexander — A4 Normal"),
        new("a5n", "Alexander — A5 Normal"),
        new("a6n", "Alexander — A6 Normal"),
        new("a7n", "Alexander — A7 Normal"),
        new("a8n", "Alexander — A8 Normal"),
        new("a9n", "Alexander — A9 Normal"),
        new("a10n", "Alexander — A10 Normal"),
        new("a11n", "Alexander — A11 Normal"),
        new("a12n", "Alexander — A12 Normal"),
        new("o1n", "Omega — O1 Normal"),
        new("o2n", "Omega — O2 Normal"),
        new("o3n", "Omega — O3 Normal"),
        new("o4n", "Omega — O4 Normal"),
        new("o5n", "Omega — O5 Normal"),
        new("o6n", "Omega — O6 Normal"),
        new("o7n", "Omega — O7 Normal"),
        new("o8n", "Omega — O8 Normal"),
        new("o9n", "Omega — O9 Normal"),
        new("o10n", "Omega — O10 Normal"),
        new("o11n", "Omega — O11 Normal"),
        new("o12n", "Omega — O12 Normal"),
        new("e1n", "Eden — E1 Normal"),
        new("e2n", "Eden — E2 Normal"),
        new("e3n", "Eden — E3 Normal"),
        new("e4n", "Eden — E4 Normal"),
        new("e5n", "Eden — E5 Normal"),
        new("e6n", "Eden — E6 Normal"),
        new("e7n", "Eden — E7 Normal"),
        new("e8n", "Eden — E8 Normal"),
        new("e9n", "Eden — E9 Normal"),
        new("e10n", "Eden — E10 Normal"),
        new("e11n", "Eden — E11 Normal"),
        new("e12n", "Eden — E12 Normal"),
        new("p1n", "Pandæmonium — P1 Normal"),
        new("p2n", "Pandæmonium — P2 Normal"),
        new("p3n", "Pandæmonium — P3 Normal"),
        new("p4n", "Pandæmonium — P4 Normal"),
        new("p5n", "Pandæmonium — P5 Normal"),
        new("p6n", "Pandæmonium — P6 Normal"),
        new("p7n", "Pandæmonium — P7 Normal"),
        new("p8n", "Pandæmonium — P8 Normal"),
        new("p9n", "Pandæmonium — P9 Normal"),
        new("p10n", "Pandæmonium — P10 Normal"),
        new("p11n", "Pandæmonium — P11 Normal"),
        new("p12n", "Pandæmonium — P12 Normal"),
        new("m1n", "Arcadion Normal — Light-heavyweight M1 (Black Cat)"),
        new("m2n", "Arcadion Normal — Light-heavyweight M2 (Honey B. Lovely)"),
        new("m3n", "Arcadion Normal — Light-heavyweight M3 (Brute Bomber)"),
        new("m4n", "Arcadion Normal — Light-heavyweight M4 (Wicked Thunder)"),
        new("m5n", "Arcadion Normal — Cruiserweight M1 (Dancing Green)"),
        new("m6n", "Arcadion Normal — Cruiserweight M2 (Sugar Riot)"),
        new("m7n", "Arcadion Normal — Cruiserweight M3 (Brute Abombinator)"),
        new("m8n", "Arcadion Normal — Cruiserweight M4 (Howling Blade)"),
        new("m9n", "Arcadion Normal — Heavyweight M1 (Vamp Fatale)"),
        new("m10n", "Arcadion Normal — Heavyweight M2 (Red Hot and Deep Blue)"),
        new("m11n", "Arcadion Normal — Heavyweight M3 (The Tyrant)"),
        new("m12n", "Arcadion Normal — Heavyweight M4 (Lindwurm)"),
    ];

    public static readonly FightOption[] Extremes =
    [
        new("extreme-any", "Any Extreme"),
        new("valigarmanda-ex", "Worqor Lar Dor (Extreme) — Valigarmanda"),
        new("zoraal-ja-ex", "Everkeep (Extreme) — Zoraal Ja"),
        new("queen-eternal-ex", "Sphene's Burden (Extreme) — Queen Eternal"),
        new("zelenia-ex", "Recollection (Extreme) — Zelenia"),
        new("necron-ex", "Necron's Embrace (Extreme) — Necron"),
        new("arkveld-ex", "The Windward Wilds (Extreme) — Guardian Arkveld"),
        new("doomtrain-ex", "Hell on Rails (Extreme) — Doomtrain"),
        new("enuo-ex", "The Unmaking (Extreme) — Enuo"),
        new("zodiark-ex", "Zodiark's Fall (Extreme)"),
        new("hydaelyn-ex", "Hydaelyn's Call (Extreme)"),
        new("endsinger-ex", "Endsinger's Aria (Extreme)"),
        new("barbariccia-ex", "Storm's Crown (Extreme) — Barbariccia"),
        new("rubicante-ex", "Mount Ordeals (Extreme) — Rubicante"),
        new("golbez-ex", "The Voidcast Dais (Extreme) — Golbez"),
        new("zeromus-ex", "The Abyssal Fracture (Extreme) — Zeromus"),
        new("titania-ex", "The Dancing Plague (Extreme) — Titania"),
        new("innocence-ex", "The Crown of the Immaculate (Extreme)"),
        new("hades-ex", "Hades's Elegy (Extreme)"),
        new("warrior-of-light-ex", "The Seat of Sacrifice (Extreme)"),
        new("emerald-weapon-ex", "Castrum Marinum (Extreme) — Emerald Weapon"),
        new("diamond-weapon-ex", "The Cloud Deck (Extreme) — Diamond Weapon"),
        new("susano-ex", "The Pool of Tribute (Extreme) — Susano"),
        new("lakshmi-ex", "Emanation (Extreme) — Lakshmi"),
        new("shinryu-ex", "Shinryu's Domain (Extreme)"),
        new("byakko-ex", "The Jade Stoa (Extreme) — Byakko"),
        new("tsukuyomi-ex", "Castrum Fluminis (Extreme) — Tsukuyomi"),
        new("suzaku-ex", "Hells' Kier (Extreme) — Suzaku"),
        new("seiryu-ex", "The Wreath of Snakes (Extreme) — Seiryu"),
        new("bismarck-ex", "The Limitless Blue (Extreme) — Bismarck"),
        new("ravana-ex", "Thok ast Thok (Extreme) — Ravana"),
        new("thordan-ex", "Thordan's Reign (Extreme)"),
        new("nidhogg-ex", "Nidhogg's Rage (Extreme)"),
        new("sephirot-ex", "Containment Bay S1T7 (Extreme)"),
        new("sophia-ex", "Containment Bay P1T6 (Extreme)"),
        new("zurvan-ex", "Containment Bay Z1T9 (Extreme)"),
        new("garuda-ex", "The Howling Eye (Extreme) — Garuda"),
        new("titan-ex", "The Navel (Extreme) — Titan"),
        new("ifrit-ex", "The Bowl of Embers (Extreme) — Ifrit"),
        new("leviathan-ex", "The Whorleater (Extreme) — Leviathan"),
        new("ramuh-ex", "The Striking Tree (Extreme) — Ramuh"),
        new("shiva-ex", "Akh Afah Amphitheatre (Extreme) — Shiva"),
        new("ultima-ex", "Ultima's Bane (Extreme)"),
    ];

    public static readonly FightOption[] Savage =
    [
        new("savage-any", "Any Savage"),

        // Alexander
        new("a1s", "Alexander Savage — A1S"),
        new("a2s", "Alexander Savage — A2S"),
        new("a3s", "Alexander Savage — A3S"),
        new("a4s", "Alexander Savage — A4S"),
        new("a5s", "Alexander Savage — A5S"),
        new("a6s", "Alexander Savage — A6S"),
        new("a7s", "Alexander Savage — A7S"),
        new("a8s", "Alexander Savage — A8S"),
        new("a9s", "Alexander Savage — A9S"),
        new("a10s", "Alexander Savage — A10S"),
        new("a11s", "Alexander Savage — A11S"),
        new("a12s", "Alexander Savage — A12S"),

        // Omega
        new("o1s", "Omega Savage — O1S"),
        new("o2s", "Omega Savage — O2S"),
        new("o3s", "Omega Savage — O3S"),
        new("o4s", "Omega Savage — O4S"),
        new("o5s", "Omega Savage — O5S"),
        new("o6s", "Omega Savage — O6S"),
        new("o7s", "Omega Savage — O7S"),
        new("o8s", "Omega Savage — O8S"),
        new("o9s", "Omega Savage — O9S"),
        new("o10s", "Omega Savage — O10S"),
        new("o11s", "Omega Savage — O11S"),
        new("o12s", "Omega Savage — O12S"),

        // Eden
        new("e1s", "Eden Savage — E1S"),
        new("e2s", "Eden Savage — E2S"),
        new("e3s", "Eden Savage — E3S"),
        new("e4s", "Eden Savage — E4S"),
        new("e5s", "Eden Savage — E5S"),
        new("e6s", "Eden Savage — E6S"),
        new("e7s", "Eden Savage — E7S"),
        new("e8s", "Eden Savage — E8S"),
        new("e9s", "Eden Savage — E9S"),
        new("e10s", "Eden Savage — E10S"),
        new("e11s", "Eden Savage — E11S"),
        new("e12s", "Eden Savage — E12S"),

        // Pandæmonium
        new("p1s", "Pandæmonium Savage — P1S"),
        new("p2s", "Pandæmonium Savage — P2S"),
        new("p3s", "Pandæmonium Savage — P3S"),
        new("p4s", "Pandæmonium Savage — P4S"),
        new("p5s", "Pandæmonium Savage — P5S"),
        new("p6s", "Pandæmonium Savage — P6S"),
        new("p7s", "Pandæmonium Savage — P7S"),
        new("p8s", "Pandæmonium Savage — P8S"),
        new("p9s", "Pandæmonium Savage — P9S"),
        new("p10s", "Pandæmonium Savage — P10S"),
        new("p11s", "Pandæmonium Savage — P11S"),
        new("p12s", "Pandæmonium Savage — P12S"),

        // Arcadion
        new("m1s", "Arcadion Savage — Light-heavyweight M1S (Black Cat)"),
        new("m2s", "Arcadion Savage — Light-heavyweight M2S (Honey B. Lovely)"),
        new("m3s", "Arcadion Savage — Light-heavyweight M3S (Brute Bomber)"),
        new("m4s", "Arcadion Savage — Light-heavyweight M4S (Wicked Thunder)"),
        new("m5s", "Arcadion Savage — Cruiserweight M1S (Dancing Green)"),
        new("m6s", "Arcadion Savage — Cruiserweight M2S (Sugar Riot)"),
        new("m7s", "Arcadion Savage — Cruiserweight M3S (Brute Abombinator)"),
        new("m8s", "Arcadion Savage — Cruiserweight M4S (Howling Blade)"),
        new("m9s", "Arcadion Savage — Heavyweight M1S (Vamp Fatale)"),
        new("m10s", "Arcadion Savage — Heavyweight M2S (Red Hot and Deep Blue)"),
        new("m11s", "Arcadion Savage — Heavyweight M3S (The Tyrant)"),
        new("m12s", "Arcadion Savage — Heavyweight M4S (Lindwurm)"),
    ];

    public static readonly FightOption[] Ultimates =
    [
        new("ultimate-any", "Any Ultimate"),
        new("ucob", "The Unending Coil of Bahamut (Ultimate) — UCoB"),
        new("uwu", "The Weapon's Refrain (Ultimate) — UWU"),
        new("tea", "The Epic of Alexander (Ultimate) — TEA"),
        new("dsr", "Dragonsong's Reprise (Ultimate) — DSR"),
        new("top", "The Omega Protocol (Ultimate) — TOP"),
        new("fru", "Futures Rewritten (Ultimate) — FRU"),
        new("dancing-mad", "Dancing Mad (Ultimate)"),
    ];
}
