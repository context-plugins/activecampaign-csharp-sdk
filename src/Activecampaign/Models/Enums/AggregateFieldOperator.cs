using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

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
[JsonConverter(typeof(StringEnumConverter<AggregateFieldOperator>))]
public sealed class AggregateFieldOperator : OpenStringEnum<AggregateFieldOperator>
{
    private AggregateFieldOperator(string value) : base(value)
    {
    }

    public static readonly AggregateFieldOperator U003D = new("=");

    public static readonly AggregateFieldOperator U0021U003D = new("!=");

    public static readonly AggregateFieldOperator U003C = new("<");

    public static readonly AggregateFieldOperator U003E = new(">");

    public static readonly AggregateFieldOperator U003CU003D = new("<=");

    public static readonly AggregateFieldOperator U003EU003D = new(">=");

    public static readonly AggregateFieldOperator Between = new("between");

    public static readonly AggregateFieldOperator MostRecent = new("most_recent");

    public static readonly AggregateFieldOperator All = new("all");

    public static readonly AggregateFieldOperator Member = new("");

    public TResult Match<TResult>(Func<TResult> onU003D,
        Func<TResult> onU0021U003D,
        Func<TResult> onU003C,
        Func<TResult> onU003E,
        Func<TResult> onU003CU003D,
        Func<TResult> onU003EU003D,
        Func<TResult> onBetween,
        Func<TResult> onMostRecent,
        Func<TResult> onAll,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == U003D => onU003D(),
            _ when this == U0021U003D => onU0021U003D(),
            _ when this == U003C => onU003C(),
            _ when this == U003E => onU003E(),
            _ when this == U003CU003D => onU003CU003D(),
            _ when this == U003EU003D => onU003EU003D(),
            _ when this == Between => onBetween(),
            _ when this == MostRecent => onMostRecent(),
            _ when this == All => onAll(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onU003D,
        Action onU0021U003D,
        Action onU003C,
        Action onU003E,
        Action onU003CU003D,
        Action onU003EU003D,
        Action onBetween,
        Action onMostRecent,
        Action onAll,
        Action onMember,
        Action<string> otherwise)
    {
        if (this == U003D) onU003D();
        else if (this == U0021U003D) onU0021U003D();
        else if (this == U003C) onU003C();
        else if (this == U003E) onU003E();
        else if (this == U003CU003D) onU003CU003D();
        else if (this == U003EU003D) onU003EU003D();
        else if (this == Between) onBetween();
        else if (this == MostRecent) onMostRecent();
        else if (this == All) onAll();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
