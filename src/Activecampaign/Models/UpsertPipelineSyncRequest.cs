using System.Text.Json.Serialization;

namespace Activecampaign.Models;

public record UpsertPipelineSyncRequest
{
    [JsonPropertyName("sync_enabled")]
    public required bool? SyncEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target")]
    public UpsertPipelineSyncTargetRequest? Target { get; init; }
}
