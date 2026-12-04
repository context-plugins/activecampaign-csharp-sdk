using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowSimpleRead
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    [MaxLength(100)]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("created_by")]
    public required SimpleUser CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_on")]
    public DateTimeOffset? CreatedOn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_active")]
    public bool? IsActive { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>DRAFT</c> - Draft</description></item>
    ///   <item><description><c>PUBLISHED</c> - Published</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public FlowStatusEnum? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_legacy")]
    public bool? IsLegacy { get; init; }

    [JsonPropertyName("channel")]
    public required SimpleChannel Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flow_execution_variables")]
    public IReadOnlyList<string>? FlowExecutionVariables { get; init; }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>INBOUND_ANY_MESSAGE</c> - Inbound Any Message</description></item>
    ///   <item><description><c>INBOUND_SPECIFIC_MESSAGE</c> - Inbound Specific Message</description></item>
    ///   <item><description><c>OUTBOUND_CAMPAIGN_API</c> - Outbound Campaign Api</description></item>
    ///   <item><description><c>OUTBOUND_CAMPAIGN_CSV</c> - Outbound Campaign Csv</description></item>
    ///   <item><description><c>OUTBOUND_CAMPAIGN_SEGMENT</c> - Outbound Campaign Segment</description></item>
    ///   <item><description><c>OUTBOUND_ANY</c> - Outbound Any</description></item>
    ///   <item><description><c>META_C2WA</c> - Meta C2Wa</description></item>
    ///   <item><description><c>INTEGRATIONS_HUBSPOT</c> - Integrations Hubspot</description></item>
    ///   <item><description><c>INTEGRATIONS_ZAPIER</c> - Integrations Zapier</description></item>
    ///   <item><description><c>FROM_FLOW</c> - From Flow</description></item>
    ///   <item><description><c>CSAT</c> - Csat</description></item>
    ///   <item><description><c>OTHER</c> - Other</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("trigger_type")]
    public required TriggerTypeEnum TriggerType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger_config")]
    public JsonElement? TriggerConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowSimpleRead? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedOn.ValueEquals(other.CreatedOn)
            && IsActive.ValueEquals(other.IsActive)
            && Status.ValueEquals(other.Status)
            && IsLegacy.ValueEquals(other.IsLegacy)
            && Channel.ValueEquals(other.Channel)
            && FlowExecutionVariables.ValueEquals(other.FlowExecutionVariables)
            && TriggerType.ValueEquals(other.TriggerType)
            && TriggerConfig.ValueEquals(other.TriggerConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedOn);
        hash.AddValue(IsActive);
        hash.AddValue(Status);
        hash.AddValue(IsLegacy);
        hash.AddValue(Channel);
        hash.AddValue(FlowExecutionVariables);
        hash.AddValue(TriggerType);
        hash.AddValue(TriggerConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
