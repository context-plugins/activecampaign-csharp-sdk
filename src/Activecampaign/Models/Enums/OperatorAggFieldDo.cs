using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OperatorAggFieldDo>))]
public sealed class OperatorAggFieldDo : OpenStringEnum<OperatorAggFieldDo>
{
    private OperatorAggFieldDo(string value) : base(value)
    {
    }

    public static readonly OperatorAggFieldDo U003D = new("=");

    public static readonly OperatorAggFieldDo U003C = new("<");

    public static readonly OperatorAggFieldDo U003E = new(">");

    public static readonly OperatorAggFieldDo U003CU003D = new("<=");

    public static readonly OperatorAggFieldDo U003EU003D = new(">=");

    public static readonly OperatorAggFieldDo U0021U003D = new("!=");

    public static readonly OperatorAggFieldDo Contains = new("contains");

    public static readonly OperatorAggFieldDo DoesNotContain = new("does not contain");

    public static readonly OperatorAggFieldDo IsMember = new("is");

    public static readonly OperatorAggFieldDo IsNot = new("is not");

    public static readonly OperatorAggFieldDo NotEmpty = new("not empty");

    public static readonly OperatorAggFieldDo Empty = new("empty");

    public static readonly OperatorAggFieldDo WildcardMatch = new("wildcard match");

    public static readonly OperatorAggFieldDo AggregateOf = new("aggregate of");

    public static readonly OperatorAggFieldDo Member = new("");

    public TResult Match<TResult>(Func<TResult> onU003D,
        Func<TResult> onU003C,
        Func<TResult> onU003E,
        Func<TResult> onU003CU003D,
        Func<TResult> onU003EU003D,
        Func<TResult> onU0021U003D,
        Func<TResult> onContains,
        Func<TResult> onDoesNotContain,
        Func<TResult> onIsMember,
        Func<TResult> onIsNot,
        Func<TResult> onNotEmpty,
        Func<TResult> onEmpty,
        Func<TResult> onWildcardMatch,
        Func<TResult> onAggregateOf,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == U003D => onU003D(),
            _ when this == U003C => onU003C(),
            _ when this == U003E => onU003E(),
            _ when this == U003CU003D => onU003CU003D(),
            _ when this == U003EU003D => onU003EU003D(),
            _ when this == U0021U003D => onU0021U003D(),
            _ when this == Contains => onContains(),
            _ when this == DoesNotContain => onDoesNotContain(),
            _ when this == IsMember => onIsMember(),
            _ when this == IsNot => onIsNot(),
            _ when this == NotEmpty => onNotEmpty(),
            _ when this == Empty => onEmpty(),
            _ when this == WildcardMatch => onWildcardMatch(),
            _ when this == AggregateOf => onAggregateOf(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onU003D,
        Action onU003C,
        Action onU003E,
        Action onU003CU003D,
        Action onU003EU003D,
        Action onU0021U003D,
        Action onContains,
        Action onDoesNotContain,
        Action onIsMember,
        Action onIsNot,
        Action onNotEmpty,
        Action onEmpty,
        Action onWildcardMatch,
        Action onAggregateOf,
        Action onMember,
        Action<string> otherwise)
    {
        if (this == U003D) onU003D();
        else if (this == U003C) onU003C();
        else if (this == U003E) onU003E();
        else if (this == U003CU003D) onU003CU003D();
        else if (this == U003EU003D) onU003EU003D();
        else if (this == U0021U003D) onU0021U003D();
        else if (this == Contains) onContains();
        else if (this == DoesNotContain) onDoesNotContain();
        else if (this == IsMember) onIsMember();
        else if (this == IsNot) onIsNot();
        else if (this == NotEmpty) onNotEmpty();
        else if (this == Empty) onEmpty();
        else if (this == WildcardMatch) onWildcardMatch();
        else if (this == AggregateOf) onAggregateOf();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
