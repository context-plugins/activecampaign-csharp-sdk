using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record TasktypeOutcomeRel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasktype_id")]
    public string? TasktypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome_id")]
    public string? OutcomeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("display_order")]
    public string? DisplayOrder { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_by")]
    public string? CreatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_utc_timestamp")]
    public string? CreatedUtcTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_by")]
    public JsonElement? UpdatedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_utc_timestamp")]
    public string? UpdatedUtcTimestamp { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("links")]
    public LinksTasktypeOutcomeRel? Links { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasktype")]
    public string? Tasktype { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outcome")]
    public string? Outcome { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy2 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TasktypeOutcomeRel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TasktypeId.ValueEquals(other.TasktypeId)
            && OutcomeId.ValueEquals(other.OutcomeId)
            && DisplayOrder.ValueEquals(other.DisplayOrder)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedUtcTimestamp.ValueEquals(other.CreatedUtcTimestamp)
            && UpdatedBy.ValueEquals(other.UpdatedBy)
            && UpdatedUtcTimestamp.ValueEquals(other.UpdatedUtcTimestamp)
            && Links.ValueEquals(other.Links)
            && Id.ValueEquals(other.Id)
            && Tasktype.ValueEquals(other.Tasktype)
            && Outcome.ValueEquals(other.Outcome)
            && CreatedBy2.ValueEquals(other.CreatedBy2)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TasktypeId);
        hash.AddValue(OutcomeId);
        hash.AddValue(DisplayOrder);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedUtcTimestamp);
        hash.AddValue(UpdatedBy);
        hash.AddValue(UpdatedUtcTimestamp);
        hash.AddValue(Links);
        hash.AddValue(Id);
        hash.AddValue(Tasktype);
        hash.AddValue(Outcome);
        hash.AddValue(CreatedBy2);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
