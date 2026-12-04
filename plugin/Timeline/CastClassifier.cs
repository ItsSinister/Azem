using System;

namespace Azem.Timeline;

public enum CastCategory
{
    None,
    Cleave,
    Spread,
    Stack,
    Tankbuster,
    Raidwide,
    Floor,
    Knockback,
    Tower,
    Tether,
    Dangerous // long/unknown boss cast — still track survival
}

public static class CastClassifier
{
    public static CastCategory Classify(string actionName, float totalCastTimeSeconds)
    {
        if (string.IsNullOrWhiteSpace(actionName))
            return totalCastTimeSeconds >= 1.5f ? CastCategory.Dangerous : CastCategory.None;

        var n = actionName.ToLowerInvariant();

        if (Contains(n, "tank buster", "tankbuster", "buster", "homicide", "cruelty", "shadow of death"))
            return CastCategory.Tankbuster;

        if (Contains(n, "stack", "share", "sacrum", "collective", "united", "fusion", "heap"))
            return CastCategory.Stack;

        if (Contains(n, "spread", "proximity", "flare", "enumeration", "sos", "scatter"))
            return CastCategory.Spread;

        if (Contains(n, "cleave", "swipe", "slash", "cone", "paw", "front", "sideling", "sidewise", "leftward", "rightward"))
            return CastCategory.Cleave;

        if (Contains(n, "knockback", "knock back", "updraft", "gale", "tempest", "launch", "blowback"))
            return CastCategory.Knockback;

        if (Contains(n, "tower", "soak", "geyser", "pillars", "orb"))
            return CastCategory.Tower;

        if (Contains(n, "tether", "chain", "shackle", "fetter", "bind"))
            return CastCategory.Tether;

        if (Contains(n, "raidwide", "aoe", "blast", "burst", "eruption", "quake", "roar", "cry", "scream", "nova", "catastrophe", "disaster", "ruin", "ultimate"))
            return CastCategory.Raidwide;

        if (Contains(n, "fire", "flame", "ice", "blizzard", "thunder", "lightning", "earth", "stone", "poison", "miasma", "dark", "void", "meteor", "comet", "laser", "beam", "ray"))
            return CastCategory.Floor;

        // Untyped but telegraphed cast — still coaching-relevant.
        if (totalCastTimeSeconds >= 1.8f)
            return CastCategory.Dangerous;

        if (totalCastTimeSeconds >= 1.2f)
            return CastCategory.Dangerous;

        return CastCategory.None;
    }

    public static string DisplayName(CastCategory category) => category switch
    {
        CastCategory.Cleave => "Cleave / safe side",
        CastCategory.Spread => "Spread / personal",
        CastCategory.Stack => "Stack / share",
        CastCategory.Tankbuster => "Tankbuster",
        CastCategory.Raidwide => "Raidwide",
        CastCategory.Floor => "Floor / arena hazard",
        CastCategory.Knockback => "Knockback",
        CastCategory.Tower => "Tower / soak",
        CastCategory.Tether => "Tether",
        CastCategory.Dangerous => "Dangerous cast",
        _ => "Cue"
    };

    public static string SurvivedTip(CastCategory category, string actionName) => category switch
    {
        CastCategory.Cleave => $"You lived through {actionName} — safe-side feet held.",
        CastCategory.Spread => $"You survived {actionName} — personal space was honest.",
        CastCategory.Stack => $"You lived {actionName} — you were there for the share.",
        CastCategory.Tankbuster => $"You were up through {actionName} (tankbuster window).",
        CastCategory.Raidwide => $"You lived {actionName} — raidwide window cleared.",
        CastCategory.Floor => $"You survived {actionName} — left the danger in time.",
        CastCategory.Knockback => $"You lived {actionName} — knockback aim/spot worked.",
        CastCategory.Tower => $"You were alive through {actionName} — soak/tower window ok.",
        CastCategory.Tether => $"You lived {actionName} — tether answer held.",
        _ => $"You survived {actionName}."
    };

    public static string WatchTip(CastCategory category, string actionName) => category switch
    {
        CastCategory.Cleave => $"Next try: {actionName} — commit to the safe side early; don’t greed the GCD.",
        CastCategory.Spread => $"Next try: {actionName} — take personal markers to empty space, then regroup.",
        CastCategory.Stack => $"Next try: {actionName} — be on the stack on time.",
        CastCategory.Tankbuster => $"Next try: {actionName} — tanks mit on telegraph; others stay out of frontals.",
        CastCategory.Raidwide => $"Next try: {actionName} — mit/heal into it, but keep feet ready for follow-ups.",
        CastCategory.Floor => $"Next try: {actionName} — leave glowing ground as soon as you recognize it.",
        CastCategory.Knockback => $"Next try: {actionName} — preposition so the knockback lands safe.",
        CastCategory.Tower => $"Next try: {actionName} — towers/soaks on time beat uptime.",
        CastCategory.Tether => $"Next try: {actionName} — know stretch/stack/swap before the pull.",
        _ => $"Next try: watch {actionName} — you died in that cast window."
    };

    private static bool Contains(string hay, params string[] needles)
    {
        foreach (var n in needles)
        {
            if (hay.Contains(n, StringComparison.Ordinal))
                return true;
        }

        return false;
    }
}
