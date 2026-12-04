using System;
using System.IO;
using Azem.Services;
using Azem.Timeline;
using Azem.Windows;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace Azem;

public sealed class Plugin : IDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static ICondition Condition { get; private set; } = null!;
    [PluginService] internal static IPlayerState PlayerState { get; private set; } = null!;
    [PluginService] internal static IObjectTable ObjectTable { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static ITextureProvider TextureProvider { get; private set; } = null!;
    [PluginService] internal static IDutyState DutyState { get; private set; } = null!;
    [PluginService] internal static IFramework Framework { get; private set; } = null!;
    [PluginService] internal static IGameInteropProvider GameInterop { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;

    private const string CommandName = "/azem";
    private const string SoftEngageCommand = "/softengage";

    public Configuration Configuration { get; init; }
    public string ContentRoot { get; }
    public SupabaseService Supabase { get; }
    public DutyCoachService Coach { get; }
    public CombatSenseService CombatSense { get; }

    public readonly WindowSystem WindowSystem = new("Azem");
    private ConfigWindow ConfigWindow { get; init; }
    private MainWindow MainWindow { get; init; }

    public Plugin()
    {
        Configuration = PluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        ContentRoot = Path.Combine(PluginInterface.AssemblyLocation.Directory?.FullName ?? string.Empty, "content");
        Supabase = new SupabaseService(this);
        CombatSense = new CombatSenseService(this);
        Coach = new DutyCoachService(this);

        ConfigWindow = new ConfigWindow(this);
        MainWindow = new MainWindow(this);

        WindowSystem.AddWindow(ConfigWindow);
        WindowSystem.AddWindow(MainWindow);

        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Azem — soft-engage raid companion."
        });
        CommandManager.AddHandler(SoftEngageCommand, new CommandInfo(OnCommand)
        {
            HelpMessage = "Open Azem (alias)."
        });

        PluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi += ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi += ToggleMainUi;

        Coach.SessionCoached += OnSessionCoached;

        Log.Information("Azem ready — gather your courage. Soft engage.");
    }

    private void OnSessionCoached(Models.DutySessionSummary summary)
    {
        try
        {
            MainWindow.ApplyCoachingSummary(summary);
            if (Configuration.OpenAfterDutyOnClear && (summary.Cleared || summary.PartyWipes > 0))
                MainWindow.IsOpen = true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Azem failed to surface coaching UI");
        }
    }

    public void Dispose()
    {
        Coach.SessionCoached -= OnSessionCoached;

        PluginInterface.UiBuilder.Draw -= WindowSystem.Draw;
        PluginInterface.UiBuilder.OpenConfigUi -= ToggleConfigUi;
        PluginInterface.UiBuilder.OpenMainUi -= ToggleMainUi;

        WindowSystem.RemoveAllWindows();
        ConfigWindow.Dispose();
        MainWindow.Dispose();
        Coach.Dispose();
        CombatSense.Dispose();
        Supabase.Dispose();

        CommandManager.RemoveHandler(CommandName);
        CommandManager.RemoveHandler(SoftEngageCommand);
    }

    private void OnCommand(string command, string args) => MainWindow.Toggle();

    public void ToggleConfigUi() => ConfigWindow.Toggle();
    public void ToggleMainUi() => MainWindow.Toggle();
}
