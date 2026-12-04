using System;
using System.Collections.Generic;
using Azem.Content;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Game.DutyState;
using Dalamud.Plugin.Services;

namespace Azem.Timeline;

/// <summary>
/// Observes enemy casts + local deaths and feeds the Azem timeline engine.
/// Arms a timeline for every duty (universal cast tracking + curated overlays).
/// </summary>
public sealed class CombatSenseService : IDisposable
{
    private readonly TimelineEngine engine = new();
    private readonly NetworkSenseService network;
    private readonly HashSet<string> armedCastStarts = new(StringComparer.Ordinal);
    private TimelineSessionReport? lastReport;
    private bool wasDead;
    private bool universalOnly;

    public TimelineEngine Engine => engine;
    public TimelineSessionReport? LastReport => lastReport;
    public bool NetworkHooksActive => network.HooksActive;

    public CombatSenseService(Plugin plugin)
    {
        _ = plugin;
        network = new NetworkSenseService(engine);
        Plugin.DutyState.DutyStarted += OnDutyStarted;
        Plugin.DutyState.DutyRecommenced += OnDutyRecommenced;
        Plugin.DutyState.DutyWiped += OnDutyWiped;
        Plugin.DutyState.DutyCompleted += OnDutyCompleted;
        Plugin.Framework.Update += OnFrameworkUpdate;
        Plugin.ClientState.TerritoryChanged += OnTerritoryChanged;

        // Plugin loaded mid-duty — arm immediately so After Duty still gets a report.
        if (Plugin.DutyState.IsDutyStarted)
            ArmFromCurrentDuty("mid-load");
    }

    public void Dispose()
    {
        Plugin.DutyState.DutyStarted -= OnDutyStarted;
        Plugin.DutyState.DutyRecommenced -= OnDutyRecommenced;
        Plugin.DutyState.DutyWiped -= OnDutyWiped;
        Plugin.DutyState.DutyCompleted -= OnDutyCompleted;
        Plugin.Framework.Update -= OnFrameworkUpdate;
        Plugin.ClientState.TerritoryChanged -= OnTerritoryChanged;
        network.Dispose();
    }

    /// <summary>
    /// Snapshot for After Duty. Prefer a live build; if the engine already stopped
    /// (DutyCompleted / leave), return the cached session report so coaching still
    /// sees that the timeline was armed.
    /// </summary>
    public TimelineSessionReport CaptureReport()
    {
        if (engine.IsActive)
            lastReport = engine.BuildReport();

        return lastReport ?? new TimelineSessionReport
        {
            EngineActive = false,
            SummaryLine = "Timeline was not armed."
        };
    }

    public bool TryArmFight(string fightId)
    {
        var timeline = TimelineCatalog.ForFightOrDense(fightId);
        var hand = TimelineCatalog.ForFightId(fightId) is not null;
        StartTimeline(timeline, uniOnly: !hand && FightCatalog.Find(fightId) is null, "manual");
        return true;
    }

    private void OnDutyStarted(IDutyStateEventArgs args) => ArmFromDuty(args, "started");

    private void OnDutyRecommenced(IDutyStateEventArgs args)
    {
        armedCastStarts.Clear();
        wasDead = false;
        if (!engine.IsActive)
            ArmFromDuty(args, "recommenced");
    }

    private void OnDutyWiped(IDutyStateEventArgs args)
    {
        engine.OnPartyWipe(DateTime.UtcNow);
        armedCastStarts.Clear();
        wasDead = false;
    }

    private void OnDutyCompleted(IDutyStateEventArgs args)
    {
        // Snapshot BEFORE stop — Coach finishes on the same event after us.
        SnapshotAndStop("completed");
    }

    private void OnTerritoryChanged(uint territory)
    {
        if (!engine.IsActive)
            return;

        // Multi-area duties keep IsDutyStarted true across territory hops.
        if (Plugin.DutyState.IsDutyStarted)
            return;

        SnapshotAndStop("left-duty");
    }

    private void SnapshotAndStop(string reason)
    {
        if (engine.IsActive)
            lastReport = engine.BuildReport();

        engine.Stop();
        armedCastStarts.Clear();
        wasDead = false;
        Plugin.Log.Debug($"Azem timeline stopped ({reason}); report cached={lastReport?.EngineActive == true}");
    }

    private void ArmFromDuty(IDutyStateEventArgs args, string reason)
    {
        string dutyName = "Duty";
        try
        {
            if (args.ContentFinderCondition.IsValid)
            {
                dutyName = args.ContentFinderCondition.Value.Name.ToString();
                if (string.IsNullOrWhiteSpace(dutyName))
                    dutyName = "Duty";
            }
        }
        catch
        {
            // ignore
        }

        var (timeline, uniOnly) = TimelineCatalog.Resolve(dutyName);
        StartTimeline(timeline, uniOnly, reason);
    }

    private void ArmFromCurrentDuty(string reason)
    {
        string dutyName = "Duty";
        try
        {
            var cfc = Plugin.DutyState.ContentFinderCondition;
            if (cfc.IsValid)
            {
                dutyName = cfc.Value.Name.ToString();
                if (string.IsNullOrWhiteSpace(dutyName))
                    dutyName = "Duty";
            }
        }
        catch
        {
            // ignore
        }

        var (timeline, uniOnly) = TimelineCatalog.Resolve(dutyName);
        StartTimeline(timeline, uniOnly, reason);
    }

    private void StartTimeline(FightTimeline timeline, bool uniOnly, string reason)
    {
        universalOnly = uniOnly;
        engine.Start(timeline, universalMode: uniOnly);
        armedCastStarts.Clear();
        wasDead = false;
        // Clear stale report so a new pull doesn't inherit the previous duty's cache.
        lastReport = null;
        Plugin.Log.Information(
            $"Azem timeline armed ({reason}): {timeline.DisplayName} ({(uniOnly ? "universal" : "curated+universal")})");
    }

    private void OnFrameworkUpdate(IFramework framework)
    {
        // Catch missed DutyStarted (reload mid-pull, rare event ordering).
        if (!engine.IsActive && Plugin.DutyState.IsDutyStarted)
            ArmFromCurrentDuty("framework");

        if (!engine.IsActive)
            return;

        var now = DateTime.UtcNow;
        engine.Tick(now);
        ScanCasts(now);
        TrackDeathEdge(now);
    }

    private void TrackDeathEdge(DateTime now)
    {
        var player = Plugin.ObjectTable.LocalPlayer;
        if (player is null)
            return;

        var dead = player.IsDead || player.CurrentHp == 0;
        if (dead && !wasDead)
            engine.OnLocalDeath(now);
        wasDead = dead;
    }

    private void ScanCasts(DateTime now)
    {
        var localId = Plugin.ObjectTable.LocalPlayer?.EntityId ?? 0;

        foreach (var obj in Plugin.ObjectTable)
        {
            if (obj is not IBattleChara chara)
                continue;
            if (!chara.IsCasting || chara.CastActionId == 0)
                continue;
            if (chara.EntityId == localId)
                continue;
            if (chara.CurrentCastTime > 0.45f)
                continue;

            var actionId = chara.CastActionId;
            var key = $"{chara.EntityId}:{actionId}";
            if (!armedCastStarts.Add(key))
                continue;

            var actionName = ResolveActionName(actionId);
            var total = chara.TotalCastTime > 0 ? chara.TotalCastTime : chara.BaseCastTime;
            engine.OnCastDetected(actionId, actionName, total, now);
            Plugin.Log.Debug($"Azem timeline cast: [{actionId}] {actionName} ({total:0.00}s)");
        }

        armedCastStarts.RemoveWhere(key =>
        {
            var parts = key.Split(':');
            if (parts.Length != 2
                || !uint.TryParse(parts[0], out var entityId)
                || !uint.TryParse(parts[1], out var actionId))
                return true;

            foreach (var obj in Plugin.ObjectTable)
            {
                if (obj is IBattleChara c && c.EntityId == entityId && c.IsCasting && c.CastActionId == actionId)
                    return false;
            }

            return true;
        });
    }

    private static string ResolveActionName(uint actionId)
    {
        try
        {
            var sheet = Plugin.DataManager.GetExcelSheet<Lumina.Excel.Sheets.Action>();
            var row = sheet?.GetRowOrDefault(actionId);
            return row is null ? string.Empty : row.Value.Name.ToString();
        }
        catch
        {
            return string.Empty;
        }
    }
}
