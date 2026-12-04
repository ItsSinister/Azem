using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace Azem.Windows;

public class ConfigWindow : Window, IDisposable
{
    private readonly Plugin plugin;
    private readonly Configuration configuration;
    private string authStatus = string.Empty;

    public ConfigWindow(Plugin plugin) : base("Azem Settings###AzemConfig")
    {
        Flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoScrollbar |
                ImGuiWindowFlags.NoScrollWithMouse;

        Size = new Vector2(520, 320);
        SizeCondition = ImGuiCond.Always;
        this.plugin = plugin;
        configuration = plugin.Configuration;
    }

    public void Dispose() { }

    public override void PreDraw()
    {
        if (configuration.IsConfigWindowMovable)
            Flags &= ~ImGuiWindowFlags.NoMove;
        else
            Flags |= ImGuiWindowFlags.NoMove;
    }

    public override void Draw()
    {
        var explain = configuration.ExplainLikeImNew;
        if (ImGui.Checkbox("Explain like I'm new (default on)", ref explain))
        {
            configuration.ExplainLikeImNew = explain;
            configuration.Save();
        }

        var movable = configuration.IsConfigWindowMovable;
        if (ImGui.Checkbox("Movable settings window", ref movable))
        {
            configuration.IsConfigWindowMovable = movable;
            configuration.Save();
        }

        var openAfter = configuration.OpenAfterDutyOnClear;
        if (ImGui.Checkbox("Open After Duty coaching when you clear", ref openAfter))
        {
            configuration.OpenAfterDutyOnClear = openAfter;
            configuration.Save();
        }

        ImGui.Separator();
        ImGui.Text("Supabase");
        ImGui.TextWrapped("Publishable/anon key only. Never paste the secret/service_role key.");

        var url = configuration.SupabaseUrl;
        if (ImGui.InputText("Project URL", ref url, 256))
        {
            configuration.SupabaseUrl = url.Trim();
            configuration.Save();
        }

        var key = configuration.SupabasePublishableKey;
        if (ImGui.InputText("Publishable key", ref key, 512, ImGuiInputTextFlags.Password))
        {
            configuration.SupabasePublishableKey = key.Trim();
            configuration.Save();
        }

        ImGui.Spacing();
        ImGui.Text(plugin.Supabase.IsSignedIn
            ? $"Signed in as {configuration.UserId}"
            : "Not signed in");

        if (!string.IsNullOrEmpty(authStatus))
            ImGui.TextWrapped(authStatus);

        if (ImGui.Button("Sign in anonymously"))
        {
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                var ok = await plugin.Supabase.SignInAnonymouslyAsync();
                authStatus = ok
                    ? "Signed in."
                    : plugin.Supabase.LastError ?? "Sign-in failed. Enable Anonymous in Supabase Auth → Providers.";
            });
        }

        ImGui.SameLine();
        if (ImGui.Button("Sign out locally"))
        {
            configuration.AccessToken = string.Empty;
            configuration.RefreshToken = string.Empty;
            configuration.UserId = Guid.Empty;
            configuration.Save();
            authStatus = "Signed out on this PC.";
        }
    }
}
