using System;
using System.IO;

namespace Azem.Timeline;

public static class VfxClassifier
{
    public static bool LooksLikeTelegraph(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return false;

        var p = path.Replace('\\', '/').ToLowerInvariant();

        // Common FFXIV omen / lockon / channel telegraph path fragments.
        return Contains(p,
            "/omen/",
            "_omen",
            "omen_",
            "lockon",
            "lock_on",
            "chn_",
            "channel",
            "gl_cast",
            "cast_om",
            "s1f_omen",
            "s2f_omen",
            "s2x_omen",
            "m0063",
            "telegraph",
            "areamarker",
            "aoe_");
    }

    public static CastCategory Classify(string path)
    {
        var p = path.Replace('\\', '/').ToLowerInvariant();
        var file = Path.GetFileNameWithoutExtension(p);

        if (Contains(p, "lockon", "lock_on", "target_o"))
            return CastCategory.Spread;
        if (Contains(p, "share", "stack", "circle_share"))
            return CastCategory.Stack;
        if (Contains(p, "fan", "cone", "cleave", "90", "120", "180"))
            return CastCategory.Cleave;
        if (Contains(p, "donut", "ring", "doughnut"))
            return CastCategory.Floor;
        if (Contains(p, "rect", "line", "laser", "beam"))
            return CastCategory.Floor;
        if (Contains(p, "tower", "soak", "pillar"))
            return CastCategory.Tower;
        if (Contains(p, "omen", "gl_", "chn_", "aoe"))
            return CastCategory.Floor;

        return CastCategory.Dangerous;
    }

    public static string FriendlyName(string path)
    {
        try
        {
            var name = Path.GetFileNameWithoutExtension(path.Replace('\\', '/'));
            return string.IsNullOrWhiteSpace(name) ? "ground telegraph" : name.Replace('_', ' ');
        }
        catch
        {
            return "ground telegraph";
        }
    }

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
