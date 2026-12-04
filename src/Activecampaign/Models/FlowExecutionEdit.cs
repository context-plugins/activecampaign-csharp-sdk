using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowExecutionEdit
{
    /// <summary>
    /// The status of the Flow Execution.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>FILTERS</c> - Filters</description></item>
    ///   <item><description><c>LIST</c> - List</description></item>
    ///   <item><description><c>ALL</c> - All</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("execute_for")]
    public required FlowExecutionExecuteForEnum ExecuteFor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_priority")]
    public bool? HasPriority { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flow_execution_variables")]
    public JsonElement? FlowExecutionVariables { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_on")]
    public DateTimeOffset? StartOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("num_contacts")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? NumContacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expired")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? Expired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("running")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? Running { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completed")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? Completed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canceled")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? Canceled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    [Minimum(0)]
    [Maximum(2147483647)]
    public int? Failed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_completion_time")]
    public string? AvgCompletionTime { get; init; }

    [JsonPropertyName("status_reason")]
    public required string? StatusReason { get; init; }

    [JsonPropertyName("status_triggered_by")]
    public required int? StatusTriggeredBy { get; init; }

    [JsonPropertyName("status_last_change_on")]
    public required DateTimeOffset? StatusLastChangeOn { get; init; }

    /// <summary>
    /// The filters to use to get the Contacts that the Flow Execution will run for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_filters")]
    public IReadOnlyList<FlowExecutionContactFilterEdit>? ContactFilters { get; init; }

    /// <summary>
    /// The list of Contacts that the Flow Execution will run for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_list")]
    public IReadOnlyList<PatchedContactEdit>? ContactList { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>HUBSPOT</c> - Hubspot</description></item>
    ///   <item><description><c>API</c> - Api</description></item>
    ///   <item><description><c>FRONTEND</c> - Frontend</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public FlowExecutionEditSourceEnum? Source { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_hidden")]
    public bool? IsHidden { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowExecutionEdit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && ExecuteFor.ValueEquals(other.ExecuteFor)
            && Id.ValueEquals(other.Id)
            && HasPriority.ValueEquals(other.HasPriority)
            && FlowExecutionVariables.ValueEquals(other.FlowExecutionVariables)
            && StartOn.ValueEquals(other.StartOn)
            && NumContacts.ValueEquals(other.NumContacts)
            && Expired.ValueEquals(other.Expired)
            && Running.ValueEquals(other.Running)
            && Completed.ValueEquals(other.Completed)
            && Canceled.ValueEquals(other.Canceled)
            && Failed.ValueEquals(other.Failed)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && AvgCompletionTime.ValueEquals(other.AvgCompletionTime)
            && StatusReason.ValueEquals(other.StatusReason)
            && StatusTriggeredBy.ValueEquals(other.StatusTriggeredBy)
            && StatusLastChangeOn.ValueEquals(other.StatusLastChangeOn)
            && ContactFilters.ValueEquals(other.ContactFilters)
            && ContactList.ValueEquals(other.ContactList)
            && Source.ValueEquals(other.Source)
            && IsHidden.ValueEquals(other.IsHidden)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(ExecuteFor);
        hash.AddValue(Id);
        hash.AddValue(HasPriority);
        hash.AddValue(FlowExecutionVariables);
        hash.AddValue(StartOn);
        hash.AddValue(NumContacts);
        hash.AddValue(Expired);
        hash.AddValue(Running);
        hash.AddValue(Completed);
        hash.AddValue(Canceled);
        hash.AddValue(Failed);
        hash.AddValue(CreatedOn);
        hash.AddValue(AvgCompletionTime);
        hash.AddValue(StatusReason);
        hash.AddValue(StatusTriggeredBy);
        hash.AddValue(StatusLastChangeOn);
        hash.AddValue(ContactFilters);
        hash.AddValue(ContactList);
        hash.AddValue(Source);
        hash.AddValue(IsHidden);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
