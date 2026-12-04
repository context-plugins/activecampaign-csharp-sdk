using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record PipelineResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sync_enabled")]
    public required bool SyncEnabled { get; init; }

    [JsonPropertyName("synced_accounts_count")]
    public required int SyncedAccountsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_synced_at")]
    public DateTimeOffset? LastSyncedAt { get; init; }

    [JsonPropertyName("last_synced_status")]
    public required string LastSyncedStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_synced_error")]
    public string? LastSyncedError { get; init; }
}
