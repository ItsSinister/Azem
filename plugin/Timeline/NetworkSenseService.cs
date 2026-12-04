using System;
using System.Collections.Generic;
using System.Numerics;
using Dalamud.Hooking;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.Graphics.Scene;
using InteropGenerator.Runtime;

namespace Azem.Timeline;

/// <summary>
/// Hooks ActionEffect (network resolve) + VfxObject.Create (telegraph VFX)
/// and feeds the timeline engine — catches hazards that never show a cast bar.
/// </summary>
public sealed unsafe class NetworkSenseService : IDisposable
{
    private readonly TimelineEngine engine;
    private readonly HashSet<string> recentVfx = new(StringComparer.OrdinalIgnoreCase);
    private DateTime recentVfxFlush = DateTime.MinValue;

    private Hook<ActionEffectHandler.Delegates.Receive>? actionEffectHook;
    private Hook<VfxObject.Delegates.Create>? vfxCreateHook;

    public bool HooksActive => actionEffectHook?.IsEnabled == true || vfxCreateHook?.IsEnabled == true;

    public NetworkSenseService(TimelineEngine engine)
    {
        this.engine = engine;
        try
        {
            InstallHooks();
        }
        catch (Exception ex)
        {
            Plugin.Log.Error(ex, "Azem failed to install network/VFX hooks — cast-bar timeline still works.");
        }
    }

    private void InstallHooks()
    {
        var interop = Plugin.GameInterop;

        actionEffectHook = interop.HookFromAddress<ActionEffectHandler.Delegates.Receive>(
            ActionEffectHandler.Addresses.Receive.Value,
            ActionEffectDetour);
        actionEffectHook.Enable();

        vfxCreateHook = interop.HookFromAddress<VfxObject.Delegates.Create>(
            VfxObject.Addresses.Create.Value,
            VfxCreateDetour);
        vfxCreateHook.Enable();

        Plugin.Log.Information("Azem network/VFX hooks enabled (ActionEffect + VfxCreate).");
    }

    public void Dispose()
    {
        actionEffectHook?.Disable();
        actionEffectHook?.Dispose();
        vfxCreateHook?.Disable();
        vfxCreateHook?.Dispose();
    }

    private void ActionEffectDetour(
        uint casterEntityId,
        Character* casterPtr,
        Vector3* targetPos,
        ActionEffectHandler.Header* header,
        ActionEffectHandler.TargetEffects* effects,
        GameObjectId* targetEntityIds)
    {
        try
        {
            if (engine.IsActive && header != null)
            {
                var actionId = header->ActionId;
                var hitsLocal = false;
                var localId = Plugin.ObjectTable.LocalPlayer?.EntityId ?? 0;

                if (localId != 0 && targetEntityIds != null)
                {
                    for (var i = 0; i < header->NumTargets; i++)
                    {
                        // ObjectId is the entity id for normal objects.
                        if (targetEntityIds[i].ObjectId == localId)
                        {
                            hitsLocal = true;
                            break;
                        }
                    }
                }

                var actionName = ResolveActionName(actionId);
                // Instant / non-polled resolves: open a short survival window.
                // Area actions (0 targets listed specially) still count as dangerous telegraphs resolving.
                var castTimeGuess = header->NumTargets == 0 ? 0f : 0.5f;
                engine.OnNetworkAction(actionId, actionName, hitsLocal, castTimeGuess, DateTime.UtcNow);
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.Verbose(ex, "Azem ActionEffect detour error");
        }

        actionEffectHook!.Original(casterEntityId, casterPtr, targetPos, header, effects, targetEntityIds);
    }

    private VfxObject* VfxCreateDetour(CStringPointer path, CStringPointer pool)
    {
        try
        {
            if (engine.IsActive)
            {
                var pathStr = path.HasValue ? path.ToString() : string.Empty;
                if (VfxClassifier.LooksLikeTelegraph(pathStr))
                {
                    // Dedupe spammy VFX for a couple seconds.
                    FlushVfxDedupe();
                    if (recentVfx.Add(pathStr))
                    {
                        var category = VfxClassifier.Classify(pathStr);
                        var friendly = VfxClassifier.FriendlyName(pathStr);
                        engine.OnVfxTelegraph(pathStr, friendly, category, DateTime.UtcNow);
                        Plugin.Log.Debug($"Azem VFX telegraph: {friendly} ({category})");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.Verbose(ex, "Azem VfxCreate detour error");
        }

        return vfxCreateHook!.Original(path, pool);
    }

    private void FlushVfxDedupe()
    {
        var now = DateTime.UtcNow;
        if (now - recentVfxFlush > TimeSpan.FromSeconds(2))
        {
            recentVfx.Clear();
            recentVfxFlush = now;
        }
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
