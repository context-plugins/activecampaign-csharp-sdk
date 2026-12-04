using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowExecutionStepReadDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonPropertyName("step")]
    public required FlowStepEdit Step
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status_reason")]
    public string? StatusReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_error")]
    public bool? HasError { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expire_on")]
    public DateTimeOffset? ExpireOn { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>WAITING_TO_START</c> - Waiting To Start</description></item>
    ///   <item><description><c>NOT_EXECUTED</c> - Not Executed</description></item>
    ///   <item><description><c>RUNNING</c> - Running</description></item>
    ///   <item><description><c>COMPLETED</c> - Completed</description></item>
    ///   <item><description><c>CANCELED</c> - Canceled</description></item>
    ///   <item><description><c>FAILED</c> - Failed</description></item>
    ///   <item><description><c>EXPIRED</c> - Expired</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public FlowExecutionStepReadDetailStatusEnum? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validation_failed_attempts")]
    [Minimum(0)]
    [Maximum(32767)]
    public int? ValidationFailedAttempts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("execution_result")]
    public JsonElement? ExecutionResult { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_data")]
    public JsonElement? RequestData { get; init; }

    [JsonPropertyName("messages")]
    public required IReadOnlyList<FlowExecutionStepWhatsAppMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status_triggered_by")]
    public int? StatusTriggeredBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status_last_change_on")]
    public DateTimeOffset? StatusLastChangeOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowExecutionStepReadDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Step.ValueEquals(other.Step)
            && StatusReason.ValueEquals(other.StatusReason)
            && HasError.ValueEquals(other.HasError)
            && ExpireOn.ValueEquals(other.ExpireOn)
            && Status.ValueEquals(other.Status)
            && ValidationFailedAttempts.ValueEquals(other.ValidationFailedAttempts)
            && ExecutionResult.ValueEquals(other.ExecutionResult)
            && RequestData.ValueEquals(other.RequestData)
            && Messages.ValueEquals(other.Messages)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && StatusTriggeredBy.ValueEquals(other.StatusTriggeredBy)
            && StatusLastChangeOn.ValueEquals(other.StatusLastChangeOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Step);
        hash.AddValue(StatusReason);
        hash.AddValue(HasError);
        hash.AddValue(ExpireOn);
        hash.AddValue(Status);
        hash.AddValue(ValidationFailedAttempts);
        hash.AddValue(ExecutionResult);
        hash.AddValue(RequestData);
        hash.AddValue(Messages);
        hash.AddValue(CreatedOn);
        hash.AddValue(StatusTriggeredBy);
        hash.AddValue(StatusLastChangeOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
