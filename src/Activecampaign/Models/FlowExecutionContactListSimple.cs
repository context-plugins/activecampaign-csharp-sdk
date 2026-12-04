using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowExecutionContactListSimple
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The Contact that the Flow Execution Contact is for.
    /// </summary>
    [JsonPropertyName("contact")]
    public required ContactReadSimple Contact
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>READY</c> - Ready</description></item>
    ///   <item><description><c>RUNNING</c> - Running</description></item>
    ///   <item><description><c>COMPLETED</c> - Completed</description></item>
    ///   <item><description><c>CANCELED</c> - Canceled</description></item>
    ///   <item><description><c>EXPIRED</c> - Expired</description></item>
    ///   <item><description><c>FAILED</c> - Failed</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public FlowExecutionContactStatusEnum? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_test")]
    public bool? IsTest { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flow_version")]
    public Guid? FlowVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flow")]
    public Guid? Flow { get; init; }

    /// <summary>
    /// The name of the Flow that the Flow Execution Contact is for.
    /// </summary>
    [JsonPropertyName("flow_name")]
    public required string FlowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
