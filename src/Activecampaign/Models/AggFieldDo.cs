using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

/// <summary>
/// Required if the aggregate objects is using the "most_recent" operator. This AggFieldDO defines the query logic that the most recent object must satisfy. When this field is present, the ConditionDO.fields attribute is used to specify the requirements prior to selecting the most recent record.
/// </summary>
public record AggFieldDo
{
    /// <summary>
    /// Value the <c>name</c> field's value should be evaluated against. Sometimes optional based on <c>operator</c>
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("data_type")]
    public required DataTypeEnum DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Field whose value will be evaluated
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("operator")]
    public required OperatorAggFieldDo Operator
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
