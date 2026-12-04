using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// All possible operators for evaluating the field's value against the <c>value</c> field
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorFieldDo>))]
public sealed class OperatorFieldDo : OpenStringEnum<OperatorFieldDo>
{
    private OperatorFieldDo(string value) : base(value)
    {
    }

    public static readonly OperatorFieldDo U003D = new("=");

    public static readonly OperatorFieldDo U003C = new("<");

    public static readonly OperatorFieldDo U003E = new(">");

    public static readonly OperatorFieldDo U003CU003D = new("<=");

    public static readonly OperatorFieldDo U003EU003D = new(">=");

    public static readonly OperatorFieldDo U0021U003D = new("!=");

    public static readonly OperatorFieldDo StartsWith = new("starts with");

    public static readonly OperatorFieldDo DoesNotStartWith = new("does not start with");

    public static readonly OperatorFieldDo Contains = new("contains");

    public static readonly OperatorFieldDo DoesNotContain = new("does not contain");

    public static readonly OperatorFieldDo IsMember = new("is");

    public static readonly OperatorFieldDo IsNot = new("is not");

    public static readonly OperatorFieldDo IsInAny = new("is in any");

    public static readonly OperatorFieldDo MissingAtLeastOne = new("missing at least one");

    public static readonly OperatorFieldDo Empty = new("empty");

    public static readonly OperatorFieldDo NotEmpty = new("not empty");

    public static readonly OperatorFieldDo Empty2 = new("empty|=");

    public static readonly OperatorFieldDo Empty3 = new("empty|<");

    public static readonly OperatorFieldDo Empty4 = new("empty|<=");

    public static readonly OperatorFieldDo WildcardMatch = new("wildcard match");

    public static readonly OperatorFieldDo Any = new("any");

    public static readonly OperatorFieldDo NotPrevious = new("not_previous");

    public static readonly OperatorFieldDo Between = new("between");

    public static readonly OperatorFieldDo NotBetween = new("not between");

    public static readonly OperatorFieldDo All = new("all");

    public static readonly OperatorFieldDo None = new("none");

    public static readonly OperatorFieldDo Member = new("");

    public TResult Match<TResult>(Func<TResult> onU003D,
        Func<TResult> onU003C,
        Func<TResult> onU003E,
        Func<TResult> onU003CU003D,
        Func<TResult> onU003EU003D,
        Func<TResult> onU0021U003D,
        Func<TResult> onStartsWith,
        Func<TResult> onDoesNotStartWith,
        Func<TResult> onContains,
        Func<TResult> onDoesNotContain,
        Func<TResult> onIsMember,
        Func<TResult> onIsNot,
        Func<TResult> onIsInAny,
        Func<TResult> onMissingAtLeastOne,
        Func<TResult> onEmpty,
        Func<TResult> onNotEmpty,
        Func<TResult> onEmpty2,
        Func<TResult> onEmpty3,
        Func<TResult> onEmpty4,
        Func<TResult> onWildcardMatch,
        Func<TResult> onAny,
        Func<TResult> onNotPrevious,
        Func<TResult> onBetween,
        Func<TResult> onNotBetween,
        Func<TResult> onAll,
        Func<TResult> onNone,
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
            _ when this == StartsWith => onStartsWith(),
            _ when this == DoesNotStartWith => onDoesNotStartWith(),
            _ when this == Contains => onContains(),
            _ when this == DoesNotContain => onDoesNotContain(),
            _ when this == IsMember => onIsMember(),
            _ when this == IsNot => onIsNot(),
            _ when this == IsInAny => onIsInAny(),
            _ when this == MissingAtLeastOne => onMissingAtLeastOne(),
            _ when this == Empty => onEmpty(),
            _ when this == NotEmpty => onNotEmpty(),
            _ when this == Empty2 => onEmpty2(),
            _ when this == Empty3 => onEmpty3(),
            _ when this == Empty4 => onEmpty4(),
            _ when this == WildcardMatch => onWildcardMatch(),
            _ when this == Any => onAny(),
            _ when this == NotPrevious => onNotPrevious(),
            _ when this == Between => onBetween(),
            _ when this == NotBetween => onNotBetween(),
            _ when this == All => onAll(),
            _ when this == None => onNone(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onU003D,
        Action onU003C,
        Action onU003E,
        Action onU003CU003D,
        Action onU003EU003D,
        Action onU0021U003D,
        Action onStartsWith,
        Action onDoesNotStartWith,
        Action onContains,
        Action onDoesNotContain,
        Action onIsMember,
        Action onIsNot,
        Action onIsInAny,
        Action onMissingAtLeastOne,
        Action onEmpty,
        Action onNotEmpty,
        Action onEmpty2,
        Action onEmpty3,
        Action onEmpty4,
        Action onWildcardMatch,
        Action onAny,
        Action onNotPrevious,
        Action onBetween,
        Action onNotBetween,
        Action onAll,
        Action onNone,
        Action onMember,
        Action<string> otherwise)
    {
        if (this == U003D) onU003D();
        else if (this == U003C) onU003C();
        else if (this == U003E) onU003E();
        else if (this == U003CU003D) onU003CU003D();
        else if (this == U003EU003D) onU003EU003D();
        else if (this == U0021U003D) onU0021U003D();
        else if (this == StartsWith) onStartsWith();
        else if (this == DoesNotStartWith) onDoesNotStartWith();
        else if (this == Contains) onContains();
        else if (this == DoesNotContain) onDoesNotContain();
        else if (this == IsMember) onIsMember();
        else if (this == IsNot) onIsNot();
        else if (this == IsInAny) onIsInAny();
        else if (this == MissingAtLeastOne) onMissingAtLeastOne();
        else if (this == Empty) onEmpty();
        else if (this == NotEmpty) onNotEmpty();
        else if (this == Empty2) onEmpty2();
        else if (this == Empty3) onEmpty3();
        else if (this == Empty4) onEmpty4();
        else if (this == WildcardMatch) onWildcardMatch();
        else if (this == Any) onAny();
        else if (this == NotPrevious) onNotPrevious();
        else if (this == Between) onBetween();
        else if (this == NotBetween) onNotBetween();
        else if (this == All) onAll();
        else if (this == None) onNone();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
