using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using Dalamud.Bindings.ImGui;

namespace Azem.Content;

/// <summary>Renders brief/guide text with inline blue hoverable lingo terms.</summary>
public static class LingoHover
{
    private static readonly Vector4 TermColor = new(0.70f, 0.86f, 1f, 1f);
    private static readonly Vector4 TipGold = new(0.98f, 0.84f, 0.42f, 1f);

    private static readonly (string Needle, LingoEntry Entry)[] Terms =
        LingoCatalog.All
            .SelectMany(ExpandNeedles)
            .GroupBy(t => t.Needle, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderByDescending(t => t.Needle.Length)
            .ToArray();

    private static IEnumerable<(string Needle, LingoEntry Entry)> ExpandNeedles(LingoEntry e)
    {
        yield return (e.Term, e);

        // Split display titles like "Mit / mitigation" or "Flare / proximity"
        foreach (var part in e.Term.Split(['/', '—'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.Length >= 2 && !part.Equals(e.Term, StringComparison.OrdinalIgnoreCase))
                yield return (part, e);
        }

        if (e.Aliases is null)
            yield break;

        foreach (var alias in e.Aliases)
        {
            if (!string.IsNullOrWhiteSpace(alias))
                yield return (alias.Trim(), e);
        }
    }

    public static void TextWrappedWithChips(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;

        var wrapPos = ImGui.GetCursorPos().X + ImGui.GetContentRegionAvail().X;
        var firstOnLine = true;

        foreach (var (piece, entry) in Segment(text))
        {
            if (entry is null)
            {
                foreach (var token in SplitKeepSpaces(piece))
                    Emit(token, null, wrapPos, ref firstOnLine);
            }
            else
            {
                Emit(piece, entry, wrapPos, ref firstOnLine);
            }
        }
    }

    private static void Emit(string piece, LingoEntry? entry, float wrapPos, ref bool firstOnLine)
    {
        if (piece.Length == 0)
            return;

        if (piece == "\n")
        {
            ImGui.NewLine();
            firstOnLine = true;
            return;
        }

        var size = ImGui.CalcTextSize(piece);
        var x = ImGui.GetCursorPosX();
        if (!firstOnLine && x + size.X > wrapPos && !char.IsWhiteSpace(piece[0]))
        {
            ImGui.NewLine();
            firstOnLine = true;
        }
        else if (!firstOnLine)
        {
            ImGui.SameLine(0, 0);
        }

        if (entry is null)
        {
            ImGui.TextUnformatted(piece);
        }
        else
        {
            ImGui.TextColored(TermColor, piece);
            if (ImGui.IsItemHovered())
                ShowTooltip(entry);
        }

        firstOnLine = false;
    }

    private static void ShowTooltip(LingoEntry entry)
    {
        ImGui.BeginTooltip();
        ImGui.TextColored(TipGold, entry.Term);
        if (entry.Aliases is { Length: > 0 })
        {
            ImGui.SameLine();
            ImGui.TextDisabled($"({string.Join(", ", entry.Aliases.Take(4))})");
        }

        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 28f);
        ImGui.TextWrapped(entry.WhatItLooksLike);
        ImGui.Separator();
        ImGui.TextWrapped(entry.WhatYouDo);
        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    private static List<(string Text, LingoEntry? Entry)> Segment(string text)
    {
        var segments = new List<(string, LingoEntry?)>();
        var i = 0;
        while (i < text.Length)
        {
            var bestPos = -1;
            var bestLen = 0;
            LingoEntry? bestEntry = null;

            foreach (var (needle, entry) in Terms)
            {
                var idx = text.IndexOf(needle, i, StringComparison.OrdinalIgnoreCase);
                while (idx >= 0)
                {
                    if (IsBoundary(text, idx, needle.Length))
                    {
                        var better = bestPos < 0
                                     || idx < bestPos
                                     || (idx == bestPos && needle.Length > bestLen);
                        if (better)
                        {
                            bestPos = idx;
                            bestLen = needle.Length;
                            bestEntry = entry;
                        }

                        break;
                    }

                    idx = text.IndexOf(needle, idx + 1, StringComparison.OrdinalIgnoreCase);
                }
            }

            if (bestPos < 0 || bestEntry is null)
            {
                segments.Add((text[i..], null));
                break;
            }

            if (bestPos > i)
                segments.Add((text[i..bestPos], null));

            segments.Add((text.Substring(bestPos, bestLen), bestEntry));
            i = bestPos + bestLen;
        }

        return segments;
    }

    private static bool IsBoundary(string text, int index, int length)
    {
        var beforeOk = index == 0 || !char.IsLetterOrDigit(text[index - 1]);
        var after = index + length;
        var afterOk = after >= text.Length || !char.IsLetterOrDigit(text[after]);
        return beforeOk && afterOk;
    }

    private static IEnumerable<string> SplitKeepSpaces(string text)
    {
        if (text.Length == 0)
            yield break;

        var sb = new StringBuilder();
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            if (c == '\n')
            {
                if (sb.Length > 0)
                {
                    yield return sb.ToString();
                    sb.Clear();
                }

                yield return "\n";
                continue;
            }

            if (char.IsWhiteSpace(c))
            {
                sb.Append(c);
                continue;
            }

            sb.Append(c);
            var nextIsEnd = i + 1 >= text.Length;
            var nextIsSpace = !nextIsEnd && (char.IsWhiteSpace(text[i + 1]) || text[i + 1] == '\n');
            if (nextIsEnd || nextIsSpace)
            {
                yield return sb.ToString();
                sb.Clear();
            }
        }

        if (sb.Length > 0)
            yield return sb.ToString();
    }
}
