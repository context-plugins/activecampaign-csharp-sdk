using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record ChildAccountsProduct
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addon")]
    public bool? Addon { get; init; }

    [JsonPropertyName("code")]
    public required string Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("tier")]
    public required string Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    [JsonPropertyName("entitlements")]
    public required Entitlements Entitlements
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
