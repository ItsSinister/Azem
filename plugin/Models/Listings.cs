using System;
using System.Text.Json.Serialization;

namespace Azem.Models;

public sealed class PartyListing
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("host_id")]
    public Guid HostId { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("content_type")]
    public string ContentType { get; set; } = "alliance";

    [JsonPropertyName("fight_id")]
    public string FightId { get; set; } = string.Empty;

    [JsonPropertyName("roles_needed")]
    public string[] RolesNeeded { get; set; } = [];

    [JsonPropertyName("culture_tags")]
    public string[] CultureTags { get; set; } = [];

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; } = true;

    [JsonPropertyName("vibe_verified")]
    public bool VibeVerified { get; set; }

    [JsonPropertyName("is_mentor_host")]
    public bool IsMentorHost { get; set; }

    [JsonPropertyName("wall_note")]
    public string? WallNote { get; set; }

    [JsonPropertyName("teaching_promise")]
    public string? TeachingPromise { get; set; }

    [JsonPropertyName("demote_score")]
    public int DemoteScore { get; set; }

    [JsonPropertyName("is_hidden")]
    public bool IsHidden { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset ExpiresAt { get; set; }
}

public sealed class PlayerListing
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("player_id")]
    public Guid PlayerId { get; set; }

    [JsonPropertyName("content_type")]
    public string ContentType { get; set; } = "alliance";

    [JsonPropertyName("fight_id")]
    public string? FightId { get; set; }

    [JsonPropertyName("role_tags")]
    public string[] RoleTags { get; set; } = [];

    [JsonPropertyName("intent_tags")]
    public string[] IntentTags { get; set; } = [];

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; } = true;

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("expires_at")]
    public DateTimeOffset ExpiresAt { get; set; }
}

public sealed class AuthSessionResponse
{
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonPropertyName("user")]
    public AuthUser? User { get; set; }
}

public sealed class AuthUser
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("is_anonymous")]
    public bool IsAnonymous { get; set; }
}
