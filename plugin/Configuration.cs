using System;
using System.Collections.Generic;
using Azem.Models;
using Dalamud.Configuration;

namespace Azem;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 2;

    public bool ExplainLikeImNew { get; set; } = true;
    public bool IsConfigWindowMovable { get; set; } = true;

    /// <summary>Open Azem to After Duty when you clear (private coaching).</summary>
    public bool OpenAfterDutyOnClear { get; set; } = true;

    /// <summary>Supabase project URL, e.g. https://xxxx.supabase.co</summary>
    public string SupabaseUrl { get; set; } = SupabaseConfig.Url;

    /// <summary>Publishable/anon key only — never the secret/service_role key.</summary>
    public string SupabasePublishableKey { get; set; } = SupabaseConfig.PublishableKey;

    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public Guid UserId { get; set; } = Guid.Empty;

    /// <summary>Private local after-duty notes (also synced when signed in).</summary>
    public List<LocalReflection> LocalReflections { get; set; } = [];

    public void Save()
    {
        Plugin.PluginInterface.SavePluginConfig(this);
    }
}
