using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.AnyOf;

namespace Activecampaign.Models;

public record ProfileResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("reseller_id")]
    public required int ResellerId { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonPropertyName("assigned_accounts_count")]
    public required int AssignedAccountsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assigned_accounts")]
    public AssignedAccounts? AssignedAccounts { get; init; }
}
