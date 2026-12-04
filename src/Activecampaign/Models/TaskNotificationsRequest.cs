using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record TaskNotificationsRequest
{
    /// <summary>
    /// ID of task
    /// </summary>
    [JsonPropertyName("dealTask")]
    public required string DealTask
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Amount of time in minutes that a reminder will be sent to a task assignee ahead of task's due date.
    /// </summary>
    [JsonPropertyName("interval")]
    public required int Interval { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
