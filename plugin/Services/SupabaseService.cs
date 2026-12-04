using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azem.Models;

namespace Azem.Services;

public sealed class SupabaseService : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault
    };

    private readonly Plugin plugin;
    private readonly HttpClient http = new();
    private readonly SemaphoreSlim gate = new(1, 1);

    public string? LastError { get; private set; }
    public bool IsSignedIn => !string.IsNullOrWhiteSpace(plugin.Configuration.AccessToken)
                              && plugin.Configuration.UserId != Guid.Empty
                              && !IsAccessTokenExpired(plugin.Configuration.AccessToken);

    public SupabaseService(Plugin plugin)
    {
        this.plugin = plugin;
        ApplyDefaultHeaders();
    }

    public void Dispose()
    {
        http.Dispose();
        gate.Dispose();
    }

    private void ApplyDefaultHeaders()
    {
        http.DefaultRequestHeaders.Clear();
        http.DefaultRequestHeaders.Add("apikey", plugin.Configuration.SupabasePublishableKey);
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private void SetBearer(string? token)
    {
        http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? new AuthenticationHeaderValue("Bearer", plugin.Configuration.SupabasePublishableKey)
            : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<bool> EnsureSignedInAsync()
    {
        await gate.WaitAsync().ConfigureAwait(false);
        try
        {
            return await EnsureSignedInUnlockedAsync().ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<bool> SignInAnonymouslyAsync()
    {
        await gate.WaitAsync().ConfigureAwait(false);
        try
        {
            LastError = null;
            ClearSessionUnlocked();
            return await SignInAnonymouslyUnlockedAsync().ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<bool> EnsureSignedInUnlockedAsync()
    {
        LastError = null;

        var access = plugin.Configuration.AccessToken;
        if (!string.IsNullOrWhiteSpace(access) && plugin.Configuration.UserId != Guid.Empty)
        {
            if (!IsAccessTokenExpired(access))
            {
                SetBearer(access);
                return true;
            }

            Plugin.Log.Information("Azem access token expired — refreshing.");
            if (await TryRefreshUnlockedAsync().ConfigureAwait(false))
                return true;

            ClearSessionUnlocked();
        }

        return await SignInAnonymouslyUnlockedAsync().ConfigureAwait(false);
    }

    private async Task<bool> TryRefreshUnlockedAsync()
    {
        var refresh = plugin.Configuration.RefreshToken;
        if (string.IsNullOrWhiteSpace(refresh))
            return false;

        SetBearer(plugin.Configuration.SupabasePublishableKey);

        using var content = new StringContent(
            JsonSerializer.Serialize(new { refresh_token = refresh }),
            Encoding.UTF8,
            "application/json");

        using var response = await http.PostAsync(
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/auth/v1/token?grant_type=refresh_token",
            content).ConfigureAwait(false);

        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            Plugin.Log.Warning($"Azem token refresh failed: {body}");
            return false;
        }

        return ApplySession(body, "refreshed session");
    }

    private async Task<bool> SignInAnonymouslyUnlockedAsync()
    {
        SetBearer(plugin.Configuration.SupabasePublishableKey);

        using var content = new StringContent(
            """{"data":{"display_name":"Adventurer"}}""",
            Encoding.UTF8,
            "application/json");

        using var response = await http.PostAsync(
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/auth/v1/signup",
            content).ConfigureAwait(false);

        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Sign-in failed ({(int)response.StatusCode}). Enable Anonymous sign-ins in Supabase Auth providers.";
            Plugin.Log.Warning($"Azem auth failed: {body}");
            return false;
        }

        return ApplySession(body, "signed in anonymously");
    }

    private bool ApplySession(string body, string logLabel)
    {
        var session = JsonSerializer.Deserialize<AuthSessionResponse>(body, JsonOptions);
        if (session?.AccessToken is null || session.User is null)
        {
            LastError = "Sign-in returned no session.";
            return false;
        }

        plugin.Configuration.AccessToken = session.AccessToken;
        plugin.Configuration.RefreshToken = session.RefreshToken ?? string.Empty;
        plugin.Configuration.UserId = session.User.Id;
        plugin.Configuration.Save();
        SetBearer(session.AccessToken);
        Plugin.Log.Information($"Azem {logLabel}.");
        return true;
    }

    private void ClearSessionUnlocked()
    {
        plugin.Configuration.AccessToken = string.Empty;
        plugin.Configuration.RefreshToken = string.Empty;
        plugin.Configuration.UserId = Guid.Empty;
        plugin.Configuration.Save();
        SetBearer(null);
    }

    public async Task<IReadOnlyList<PartyListing>> GetActivePartiesAsync()
    {
        LastError = null;
        SetBearer(plugin.Configuration.AccessToken ?? plugin.Configuration.SupabasePublishableKey);

        var url =
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/party_listings" +
            "?select=*&is_active=eq.true&order=created_at.desc&limit=50";

        using var response = await http.GetAsync(url).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Could not load parties ({(int)response.StatusCode}).";
            return [];
        }

        return JsonSerializer.Deserialize<List<PartyListing>>(body, JsonOptions) ?? [];
    }

    public async Task<IReadOnlyList<PlayerListing>> GetActivePlayersAsync()
    {
        LastError = null;
        SetBearer(plugin.Configuration.AccessToken ?? plugin.Configuration.SupabasePublishableKey);

        var url =
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/player_listings" +
            "?select=*&is_active=eq.true&order=created_at.desc&limit=50";

        using var response = await http.GetAsync(url).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Could not load players ({(int)response.StatusCode}).";
            return [];
        }

        return JsonSerializer.Deserialize<List<PlayerListing>>(body, JsonOptions) ?? [];
    }

    public async Task<IReadOnlyList<Guide>> GetGuidesAsync(string? fightId = null)
    {
        LastError = null;
        SetBearer(plugin.Configuration.AccessToken ?? plugin.Configuration.SupabasePublishableKey);

        var url =
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/guides" +
            "?select=*&is_hidden=eq.false&order=helpful_count.desc,created_at.desc&limit=80";
        if (!string.IsNullOrWhiteSpace(fightId))
            url += $"&fight_id=eq.{Uri.EscapeDataString(fightId)}";

        using var response = await http.GetAsync(url).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Could not load guides ({(int)response.StatusCode}).";
            return [];
        }

        return JsonSerializer.Deserialize<List<Guide>>(body, JsonOptions) ?? [];
    }

    public async Task<IReadOnlyList<AfterDutyReflection>> GetReflectionsAsync()
    {
        if (!await EnsureSignedInAsync().ConfigureAwait(false))
            return [];

        LastError = null;
        SetBearer(plugin.Configuration.AccessToken);

        var url =
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/after_duty_reflections" +
            $"?select=*&user_id=eq.{plugin.Configuration.UserId}&order=created_at.desc&limit=30";

        using var response = await http.GetAsync(url).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Could not load reflections ({(int)response.StatusCode}).";
            return [];
        }

        return JsonSerializer.Deserialize<List<AfterDutyReflection>>(body, JsonOptions) ?? [];
    }

    public async Task<PartyListing?> CreatePartyAsync(PartyListing draft)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (!await EnsureSignedInAsync().ConfigureAwait(false))
                return null;

            draft.HostId = plugin.Configuration.UserId;
            draft.IsActive = true;
            draft.ExpiresAt = DateTimeOffset.UtcNow.AddHours(4);

            var created = await PostAsync<PartyListing>("party_listings", draft).ConfigureAwait(false);
            if (created is not null || !IsAuthFailure(LastError))
                return created;

            await InvalidateSessionAsync().ConfigureAwait(false);
        }

        return null;
    }

    public async Task<PlayerListing?> CreatePlayerListingAsync(PlayerListing draft)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (!await EnsureSignedInAsync().ConfigureAwait(false))
                return null;

            draft.PlayerId = plugin.Configuration.UserId;
            draft.IsActive = true;
            draft.ExpiresAt = DateTimeOffset.UtcNow.AddHours(4);

            var created = await PostAsync<PlayerListing>("player_listings", draft).ConfigureAwait(false);
            if (created is not null || !IsAuthFailure(LastError))
                return created;

            await InvalidateSessionAsync().ConfigureAwait(false);
        }

        return null;
    }

    public async Task<Guide?> CreateGuideAsync(Guide draft)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (!await EnsureSignedInAsync().ConfigureAwait(false))
                return null;

            draft.AuthorId = plugin.Configuration.UserId;
            var created = await PostAsync<Guide>("guides", draft).ConfigureAwait(false);
            if (created is not null || !IsAuthFailure(LastError))
                return created;

            await InvalidateSessionAsync().ConfigureAwait(false);
        }

        return null;
    }

    public async Task<AfterDutyReflection?> CreateReflectionAsync(AfterDutyReflection draft)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (!await EnsureSignedInAsync().ConfigureAwait(false))
                return null;

            draft.UserId = plugin.Configuration.UserId;
            var created = await PostAsync<AfterDutyReflection>("after_duty_reflections", draft).ConfigureAwait(false);
            if (created is not null || !IsAuthFailure(LastError))
                return created;

            await InvalidateSessionAsync().ConfigureAwait(false);
        }

        return null;
    }

    public async Task<bool> DeactivatePartyAsync(Guid id)
    {
        if (!await EnsureSignedInAsync().ConfigureAwait(false))
            return false;

        return await CallDeactivateRpcAsync("deactivate_party_listing", id).ConfigureAwait(false);
    }

    public async Task<bool> DeactivatePlayerListingAsync(Guid id)
    {
        if (!await EnsureSignedInAsync().ConfigureAwait(false))
            return false;

        return await CallDeactivateRpcAsync("deactivate_player_listing", id).ConfigureAwait(false);
    }

    private async Task<bool> CallDeactivateRpcAsync(string fn, Guid id)
    {
        LastError = null;
        SetBearer(plugin.Configuration.AccessToken);

        var payload = JsonSerializer.Serialize(new { p_id = id });
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/rpc/{fn}")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        using var response = await http.SendAsync(request).ConfigureAwait(false);
        if (response.IsSuccessStatusCode)
            return true;

        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        LastError = TryExtractError(body) ?? $"Take-down failed ({(int)response.StatusCode}). Run SQL 005?";
        Plugin.Log.Warning($"Azem {fn} failed: {body}");
        return false;
    }

    public async Task<int?> VoteGuideHelpfulAsync(Guid guideId)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (!await EnsureSignedInAsync().ConfigureAwait(false))
                return null;

            LastError = null;
            SetBearer(plugin.Configuration.AccessToken);

            var payload = JsonSerializer.Serialize(new { p_guide_id = guideId });
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/rpc/vote_guide_helpful")
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };

            using var response = await http.SendAsync(request).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                if (int.TryParse(body.Trim(), out var count))
                    return count;
                return 0;
            }

            LastError = TryExtractError(body) ?? $"Vote failed ({(int)response.StatusCode}). Run migration 004?";
            if (!IsAuthFailure(LastError))
                return null;

            await InvalidateSessionAsync().ConfigureAwait(false);
        }

        return null;
    }

    public async Task<bool> SubmitReportAsync(string targetType, Guid targetId, string reason, string? details)
    {
        if (!await EnsureSignedInAsync().ConfigureAwait(false))
            return false;

        LastError = null;
        SetBearer(plugin.Configuration.AccessToken);

        var payload = JsonSerializer.Serialize(new
        {
            p_target_type = targetType,
            p_target_id = targetId,
            p_reason = reason,
            p_details = details
        });

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/rpc/submit_azem_report")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        using var response = await http.SendAsync(request).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            LastError = TryExtractError(body) ?? $"Report failed ({(int)response.StatusCode}). Run migration 004?";
            return false;
        }

        return true;
    }

    public async Task<bool> SubmitVibeCheckAsync(Guid partyListingId, bool tagsMatched)
    {
        if (!await EnsureSignedInAsync().ConfigureAwait(false))
            return false;

        LastError = null;
        SetBearer(plugin.Configuration.AccessToken);

        var payload = JsonSerializer.Serialize(new
        {
            p_party_listing_id = partyListingId,
            p_tags_matched = tagsMatched
        });

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/rpc/submit_vibe_check")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        using var response = await http.SendAsync(request).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            LastError = TryExtractError(body) ?? $"Vibe check failed ({(int)response.StatusCode}). Run migration 004?";
            return false;
        }

        return true;
    }

    private async Task InvalidateSessionAsync()
    {
        await gate.WaitAsync().ConfigureAwait(false);
        try
        {
            ClearSessionUnlocked();
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<T?> PostAsync<T>(string table, object payload)
    {
        LastError = null;
        SetBearer(plugin.Configuration.AccessToken);

        var json = JsonSerializer.Serialize(payload, WriteOptions);
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"{plugin.Configuration.SupabaseUrl.TrimEnd('/')}/rest/v1/{table}")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        request.Headers.Add("Prefer", "return=representation");

        using var response = await http.SendAsync(request).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            LastError = TryExtractError(body) ?? $"Create failed ({(int)response.StatusCode}).";
            Plugin.Log.Warning($"Azem create {table} failed: {body}");
            return default;
        }

        var rows = JsonSerializer.Deserialize<List<T>>(body, JsonOptions);
        return rows is { Count: > 0 } ? rows[0] : default;
    }

    private static bool IsAuthFailure(string? error)
    {
        if (string.IsNullOrWhiteSpace(error))
            return false;

        return error.Contains("jwt", StringComparison.OrdinalIgnoreCase)
               || error.Contains("expired", StringComparison.OrdinalIgnoreCase)
               || error.Contains("not authenticated", StringComparison.OrdinalIgnoreCase)
               || error.Contains("invalid claim", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsAccessTokenExpired(string? jwt, int skewSeconds = 60)
    {
        if (string.IsNullOrWhiteSpace(jwt))
            return true;

        try
        {
            var parts = jwt.Split('.');
            if (parts.Length < 2)
                return true;

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            switch (payload.Length % 4)
            {
                case 2: payload += "=="; break;
                case 3: payload += "="; break;
            }

            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("exp", out var exp))
                return true;

            var expires = DateTimeOffset.FromUnixTimeSeconds(exp.GetInt64());
            return DateTimeOffset.UtcNow >= expires.AddSeconds(-skewSeconds);
        }
        catch
        {
            return true;
        }
    }

    private static string? TryExtractError(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("msg", out var msg))
                return msg.GetString();
            if (doc.RootElement.TryGetProperty("message", out var message))
                return message.GetString();
            if (doc.RootElement.TryGetProperty("error_description", out var desc))
                return desc.GetString();
            if (doc.RootElement.TryGetProperty("error", out var err))
                return err.GetString();
        }
        catch
        {
            // ignore parse errors
        }

        return null;
    }
}
