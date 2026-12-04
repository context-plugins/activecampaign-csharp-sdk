using System;
using System.Text.Json.Serialization;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record AccountCloningStatusResponse
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("workflow_id")]
    public required string WorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reseller_id")]
    public required int ResellerId { get; init; }

    [JsonPropertyName("target_account")]
    public required string TargetAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source_account")]
    public required string SourceAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("target_account_id")]
    public required int TargetAccountId { get; init; }

    [JsonPropertyName("source_account_id")]
    public required int SourceAccountId { get; init; }

    [JsonPropertyName("started_at")]
    public required DateTimeOffset StartedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonPropertyName("status")]
    public required StatusPartnersChildAccountSnapshotsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_id")]
    public int? SnapshotId { get; init; }
}
