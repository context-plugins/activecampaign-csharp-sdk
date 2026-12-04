using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record Am2CreateSnapshotRequest
{
    [JsonPropertyName("account_id")]
    public required int AccountId { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
