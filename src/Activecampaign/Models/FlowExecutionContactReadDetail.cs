using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowExecutionContactReadDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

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

    /// <summary>
    /// The Flow Execution Steps that the Flow Execution Contact has.
    /// </summary>
    [JsonPropertyName("execution_steps")]
    public required IReadOnlyList<FlowExecutionStepReadDetail> ExecutionSteps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flow_execution")]
    public Guid? FlowExecution { get; init; }

    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    /// <summary>
    /// Details for the Flow
    /// </summary>
    [JsonPropertyName("flow")]
    public required FlowListRead Flow
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details for the Flow Version
    /// </summary>
    [JsonPropertyName("flow_version")]
    public required FlowVersionSimpleListRead FlowVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status_triggered_by")]
    public required SimpleUser StatusTriggeredBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status_last_change_on")]
    public required DateTimeOffset? StatusLastChangeOn { get; init; }

    [JsonPropertyName("inbox_contact_id")]
    public required Guid InboxContactId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_test")]
    public bool? IsTest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowExecutionContactReadDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Contact.ValueEquals(other.Contact)
            && Status.ValueEquals(other.Status)
            && ExecutionSteps.ValueEquals(other.ExecutionSteps)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && FlowExecution.ValueEquals(other.FlowExecution)
            && StatusReason.ValueEquals(other.StatusReason)
            && Flow.ValueEquals(other.Flow)
            && FlowVersion.ValueEquals(other.FlowVersion)
            && StatusTriggeredBy.ValueEquals(other.StatusTriggeredBy)
            && StatusLastChangeOn.ValueEquals(other.StatusLastChangeOn)
            && InboxContactId.ValueEquals(other.InboxContactId)
            && IsTest.ValueEquals(other.IsTest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Contact);
        hash.AddValue(Status);
        hash.AddValue(ExecutionSteps);
        hash.AddValue(CreatedOn);
        hash.AddValue(FlowExecution);
        hash.AddValue(StatusReason);
        hash.AddValue(Flow);
        hash.AddValue(FlowVersion);
        hash.AddValue(StatusTriggeredBy);
        hash.AddValue(StatusLastChangeOn);
        hash.AddValue(InboxContactId);
        hash.AddValue(IsTest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
