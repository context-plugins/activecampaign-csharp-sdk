using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// The operator that combines the condition groups
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SegmentConditionGroupOperator>))]
public sealed class SegmentConditionGroupOperator : OpenStringEnum<SegmentConditionGroupOperator>
{
    private SegmentConditionGroupOperator(string value) : base(value)
    {
    }

    public static readonly SegmentConditionGroupOperator And = new("and");

    public static readonly SegmentConditionGroupOperator Or = new("or");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
