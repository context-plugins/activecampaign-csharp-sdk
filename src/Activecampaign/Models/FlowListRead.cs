using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowListRead
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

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
    [JsonPropertyName("needs_update")]
    public bool? NeedsUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_completion_time")]
    public string? AvgCompletionTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_version")]
    public Guid? CurrentVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_template")]
    public bool? IsTemplate { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("test_version")]
    public Guid? TestVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upgrade_version")]
    public Guid? UpgradeVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("legacy_version")]
    public Guid? LegacyVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowListRead? other)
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
            && NumContacts.ValueEquals(other.NumContacts)
            && Expired.ValueEquals(other.Expired)
            && Running.ValueEquals(other.Running)
            && Completed.ValueEquals(other.Completed)
            && Canceled.ValueEquals(other.Canceled)
            && Failed.ValueEquals(other.Failed)
            && NeedsUpdate.ValueEquals(other.NeedsUpdate)
            && AvgCompletionTime.ValueEquals(other.AvgCompletionTime)
            && CurrentVersion.ValueEquals(other.CurrentVersion)
            && IsTemplate.ValueEquals(other.IsTemplate)
            && TriggerType.ValueEquals(other.TriggerType)
            && TriggerConfig.ValueEquals(other.TriggerConfig)
            && TestVersion.ValueEquals(other.TestVersion)
            && UpgradeVersion.ValueEquals(other.UpgradeVersion)
            && LegacyVersion.ValueEquals(other.LegacyVersion)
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
        hash.AddValue(NumContacts);
        hash.AddValue(Expired);
        hash.AddValue(Running);
        hash.AddValue(Completed);
        hash.AddValue(Canceled);
        hash.AddValue(Failed);
        hash.AddValue(NeedsUpdate);
        hash.AddValue(AvgCompletionTime);
        hash.AddValue(CurrentVersion);
        hash.AddValue(IsTemplate);
        hash.AddValue(TriggerType);
        hash.AddValue(TriggerConfig);
        hash.AddValue(TestVersion);
        hash.AddValue(UpgradeVersion);
        hash.AddValue(LegacyVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
