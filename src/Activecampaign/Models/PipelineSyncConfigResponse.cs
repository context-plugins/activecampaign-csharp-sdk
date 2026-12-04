using System;
using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record PipelineSyncConfigResponse
{
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    [JsonPropertyName("sync_enabled")]
    public required bool SyncEnabled { get; init; }

    [JsonPropertyName("target")]
    public required PipelineSyncTargetResponse Target
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
