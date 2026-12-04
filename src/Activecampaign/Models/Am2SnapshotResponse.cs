using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record Am2SnapshotResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("source_account_id")]
    public required int SourceAccountId { get; init; }

    /// <summary>
    /// Snapshot status from the external AM2 system.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAm2SnapshotResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Internal snapshot creation status stored in our system. Possible values from CreateSnapshotStatusEnum. Fallbacks to "unknown" when no status is found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creation_status")]
    public CreationStatus? CreationStatus { get; init; }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When the snapshot was created. ISO 8601 date-time format (e.g. 2024-01-01T00:00:00+00:00).
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the snapshot was completed. ISO 8601 date-time format (e.g. 2024-01-01T00:00:00+00:00). Null when not yet completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completed_at")]
    public DateTimeOffset? CompletedAt { get; init; }
}
