using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Azem.Content;
using Azem.Models;
using Azem.Services;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;

namespace Azem.Windows;

public class MainWindow : Window, IDisposable
{
    private static readonly Vector4 Gold = new(0.98f, 0.84f, 0.42f, 1f);
    private static readonly Vector4 SoftGold = new(0.96f, 0.90f, 0.70f, 1f);
    private static readonly Vector4 Muted = new(0.68f, 0.70f, 0.76f, 1f);
    private static readonly Vector4 Accent = new(0.55f, 0.78f, 0.98f, 1f);
    private static readonly Vector4 Ok = new(0.55f, 0.86f, 0.66f, 1f);
    private static readonly Vector4 Panel = new(0.12f, 0.13f, 0.16f, 0.55f);
    private static readonly Vector4 Tag = new(0.78f, 0.88f, 1f, 1f);
    private static readonly Vector4 Warn = new(0.95f, 0.70f, 0.55f, 1f);

    private static readonly string[] ContentTypes = FightCatalog.ContentTypes;
    private static readonly string[] ContentLabels = FightCatalog.ContentLabels;
    private static readonly string[] CultureTagOptions =
        ["Teaching", "Silent", "No Parse", "First Clear", "Learning", "Reclear", "Mic", "No Mic"];
    private static readonly string[] IntentTagOptions =
        ["First-timer", "Learning", "Returning", "Comfortable", "Mentoring"];
    private static readonly string[] RoleOptions = ["Tank", "Healer", "Melee", "Ranged", "Caster"];
    private static readonly string[] PrideTagOptions =
    [
        "Survived a phase I usually die on",
        "Asked a question",
        "Helped someone",
        "Cleared something new",
        "Stayed kind after a wipe",
        "Called a mechanic",
        "Tried a new role"
    ];
    private static readonly string[] GuideRoleOptions = ["any", "tank", "healer", "dps"];
    private static readonly string[] ReportReasons =
        ["wrong_info", "mean_tone", "fake_tags", "harassment", "other"];
    private static readonly string[] ReportReasonLabels =
        ["Wrong info", "Mean tone", "Fake tags", "Harassment", "Other"];

    private readonly Plugin plugin;

    private List<PartyListing> parties = [];
    private List<PlayerListing> players = [];
    private List<Guide> guides = [];
    private string statusMessage = string.Empty;
    private bool busy;

    private string partyTitle = "Teaching group — soft engage";
    private int partyContentIndex;
    private int partyFightIndex;
    private string partyNote = string.Empty;
    private string partyWallNote = string.Empty;
    private string partyTeachingPromise = "We explain, we don't shame, No Parse.";
    private bool partyMentorHost = true;
    private readonly bool[] partyCultureFlags = new bool[CultureTagOptions.Length];
    private readonly bool[] partyRoleFlags = new bool[RoleOptions.Length];

    private int playerContentIndex;
    private int playerFightIndex;
    private string playerNote = string.Empty;
    private readonly bool[] playerIntentFlags = new bool[IntentTagOptions.Length];
    private readonly bool[] playerRoleFlags = new bool[RoleOptions.Length];

    private string lingoFilter = string.Empty;
    private string briefFilter = string.Empty;
    private int briefContentFilter; // 0 = all, then 1..ContentTypes
    private string fightSearch = string.Empty;

    private int reflectionContentIndex;
    private int reflectionFightIndex;
    private int reflectionRoleIndex;
    private string reflectionNote = string.Empty;
    private readonly bool[] prideFlags = new bool[PrideTagOptions.Length];
    private static readonly string[] ReflectionRoles = ["Overview", "Tank", "Healer", "Melee", "Ranged", "Caster"];
    private DutySessionSummary? latestCoaching;
    private bool focusAfterDutyTab;

    private int guideContentIndex;
    private int guideFightIndex;
    private int guideRoleIndex;
    private bool guideIsVisualLink;
    private string guideTitle = string.Empty;
    private string guideBody = string.Empty;
    private string guideUrl = string.Empty;
    private string guideCredit = string.Empty;
    private string guideFilter = string.Empty;

    private string reportDetails = string.Empty;
    private int reportReasonIndex;

    public MainWindow(Plugin plugin)
        : base("Azem — Soft Engage##AzemMain")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(640, 500),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
        Size = new Vector2(780, 620);
        SizeCondition = ImGuiCond.FirstUseEver;
        this.plugin = plugin;
        partyCultureFlags[0] = true;
        partyCultureFlags[2] = true;
        playerIntentFlags[1] = true;
        prideFlags[0] = true;
    }

    public void Dispose() { }

    public override void Draw()
    {
        DrawHeader();

        if (!string.IsNullOrEmpty(statusMessage))
        {
            ImGui.PushStyleColor(ImGuiCol.ChildBg, Panel);
            if (ImGui.BeginChild("##status", new Vector2(0, 36 * ImGuiHelpers.GlobalScale), true))
            {
                ImGui.TextColored(Gold, statusMessage);
                ImGui.EndChild();
            }
            ImGui.PopStyleColor();
        }

        if (busy)
            ImGui.TextDisabled("Working...");

        ImGuiHelpers.ScaledDummy(4f);

        using (ImRaii.TabBar("AzemTabs"))
        {
            Tab("Home", DrawHome);
            Tab("Find a Party", DrawFindParty);
            Tab("List Myself", DrawListMyself);
            Tab("Host Party", DrawHostParty);
            Tab("Briefs", DrawBriefs);
            Tab("Lingo & Markers", DrawLingo);
            Tab("Guides", DrawGuides);
            Tab("After Duty", DrawAfterDuty, focusAfterDutyTab);
            if (focusAfterDutyTab)
                focusAfterDutyTab = false;
        }

        ImGuiHelpers.ScaledDummy(6f);
        ImGui.Separator();
        ImGui.TextColored(Muted, "v0.4.2  ·  no parse scoreboards  ·  soft engage");
        ImGui.SameLine(ImGui.GetWindowWidth() - 90 * ImGuiHelpers.GlobalScale);
        if (ImGui.SmallButton("Settings"))
            plugin.ToggleConfigUi();
    }

    private static void Tab(string label, Action draw, bool select = false)
    {
        var flags = select ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;
        if (!ImGui.BeginTabItem(label, flags))
            return;

        var size = ImGui.GetContentRegionAvail();
        if (ImGui.BeginChild($"##tabBody{label}", size, false, ImGuiWindowFlags.AlwaysVerticalScrollbar))
        {
            draw();
            ImGui.EndChild();
        }

        ImGui.EndTabItem();
    }

    public void ApplyCoachingSummary(DutySessionSummary summary)
    {
        latestCoaching = summary;
        focusAfterDutyTab = true;

        if (!string.IsNullOrWhiteSpace(summary.ContentType))
        {
            var idx = Array.IndexOf(ContentTypes, summary.ContentType);
            if (idx >= 0)
            {
                reflectionContentIndex = idx;
                var fights = FightCatalog.ForContent(summary.ContentType);
                if (!string.IsNullOrWhiteSpace(summary.FightId))
                {
                    var fi = -1;
                    for (var i = 0; i < fights.Count; i++)
                    {
                        if (fights[i].Id == summary.FightId)
                        {
                            fi = i;
                            break;
                        }
                    }

                    if (fi >= 0)
                        reflectionFightIndex = fi;
                }
            }
        }

        var roleIdx = Array.IndexOf(ReflectionRoles, summary.Role);
        if (roleIdx >= 0)
            reflectionRoleIndex = roleIdx;

        // Suggest pride tags from the night — player can change them.
        for (var i = 0; i < prideFlags.Length; i++)
            prideFlags[i] = false;

        if (summary.Cleared)
            SetPride("Cleared something new");
        if (summary.Cleared && summary.LocalDeaths == 0)
            SetPride("Survived a phase I usually die on");
        if (summary.LocalDeaths > 0 && summary.Cleared)
            SetPride("Stayed kind after a wipe");
        if (summary.PartyWipes > 0)
            SetPride("Asked a question");
        if (summary.Role is "Healer" or "Tank" && summary.Cleared)
            SetPride("Helped someone");
    }

    private void SetPride(string label)
    {
        var i = Array.IndexOf(PrideTagOptions, label);
        if (i >= 0)
            prideFlags[i] = true;
    }

    private void DrawHeader()
    {
        ImGui.PushStyleColor(ImGuiCol.ChildBg, Panel);
        if (ImGui.BeginChild("##azemHeader", new Vector2(0, 72 * ImGuiHelpers.GlobalScale), true))
        {
            ImGui.TextColored(Gold, "AZEM");
            ImGui.SameLine();
            ImGui.TextColored(SoftGold, "holds the door");
            ImGui.TextWrapped("Gather your courage. Find your party. Learn your part.");
            ImGui.TextColored(Accent, "Teaching · No Parse · First-timer friendly");
            ImGui.EndChild();
        }
        ImGui.PopStyleColor();
        ImGuiHelpers.ScaledDummy(4f);
    }

    private void DrawHome()
    {
        Section("What Azem is");
        ImGui.TextWrapped(
            "A confidence-first companion for duties: tagged kind parties, plain-language briefs, " +
            "marker literacy, private after-duty coaching, and pride-framed growth. No parse scoreboards.");

        ImGuiHelpers.ScaledDummy(8f);
        Section("What you get");
        Bullet($"Duty catalog in Find / List / Host / Briefs ({FightCatalog.CountAll()} duties)");
        Bullet("Role briefs + Melee/Ranged/Caster job notes");
        Bullet("Blue hover lingo — markers and jargon (mit, GCD, vuln…)");
        Bullet("Timeline coaching on every duty (casts, ActionEffect, telegraph VFX)");
        Bullet("Hand ability tips for Arcadion Normal/Savage + Dawntrail trials/EX");
        Bullet("Community guides + Helpful votes + soft moderation");

        ImGuiHelpers.ScaledDummy(8f);
        Section("Commands");
        Bullet("/azem — open Azem");
        Bullet("/softengage — same window");

        ImGuiHelpers.ScaledDummy(8f);
        ImGui.TextColored(plugin.Supabase.IsSignedIn ? Ok : Muted,
            plugin.Supabase.IsSignedIn
                ? $"Signed in · {plugin.Configuration.UserId.ToString()[..8]}…"
                : "Not signed in yet — listing/hosting/guides will sign you in anonymously.");
    }

    private void DrawFindParty()
    {
        Section("Live board");
        ImGui.TextWrapped("Browse parties and players by culture tags. Soft-report listings that break the promise.");

        if (ImGui.Button("Refresh parties") && !busy)
            _ = RunAsync(RefreshPartiesAsync);
        ImGui.SameLine();
        if (ImGui.Button("Refresh players") && !busy)
            _ = RunAsync(RefreshPlayersAsync);

        ImGuiHelpers.ScaledDummy(6f);
        Section("Parties");
        if (parties.Count == 0)
            ImGui.TextDisabled("No active parties yet. Be the first Teaching host.");

        foreach (var party in parties)
        {
            using var node = ImRaii.TreeNode($"{party.Title}##{party.Id}");
            if (!node.Success) continue;

            Badge(PrettyContent(party.ContentType));
            if (party.IsMentorHost)
            {
                ImGui.SameLine();
                ImGui.TextColored(Ok, "Mentor host");
            }
            if (party.VibeVerified)
            {
                ImGui.SameLine();
                ImGui.TextColored(Accent, "Vibe verified");
            }

            ImGui.Text($"Fight: {PrettyFight(party.FightId)}");
            DrawTagLine(party.CultureTags);
            ImGui.TextWrapped($"Needs: {string.Join(", ", party.RolesNeeded)}");
            if (!string.IsNullOrWhiteSpace(party.TeachingPromise))
            {
                ImGui.TextColored(SoftGold, "Teaching promise");
                ImGui.TextWrapped(party.TeachingPromise);
            }
            if (!string.IsNullOrWhiteSpace(party.WallNote))
            {
                ImGui.TextColored(SoftGold, "Wall / checkpoint");
                ImGui.TextWrapped(party.WallNote);
            }
            if (!string.IsNullOrWhiteSpace(party.Note))
                ImGui.TextWrapped(party.Note);

            if (ImGui.SmallButton($"Tags matched##vibeY{party.Id}") && !busy)
            {
                var id = party.Id;
                _ = RunAsync(async () =>
                {
                    if (await plugin.Supabase.SubmitVibeCheckAsync(id, true))
                    {
                        statusMessage = "Thanks — vibe check recorded.";
                        await RefreshPartiesAsync();
                    }
                    else statusMessage = plugin.Supabase.LastError ?? "Vibe check failed (run SQL 004?).";
                });
            }
            ImGui.SameLine();
            if (ImGui.SmallButton($"Tags mismatched##vibeN{party.Id}") && !busy)
            {
                var id = party.Id;
                _ = RunAsync(async () =>
                {
                    if (await plugin.Supabase.SubmitVibeCheckAsync(id, false))
                        statusMessage = "Noted. Soft report if it keeps happening.";
                    else statusMessage = plugin.Supabase.LastError ?? "Vibe check failed (run SQL 004?).";
                });
            }

            DrawReportControls("party", party.Id);

            if (party.HostId == plugin.Configuration.UserId && ImGui.Button($"Take down##party{party.Id}") && !busy)
            {
                var id = party.Id;
                _ = RunAsync(async () =>
                {
                    if (await plugin.Supabase.DeactivatePartyAsync(id))
                    {
                        statusMessage = "Party listing taken down.";
                        await RefreshPartiesAsync();
                    }
                    else statusMessage = plugin.Supabase.LastError ?? "Could not take down party.";
                });
            }
        }

        ImGuiHelpers.ScaledDummy(6f);
        Section("Players looking");
        if (players.Count == 0)
            ImGui.TextDisabled("No players currently listing themselves.");

        foreach (var player in players)
        {
            using var node = ImRaii.TreeNode($"{PrettyContent(player.ContentType)} — {string.Join(", ", player.RoleTags)}##{player.Id}");
            if (!node.Success) continue;

            DrawTagLine(player.IntentTags);
            if (!string.IsNullOrWhiteSpace(player.FightId))
                ImGui.Text($"Fight: {PrettyFight(player.FightId)}");
            if (!string.IsNullOrWhiteSpace(player.Note))
                ImGui.TextWrapped(player.Note);

            DrawReportControls("player", player.Id);

            if (player.PlayerId == plugin.Configuration.UserId && ImGui.Button($"Take down##player{player.Id}") && !busy)
            {
                var id = player.Id;
                _ = RunAsync(async () =>
                {
                    if (await plugin.Supabase.DeactivatePlayerListingAsync(id))
                    {
                        statusMessage = "Your listing is down.";
                        await RefreshPlayersAsync();
                    }
                    else statusMessage = plugin.Supabase.LastError ?? "Could not take down listing.";
                });
            }
        }
    }

    private void DrawListMyself()
    {
        Section("List yourself");
        ImGui.TextWrapped("So Teaching hosts can find you. Pick content, then a fight.");

        BeginPanel("##listForm", 210);
        if (ImGui.Combo("Content##playerContent", ref playerContentIndex, ContentLabels, ContentLabels.Length))
            playerFightIndex = 0;
        DrawFightCombo("Fight##playerFight", ContentTypes[playerContentIndex], ref playerFightIndex);
        ImGui.InputText("Note##playerNote", ref playerNote, 200);
        ImGui.TextColored(SoftGold, "Roles");
        DrawFlagWrap(RoleOptions, playerRoleFlags);
        ImGui.TextColored(SoftGold, "Intent tags");
        DrawFlagWrap(IntentTagOptions, playerIntentFlags);
        EndPanel();

        if (ImGui.Button("List me") && !busy)
        {
            _ = RunAsync(async () =>
            {
                var fights = FightCatalog.ForContent(ContentTypes[playerContentIndex]);
                if (playerFightIndex < 0 || playerFightIndex >= fights.Count)
                {
                    statusMessage = "Pick a fight from the dropdown.";
                    return;
                }

                var draft = new PlayerListing
                {
                    ContentType = ContentTypes[playerContentIndex],
                    FightId = fights[playerFightIndex].Id,
                    Note = string.IsNullOrWhiteSpace(playerNote) ? null : playerNote.Trim(),
                    RoleTags = Selected(RoleOptions, playerRoleFlags),
                    IntentTags = Selected(IntentTagOptions, playerIntentFlags)
                };

                if (draft.RoleTags.Length == 0 || draft.IntentTags.Length == 0)
                {
                    statusMessage = "Pick at least one role and one intent tag.";
                    return;
                }

                var created = await plugin.Supabase.CreatePlayerListingAsync(draft);
                statusMessage = created is null
                    ? plugin.Supabase.LastError ?? "Could not create listing."
                    : "You're on the board. Soft engage when you're ready.";
                if (created is not null)
                    await RefreshPlayersAsync();
            });
        }
    }

    private void DrawHostParty()
    {
        Section("Host a kind party");
        ImGui.TextWrapped("Culture tags are a promise — Teaching means teaching. Mentor hosts can set a wall and a written promise.");

        BeginPanel("##hostForm", 280);
        ImGui.InputText("Title##partyTitle", ref partyTitle, 80);
        if (ImGui.Combo("Content##partyContent", ref partyContentIndex, ContentLabels, ContentLabels.Length))
            partyFightIndex = 0;
        DrawFightCombo("Fight##partyFight", ContentTypes[partyContentIndex], ref partyFightIndex);
        ImGui.InputText("Note##partyNote", ref partyNote, 200);
        ImGui.Checkbox("Mentor / Teaching host", ref partyMentorHost);
        ImGui.InputText("Teaching promise##promise", ref partyTeachingPromise, 160);
        ImGui.InputText("Wall / checkpoint##wall", ref partyWallNote, 120);
        ImGui.TextColored(SoftGold, "Roles needed");
        DrawFlagWrap(RoleOptions, partyRoleFlags);
        ImGui.TextColored(SoftGold, "Culture tags");
        DrawFlagWrap(CultureTagOptions, partyCultureFlags);
        EndPanel();

        ImGui.TextColored(Muted, "Tip: First Clear + Teaching + No Parse is the soft-engage starter pack.");

        if (ImGui.Button("Post party") && !busy)
        {
            _ = RunAsync(async () =>
            {
                var fights = FightCatalog.ForContent(ContentTypes[partyContentIndex]);
                if (partyFightIndex < 0 || partyFightIndex >= fights.Count)
                {
                    statusMessage = "Pick a fight from the dropdown.";
                    return;
                }

                var draft = new PartyListing
                {
                    Title = partyTitle.Trim(),
                    ContentType = ContentTypes[partyContentIndex],
                    FightId = fights[partyFightIndex].Id,
                    Note = string.IsNullOrWhiteSpace(partyNote) ? null : partyNote.Trim(),
                    RolesNeeded = Selected(RoleOptions, partyRoleFlags),
                    CultureTags = Selected(CultureTagOptions, partyCultureFlags),
                    IsMentorHost = partyMentorHost,
                    TeachingPromise = string.IsNullOrWhiteSpace(partyTeachingPromise) ? null : partyTeachingPromise.Trim(),
                    WallNote = string.IsNullOrWhiteSpace(partyWallNote) ? null : partyWallNote.Trim()
                };

                if (string.IsNullOrWhiteSpace(draft.Title) || draft.CultureTags.Length == 0)
                {
                    statusMessage = "Title and at least one culture tag are required.";
                    return;
                }

                var created = await plugin.Supabase.CreatePartyAsync(draft);
                statusMessage = created is null
                    ? plugin.Supabase.LastError ?? "Could not post party. If mentor fields fail, run SQL 004."
                    : "Party posted. Thank you for holding the door.";
                if (created is not null)
                    await RefreshPartiesAsync();
            });
        }
    }

    private void DrawBriefs()
    {
        Section("Role briefs");
        ImGui.TextWrapped(
            $"Plain-language cards for every listed duty ({FightCatalog.CountAll()} in the catalog). " +
            "Role cards first (Tank / Healer / Melee / Ranged / Caster), with job notes where they change what you do. " +
            "Blue words in the text are lingo — hover them for definitions.");

        var filterLabels = new[] { "All content" }.Concat(ContentLabels).ToArray();
        ImGui.Combo("##briefContent", ref briefContentFilter, filterLabels, filterLabels.Length);
        ImGui.InputTextWithHint("##briefFilter", "Filter (jeuno, m1, sastasha…)", ref briefFilter, 64);
        ImGuiHelpers.ScaledDummy(4f);

        IEnumerable<(string ContentType, FightOption Fight, IReadOnlyList<BriefCard> Cards)> duties =
            BriefCatalog.AllDuties();

        if (briefContentFilter > 0)
        {
            var type = ContentTypes[briefContentFilter - 1];
            duties = duties.Where(d => d.ContentType == type);
        }

        if (!string.IsNullOrWhiteSpace(briefFilter))
        {
            duties = duties.Where(d =>
                d.Fight.DisplayName.Contains(briefFilter, StringComparison.OrdinalIgnoreCase)
                || d.Fight.Id.Contains(briefFilter, StringComparison.OrdinalIgnoreCase)
                || d.Cards.Any(c =>
                    c.Role.Contains(briefFilter, StringComparison.OrdinalIgnoreCase)
                    || c.WhatYourRoleMeans.Contains(briefFilter, StringComparison.OrdinalIgnoreCase)));
        }

        foreach (var contentGroup in duties.GroupBy(d => d.ContentType))
        {
            var label = PrettyContent(contentGroup.Key);
            using var typeNode = ImRaii.TreeNode($"{label} ({contentGroup.Count()})##briefType{contentGroup.Key}");
            if (!typeNode.Success) continue;

            foreach (var (_, fight, cards) in contentGroup)
            {
                var handCount = cards.Count(c => !c.IsDraft);
                var suffix = handCount > 0 ? "" : " · draft";
                using var fightNode = ImRaii.TreeNode($"{fight.DisplayName}{suffix}##brief{fight.Id}");
                if (!fightNode.Success) continue;

                foreach (var card in cards)
                {
                    var roleLabel = card.IsDraft ? $"{card.Role} (draft)" : card.Role;
                    using var roleNode = ImRaii.TreeNode($"{roleLabel}##{card.FightId}{card.Role}");
                    if (!roleNode.Success) continue;

                    if (!string.IsNullOrWhiteSpace(card.WhatHappens))
                    {
                        ImGui.TextColored(SoftGold, "What happens");
                        LingoHover.TextWrappedWithChips(card.WhatHappens);
                    }

                    if (card.WatchFor is { Length: > 0 })
                    {
                        ImGui.TextColored(SoftGold, "Watch for");
                        foreach (var line in card.WatchFor)
                        {
                            ImGui.Bullet();
                            ImGui.SameLine();
                            LingoHover.TextWrappedWithChips(line);
                        }
                    }

                    ImGui.TextColored(SoftGold, "What your role means here");
                    LingoHover.TextWrappedWithChips(card.WhatYourRoleMeans);

                    ImGui.TextColored(SoftGold, "Do these things");
                    foreach (var line in card.DoTheseThings)
                    {
                        ImGui.Bullet();
                        ImGui.SameLine();
                        LingoHover.TextWrappedWithChips(line);
                    }

                    ImGui.TextColored(SoftGold, "If you see this → do that");
                    foreach (var line in card.IfYouSeeThis)
                    {
                        ImGui.Bullet();
                        ImGui.SameLine();
                        LingoHover.TextWrappedWithChips(line);
                    }

                    ImGui.TextColored(SoftGold, "You don't have to worry about");
                    foreach (var line in card.YouCanIgnore)
                        Bullet(line);

                    if (card.JobNotes is { Length: > 0 })
                    {
                        ImGui.TextColored(SoftGold, "Job notes");
                        foreach (var line in card.JobNotes)
                        {
                            ImGui.Bullet();
                            ImGui.SameLine();
                            LingoHover.TextWrappedWithChips(line);
                        }
                    }

                    ImGui.TextColored(Ok, "Kind tip");
                    ImGui.TextWrapped(card.KindTip);

                    if (card.IsDraft)
                        ImGui.TextColored(Muted, "Draft brief — solid for learning; fight-specific deep dives expand over time.");
                }
            }
        }
    }

    private void DrawLingo()
    {
        Section("Lingo & Markers");
        ImGui.TextWrapped(
            "Markers, floor cues, and raid jargon (mit, GCD, vuln…). Blue words in briefs and After Duty " +
            "are hoverable — same definitions live here.");
        ImGui.InputTextWithHint("##lingoFilter", "Filter (mit, stack, gcd, tower…)", ref lingoFilter, 64);
        ImGuiHelpers.ScaledDummy(4f);

        foreach (var group in LingoCatalog.All
                     .Where(e => string.IsNullOrWhiteSpace(lingoFilter)
                                 || e.Term.Contains(lingoFilter, StringComparison.OrdinalIgnoreCase)
                                 || e.Category.Contains(lingoFilter, StringComparison.OrdinalIgnoreCase)
                                 || e.WhatYouDo.Contains(lingoFilter, StringComparison.OrdinalIgnoreCase)
                                 || e.WhatItLooksLike.Contains(lingoFilter, StringComparison.OrdinalIgnoreCase)
                                 || (e.Aliases?.Any(a => a.Contains(lingoFilter, StringComparison.OrdinalIgnoreCase)) ?? false))
                     .GroupBy(e => e.Category))
        {
            Section(group.Key);
            foreach (var entry in group)
            {
                using var node = ImRaii.TreeNode($"{entry.Term}##lingo{entry.Term}");
                if (!node.Success) continue;

                DrawLingoPreview(entry.ImageFile);

                if (entry.Aliases is { Length: > 0 })
                    ImGui.TextColored(Muted, $"Also matches: {string.Join(", ", entry.Aliases)}");

                ImGui.TextColored(SoftGold, "What it means");
                ImGui.TextWrapped(entry.WhatItLooksLike);
                ImGui.TextColored(SoftGold, "What you do");
                ImGui.TextWrapped(entry.WhatYouDo);
            }
        }
    }

    private void DrawLingoPreview(string? imageFile)
    {
        if (string.IsNullOrWhiteSpace(imageFile))
            return;

        var path = Path.Combine(plugin.ContentRoot, "lingo", "images", imageFile);
        if (!File.Exists(path))
        {
            ImGui.TextColored(Muted, "Preview image missing — rebuild/reload plugin.");
            return;
        }

        var wrap = Plugin.TextureProvider.GetFromFile(path).GetWrapOrDefault();
        if (wrap is null)
        {
            ImGui.TextColored(Muted, "Could not load preview image.");
            return;
        }

        var maxWidth = Math.Min(ImGui.GetContentRegionAvail().X, 420 * ImGuiHelpers.GlobalScale);
        var scale = maxWidth / wrap.Width;
        var size = new Vector2(wrap.Width * scale, wrap.Height * scale);
        ImGui.Image(wrap.Handle, size);
        ImGui.TextColored(Muted, "In-game look (screenshot / teaching still)");
        ImGuiHelpers.ScaledDummy(4f);
    }

    private void DrawGuides()
    {
        Section("Community + visual guides");
        ImGui.TextWrapped(
            "Share plain-language text tips or attributed visual links. Helpful votes float the good ones. " +
            "Credit creators. Soft-report mean or wrong guides.");

        if (ImGui.Button("Refresh guides") && !busy)
            _ = RunAsync(RefreshGuidesAsync);

        ImGui.InputTextWithHint("##guideFilter", "Filter guides…", ref guideFilter, 64);
        ImGuiHelpers.ScaledDummy(6f);

        Section("Browse");
        var filtered = guides.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(guideFilter))
        {
            filtered = filtered.Where(g =>
                g.Title.Contains(guideFilter, StringComparison.OrdinalIgnoreCase)
                || g.FightId.Contains(guideFilter, StringComparison.OrdinalIgnoreCase)
                || (g.Body?.Contains(guideFilter, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (!filtered.Any())
            ImGui.TextDisabled("No guides yet — post the first Teaching tip below.");

        foreach (var guide in filtered)
        {
            using var node = ImRaii.TreeNode($"{guide.Title}  ·  {guide.HelpfulCount} helpful##{guide.Id}");
            if (!node.Success) continue;

            ImGui.TextColored(Accent, $"{PrettyFight(guide.FightId)} · {guide.Role} · {guide.GuideType}");
            if (!string.IsNullOrWhiteSpace(guide.CreatorCredit))
                ImGui.TextColored(Muted, $"Credit: {guide.CreatorCredit}");
            if (!string.IsNullOrWhiteSpace(guide.Body))
                LingoHover.TextWrappedWithChips(guide.Body);
            if (!string.IsNullOrWhiteSpace(guide.ExternalUrl))
            {
                if (ImGui.SmallButton($"Open link##g{guide.Id}"))
                    OpenUrl(guide.ExternalUrl);
            }

            if (ImGui.SmallButton($"Mark Helpful##h{guide.Id}") && !busy)
            {
                var id = guide.Id;
                _ = RunAsync(async () =>
                {
                    var count = await plugin.Supabase.VoteGuideHelpfulAsync(id);
                    if (count is null)
                        statusMessage = plugin.Supabase.LastError ?? "Vote failed (run SQL 004?).";
                    else
                    {
                        statusMessage = "Marked helpful. Thank you.";
                        await RefreshGuidesAsync();
                    }
                });
            }

            DrawReportControls("guide", guide.Id);
        }

        ImGuiHelpers.ScaledDummy(10f);
        Section("Post a guide");
        BeginPanel("##guideForm", 260);
        if (ImGui.Combo("Content##guideContent", ref guideContentIndex, ContentLabels, ContentLabels.Length))
            guideFightIndex = 0;
        DrawFightCombo("Fight##guideFight", ContentTypes[guideContentIndex], ref guideFightIndex);
        ImGui.Combo("Role##guideRole", ref guideRoleIndex, GuideRoleOptions, GuideRoleOptions.Length);
        ImGui.Checkbox("Visual / external link", ref guideIsVisualLink);
        ImGui.InputText("Title##guideTitle", ref guideTitle, 100);
        if (guideIsVisualLink)
        {
            ImGui.InputText("URL##guideUrl", ref guideUrl, 240);
            ImGui.InputText("Creator credit##guideCredit", ref guideCredit, 80);
        }
        else
        {
            ImGui.InputTextMultiline("Body##guideBody", ref guideBody, 2000, new Vector2(-1, 90 * ImGuiHelpers.GlobalScale));
            ImGui.InputText("Credit (optional)##guideCredit2", ref guideCredit, 80);
        }
        EndPanel();

        if (ImGui.Button("Post guide") && !busy)
        {
            _ = RunAsync(async () =>
            {
                var fights = FightCatalog.ForContent(ContentTypes[guideContentIndex]);
                if (guideFightIndex < 0 || guideFightIndex >= fights.Count)
                {
                    statusMessage = "Pick a fight.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(guideTitle))
                {
                    statusMessage = "Title required.";
                    return;
                }

                if (guideIsVisualLink && string.IsNullOrWhiteSpace(guideUrl))
                {
                    statusMessage = "Visual guides need a URL + credit when possible.";
                    return;
                }

                var draft = new Guide
                {
                    FightId = fights[guideFightIndex].Id,
                    Role = GuideRoleOptions[guideRoleIndex],
                    GuideType = guideIsVisualLink ? "visual_link" : "text",
                    Title = guideTitle.Trim(),
                    Body = guideIsVisualLink ? null : (string.IsNullOrWhiteSpace(guideBody) ? null : guideBody.Trim()),
                    ExternalUrl = guideIsVisualLink ? guideUrl.Trim() : null,
                    CreatorCredit = string.IsNullOrWhiteSpace(guideCredit) ? null : guideCredit.Trim()
                };

                var created = await plugin.Supabase.CreateGuideAsync(draft);
                statusMessage = created is null
                    ? plugin.Supabase.LastError ?? "Could not post guide."
                    : "Guide posted. Soft engage.";
                if (created is not null)
                {
                    guideTitle = string.Empty;
                    guideBody = string.Empty;
                    guideUrl = string.Empty;
                    await RefreshGuidesAsync();
                }
            });
        }
    }

    private void DrawAfterDuty()
    {
        Section("After duty — private coaching");
        ImGui.TextWrapped(
            "No scoreboard and no party ranks. Azem tracks cast bars, ActionEffect network resolves, and " +
            "telegraph VFX. Deaths inside those windows drive coaching. Curated tips overlay on known fights.");

        if (latestCoaching is null && plugin.Coach.Latest is not null)
            latestCoaching = plugin.Coach.Latest;

        if (latestCoaching is not null)
        {
            BeginPanel("##coachPanel", 260);
            ImGui.TextColored(Gold, latestCoaching.Cleared ? "Last duty — clear" : "Last duty — prog");
            ImGui.TextWrapped(
                $"{latestCoaching.DutyName}  ·  {latestCoaching.JobName} ({latestCoaching.Role})  ·  " +
                $"{latestCoaching.Duration:mm\\:ss}  ·  " +
                $"your deaths {latestCoaching.LocalDeaths}  ·  party wipes {latestCoaching.PartyWipes}");
            if (!string.IsNullOrWhiteSpace(latestCoaching.PerformanceNote))
                ImGui.TextColored(Accent, latestCoaching.PerformanceNote);

            if (latestCoaching.TimelineActive)
            {
                ImGui.TextColored(Gold, "Azem timeline");
                ImGui.TextWrapped(latestCoaching.TimelineSummary);
                ImGui.TextColored(Muted,
                    plugin.CombatSense.NetworkHooksActive
                        ? "Hooks: cast bar + ActionEffect + VFX"
                        : "Hooks: cast bar only (network/VFX failed to install — check /xllog)");
                foreach (var line in latestCoaching.TimelineCueLines.Take(8))
                {
                    ImGui.Bullet();
                    ImGui.SameLine();
                    ImGui.TextWrapped(line);
                }
            }
            else
            {
                ImGui.TextColored(Muted, "Timeline didn’t arm — coaching from deaths/wipes/job only.");
            }

            ImGui.TextColored(Ok, "What you did well (from your night)");
            foreach (var line in latestCoaching.WhatWentWell)
            {
                ImGui.Bullet();
                ImGui.SameLine();
                ImGui.TextWrapped(line);
            }

            ImGui.TextColored(SoftGold, "Watch for next try (matched to that pattern)");
            var prevRole = reflectionRoleIndex;
            if (ImGui.Combo("Tips for role##coachRole", ref reflectionRoleIndex, ReflectionRoles, ReflectionRoles.Length)
                && reflectionRoleIndex != prevRole)
                RefreshWatchNextForRole();

            foreach (var line in latestCoaching.WatchNextTry)
            {
                ImGui.Bullet();
                ImGui.SameLine();
                LingoHover.TextWrappedWithChips(line);
            }

            if (ImGui.SmallButton("Refresh tips from brief"))
                RefreshWatchNextForRole();
            EndPanel();
        }
        else
        {
            ImGui.TextDisabled("Finish a duty with Azem loaded — coaching uses your job, deaths, and wipes.");
            ImGuiHelpers.ScaledDummy(6f);
        }

        Section("Save a private note");
        BeginPanel("##afterForm", 200);
        if (ImGui.Combo("Content##refContent", ref reflectionContentIndex, ContentLabels, ContentLabels.Length))
            reflectionFightIndex = 0;
        DrawFightCombo("Fight##refFight", ContentTypes[reflectionContentIndex], ref reflectionFightIndex);
        ImGui.TextColored(SoftGold, "What are you proud of?");
        DrawFlagWrap(PrideTagOptions, prideFlags);
        ImGui.InputText("Private note##refNote", ref reflectionNote, 240);
        EndPanel();

        if (ImGui.Button("Save reflection") && !busy)
            _ = RunAsync(SaveReflectionAsync);

        ImGuiHelpers.ScaledDummy(8f);
        Section("Recent (this device)");
        var local = plugin.Configuration.LocalReflections
            .OrderByDescending(r => r.CreatedAt)
            .Take(12)
            .ToList();
        if (local.Count == 0)
            ImGui.TextDisabled("No reflections yet — clear a duty, then come back here.");

        foreach (var item in local)
        {
            ImGui.TextColored(Ok, item.CreatedAt.ToLocalTime().ToString("g"));
            ImGui.SameLine();
            ImGui.TextWrapped(item.PrideSummary);
            if (!string.IsNullOrWhiteSpace(item.FightId))
                ImGui.TextColored(Muted, PrettyFight(item.FightId));
            if (item.WentWell.Count > 0)
            {
                ImGui.TextColored(Muted, "Went well:");
                foreach (var w in item.WentWell.Take(2))
                    Bullet(w);
            }

            if (item.WatchNext.Count > 0)
            {
                ImGui.TextColored(Muted, "Watch next:");
                foreach (var w in item.WatchNext.Take(2))
                    Bullet(w);
            }

            if (!string.IsNullOrWhiteSpace(item.Note))
                ImGui.TextWrapped(item.Note);
            ImGui.Separator();
        }
    }

    private void RefreshWatchNextForRole()
    {
        if (latestCoaching is null)
            return;

        var role = ReflectionRoles[Math.Clamp(reflectionRoleIndex, 0, ReflectionRoles.Length - 1)];
        var fightId = latestCoaching.FightId;
        if (string.IsNullOrWhiteSpace(fightId))
        {
            var fights = FightCatalog.ForContent(ContentTypes[reflectionContentIndex]);
            if (reflectionFightIndex >= 0 && reflectionFightIndex < fights.Count)
                fightId = fights[reflectionFightIndex].Id;
        }

        latestCoaching.FightId ??= fightId;
        latestCoaching.Role = role;
        latestCoaching.WatchNextTry = DutyCoachService.BuildWatchNextForUi(latestCoaching, role);
    }

    private async Task SaveReflectionAsync()
    {
        var tags = Selected(PrideTagOptions, prideFlags);
        if (tags.Length == 0)
        {
            statusMessage = "Pick at least one pride tag.";
            return;
        }

        var fights = FightCatalog.ForContent(ContentTypes[reflectionContentIndex]);
        string? fightId = null;
        if (reflectionFightIndex >= 0 && reflectionFightIndex < fights.Count)
            fightId = fights[reflectionFightIndex].Id;

        var local = new LocalReflection
        {
            PrideSummary = string.Join(" · ", tags),
            FightId = fightId,
            Note = string.IsNullOrWhiteSpace(reflectionNote) ? null : reflectionNote.Trim(),
            CreatedAt = DateTimeOffset.Now,
            WentWell = latestCoaching?.WhatWentWell.ToList() ?? [],
            WatchNext = latestCoaching?.WatchNextTry.ToList() ?? []
        };
        plugin.Configuration.LocalReflections.Insert(0, local);
        if (plugin.Configuration.LocalReflections.Count > 40)
            plugin.Configuration.LocalReflections = plugin.Configuration.LocalReflections.Take(40).ToList();
        plugin.Configuration.Save();

        var remote = await plugin.Supabase.CreateReflectionAsync(new AfterDutyReflection
        {
            FightId = fightId,
            ContentType = ContentTypes[reflectionContentIndex],
            PrideTags = tags,
            Note = local.Note
        });

        statusMessage = remote is null
            ? "Saved on this device." + (plugin.Supabase.LastError is null ? "" : $" Cloud sync later ({plugin.Supabase.LastError}).")
            : "Saved privately — on this device and in your Azem account.";
        reflectionNote = string.Empty;
    }

    private void DrawReportControls(string targetType, Guid targetId)
    {
        ImGui.TextColored(Warn, "Soft report");
        ImGui.Combo($"Reason##rep{targetType}{targetId}", ref reportReasonIndex, ReportReasonLabels, ReportReasonLabels.Length);
        ImGui.InputText($"Details##repd{targetType}{targetId}", ref reportDetails, 160);
        if (ImGui.SmallButton($"Submit report##repb{targetType}{targetId}") && !busy)
        {
            var reason = ReportReasons[Math.Clamp(reportReasonIndex, 0, ReportReasons.Length - 1)];
            var details = string.IsNullOrWhiteSpace(reportDetails) ? null : reportDetails.Trim();
            var id = targetId;
            var type = targetType;
            _ = RunAsync(async () =>
            {
                if (await plugin.Supabase.SubmitReportAsync(type, id, reason, details))
                {
                    statusMessage = "Report sent. Repeated issues soft-hide the listing.";
                    reportDetails = string.Empty;
                    await RefreshPartiesAsync();
                    await RefreshPlayersAsync();
                    await RefreshGuidesAsync();
                }
                else statusMessage = plugin.Supabase.LastError ?? "Report failed (run SQL 004?).";
            });
        }
    }

    private void DrawFightCombo(string label, string contentType, ref int index)
    {
        var fights = FightCatalog.ForContent(contentType);
        if (fights.Count == 0)
        {
            ImGui.TextDisabled("No fights listed for this content type yet.");
            return;
        }

        if (index < 0 || index >= fights.Count)
            index = 0;

        ImGui.InputTextWithHint($"##search{label}", $"Filter {fights.Count} duties…", ref fightSearch, 64);

        var preview = fights[index].DisplayName;
        if (!ImGui.BeginCombo(label, preview))
            return;

        for (var i = 0; i < fights.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(fightSearch)
                && !fights[i].DisplayName.Contains(fightSearch, StringComparison.OrdinalIgnoreCase)
                && !fights[i].Id.Contains(fightSearch, StringComparison.OrdinalIgnoreCase))
                continue;

            var selected = i == index;
            if (ImGui.Selectable(fights[i].DisplayName, selected))
            {
                index = i;
                fightSearch = string.Empty;
            }

            if (selected)
                ImGui.SetItemDefaultFocus();
        }

        ImGui.EndCombo();
    }

    private async Task RefreshPartiesAsync()
    {
        parties = (await plugin.Supabase.GetActivePartiesAsync()).ToList();
        if (!string.IsNullOrEmpty(plugin.Supabase.LastError))
            statusMessage = plugin.Supabase.LastError;
    }

    private async Task RefreshPlayersAsync()
    {
        players = (await plugin.Supabase.GetActivePlayersAsync()).ToList();
        if (!string.IsNullOrEmpty(plugin.Supabase.LastError))
            statusMessage = plugin.Supabase.LastError;
    }

    private async Task RefreshGuidesAsync()
    {
        guides = (await plugin.Supabase.GetGuidesAsync()).ToList();
        if (!string.IsNullOrEmpty(plugin.Supabase.LastError))
            statusMessage = plugin.Supabase.LastError;
    }

    private Task RunAsync(Func<Task> action)
    {
        if (busy) return Task.CompletedTask;
        busy = true;
        return Task.Run(async () =>
        {
            try { await action(); }
            catch (Exception ex)
            {
                statusMessage = "Something went wrong — check /xllog.";
                Plugin.Log.Error(ex, "Azem UI task failed");
            }
            finally { busy = false; }
        });
    }

    private static void BeginPanel(string id, float height)
    {
        ImGui.PushStyleColor(ImGuiCol.ChildBg, Panel);
        ImGui.BeginChild(id, new Vector2(0, height * ImGuiHelpers.GlobalScale), true);
    }

    private static void EndPanel()
    {
        ImGui.EndChild();
        ImGui.PopStyleColor();
        ImGuiHelpers.ScaledDummy(6f);
    }

    private static void Section(string title) => ImGui.TextColored(Gold, title);

    private static void Badge(string text) => ImGui.TextColored(Accent, text);

    private static void DrawTagLine(IEnumerable<string> tags)
        => ImGui.TextColored(Tag, string.Join("  ·  ", tags));

    private static void Bullet(string text)
    {
        ImGui.Bullet();
        ImGui.SameLine();
        ImGui.TextWrapped(text);
    }

    private static void DrawFlagWrap(string[] labels, bool[] flags)
    {
        var width = ImGui.GetContentRegionAvail().X;
        var used = 0f;
        for (var i = 0; i < labels.Length; i++)
        {
            var value = flags[i];
            var size = ImGui.CalcTextSize(labels[i]).X + 28 * ImGuiHelpers.GlobalScale;
            if (used > 0 && used + size > width)
                used = 0;
            else if (i > 0 && used > 0)
                ImGui.SameLine();

            if (ImGui.Checkbox(labels[i], ref value))
                flags[i] = value;
            used += size;
        }
    }

    private static string[] Selected(string[] labels, bool[] flags)
        => labels.Where((_, i) => flags[i]).ToArray();

    private static void OpenUrl(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }
        catch
        {
            // ignore
        }
    }

    private static string PrettyContent(string contentType) => contentType switch
    {
        "dungeon" => "Dungeon",
        "trial" => "Trial",
        "alliance" => "Alliance Raid",
        "normal_raid" => "Normal Raid",
        "extreme" => "Extreme",
        "savage" => "Savage",
        "ultimate" => "Ultimate",
        _ => contentType
    };

    private static string PrettyFight(string fightId)
    {
        foreach (var list in new[]
                 {
                     FightCatalog.Dungeons, FightCatalog.Trials, FightCatalog.Alliance,
                     FightCatalog.NormalRaids, FightCatalog.Extremes, FightCatalog.Savage,
                     FightCatalog.Ultimates
                 })
        {
            var match = list.FirstOrDefault(f => f.Id == fightId);
            if (match is not null)
                return match.DisplayName;
        }

        return fightId;
    }
}
