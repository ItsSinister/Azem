using System;
using System.Text.Json.Serialization;

namespace Azem.Models;

public sealed class Guide
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("author_id")]
    public Guid AuthorId { get; set; }

    [JsonPropertyName("fight_id")]
    public string FightId { get; set; } = string.Empty;

    [JsonPropertyName("role")]
    public string Role { get; set; } = "any";

    [JsonPropertyName("guide_type")]
    public string GuideType { get; set; } = "text";

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public string? Body { get; set; }

    [JsonPropertyName("external_url")]
    public string? ExternalUrl { get; set; }

    [JsonPropertyName("creator_credit")]
    public string? CreatorCredit { get; set; }

    [JsonPropertyName("helpful_count")]
    public int HelpfulCount { get; set; }

    [JsonPropertyName("is_hidden")]
    public bool IsHidden { get; set; }

    [JsonPropertyName("needs_update")]
    public bool NeedsUpdate { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class AfterDutyReflection
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("user_id")]
    public Guid UserId { get; set; }

    [JsonPropertyName("fight_id")]
    public string? FightId { get; set; }

    [JsonPropertyName("content_type")]
    public string? ContentType { get; set; }

    [JsonPropertyName("pride_tags")]
    public string[] PrideTags { get; set; } = [];

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
}
