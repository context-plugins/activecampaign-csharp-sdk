using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Core.Validation.Attributes;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

/// <summary>
/// (Optional) AggregateDO allows for requiring a count of discrete matches against the simple (non-aggregate part of a) condition before the entire condition is considered satisfied.
/// </summary>
public record AggregateDo
{
    /// <summary>
    /// Compares the aggregate count of occurrences to the value of the <c>aggregate_field_value</c> field.
    /// Description of Values:
    /// * "" - Entire AggregateDO object will be ignored
    /// * "between" - Aggregate must be between <c>aggregate_field_start_value</c> and <c>aggregate_field_end_value</c>
    /// * "most_recent" - Only the most recent record of the given SourceObject type will be looked at.
    /// * "all" - All records of the given SourceObject type will considered.
    /// * "" - aggregation is ignored "aggregate_most_recent_field" is required if "most_recent" is used.
    /// * All other values relate directly to only the aggregate_field_value field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_operator")]
    public AggregateFieldOperator? AggregateFieldOperator { get; init; } = AggregateFieldOperator.Member;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_start_value")]
    public string? AggregateFieldStartValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_end_value")]
    public string? AggregateFieldEndValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_value")]
    public string? AggregateFieldValue { get; init; }

    /// <summary>
    /// Look for aggregations within the aggregate_field_time_within_value with units equal to this value.
    /// Not required if <c>aggregate_field_operator</c> is empty. If empty when <c>aggregate_field_operator</c> is not empty, "days" will be assumed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_time_within_unit")]
    public AggregateFieldTimeWithinUnit? AggregateFieldTimeWithinUnit { get; init; } = AggregateFieldTimeWithinUnit.Days;

    /// <summary>
    /// Number of aggregate_field_time_within_unit to look for aggregations within. Not required if <c>aggregate_field_operator</c> is empty. When <c>aggregate_field_operator</c> is not empty, value must be greater than 0 and less than or equal to the maximum value for the unit specified, which are as follows:
    /// * hours - 2160
    /// * days - 90
    /// * weeks - 13
    /// * months - 3
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_field_time_within_value")]
    [Maximum(2160)]
    public int? AggregateFieldTimeWithinValue { get; init; }

    /// <summary>
    /// Required if the aggregate objects is using the "most_recent" operator. This AggFieldDO defines the query logic that the most recent object must satisfy. When this field is present, the ConditionDO.fields attribute is used to specify the requirements prior to selecting the most recent record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregate_most_recent_field")]
    public AggFieldDo? AggregateMostRecentField { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
