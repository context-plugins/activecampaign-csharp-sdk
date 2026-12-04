using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Used to determine how the conditions should be conjoined with the segment conditions. Only required when OR'ing such that: `thisAdditionalCriteriaCondition or theSegmentConditions
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentRelationship>))]
public sealed class SegmentRelationship : OpenStringEnum<SegmentRelationship>
{
    private SegmentRelationship(string value) : base(value)
    {
    }

    public static readonly SegmentRelationship Or = new("or");

    public TResult Match<TResult>(Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onOr, Action<string> otherwise)
    {
        if (this == Or) onOr();
        else otherwise(Value);
    }
}
