using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Look for aggregations within the aggregate_field_time_within_value with units equal to this value.
/// Not required if <c>aggregate_field_operator</c> is empty. If empty when <c>aggregate_field_operator</c> is not empty, "days" will be assumed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregateFieldTimeWithinUnit>))]
public sealed class AggregateFieldTimeWithinUnit : OpenStringEnum<AggregateFieldTimeWithinUnit>
{
    private AggregateFieldTimeWithinUnit(string value) : base(value)
    {
    }

    public static readonly AggregateFieldTimeWithinUnit Hours = new("hours");

    public static readonly AggregateFieldTimeWithinUnit Days = new("days");

    public static readonly AggregateFieldTimeWithinUnit Weeks = new("weeks");

    public static readonly AggregateFieldTimeWithinUnit Months = new("months");

    public static readonly AggregateFieldTimeWithinUnit Member = new("");

    public TResult Match<TResult>(Func<TResult> onHours,
        Func<TResult> onDays,
        Func<TResult> onWeeks,
        Func<TResult> onMonths,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hours => onHours(),
            _ when this == Days => onDays(),
            _ when this == Weeks => onWeeks(),
            _ when this == Months => onMonths(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onHours,
        Action onDays,
        Action onWeeks,
        Action onMonths,
        Action onMember,
        Action<string> otherwise)
    {
        if (this == Hours) onHours();
        else if (this == Days) onDays();
        else if (this == Weeks) onWeeks();
        else if (this == Months) onMonths();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
