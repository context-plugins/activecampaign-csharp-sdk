using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>exact</c> - Exact</description></item>
///   <item><description><c>!exact</c> - Different</description></item>
///   <item><description><c>gte</c> - Gte</description></item>
///   <item><description><c>gt</c> - Gt</description></item>
///   <item><description><c>lte</c> - Lte</description></item>
///   <item><description><c>lt</c> - Lt</description></item>
///   <item><description><c>isnull</c> - Is Null</description></item>
///   <item><description><c>!isnull</c> - Not Null</description></item>
///   <item><description><c>icontains</c> - Contains</description></item>
///   <item><description><c>!icontains</c> - Not Contains</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonEnum>))]
public sealed class ComparisonEnum : OpenStringEnum<ComparisonEnum>
{
    private ComparisonEnum(string value) : base(value)
    {
    }

    public static readonly ComparisonEnum Exact = new("exact");

    public static readonly ComparisonEnum Exact2 = new("!exact");

    public static readonly ComparisonEnum Gte = new("gte");

    public static readonly ComparisonEnum Gt = new("gt");

    public static readonly ComparisonEnum Lte = new("lte");

    public static readonly ComparisonEnum Lt = new("lt");

    public static readonly ComparisonEnum Isnull = new("isnull");

    public static readonly ComparisonEnum Isnull2 = new("!isnull");

    public static readonly ComparisonEnum Icontains = new("icontains");

    public static readonly ComparisonEnum Icontains2 = new("!icontains");

    public TResult Match<TResult>(Func<TResult> onExact,
        Func<TResult> onExact2,
        Func<TResult> onGte,
        Func<TResult> onGt,
        Func<TResult> onLte,
        Func<TResult> onLt,
        Func<TResult> onIsnull,
        Func<TResult> onIsnull2,
        Func<TResult> onIcontains,
        Func<TResult> onIcontains2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ when this == Exact2 => onExact2(),
            _ when this == Gte => onGte(),
            _ when this == Gt => onGt(),
            _ when this == Lte => onLte(),
            _ when this == Lt => onLt(),
            _ when this == Isnull => onIsnull(),
            _ when this == Isnull2 => onIsnull2(),
            _ when this == Icontains => onIcontains(),
            _ when this == Icontains2 => onIcontains2(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact,
        Action onExact2,
        Action onGte,
        Action onGt,
        Action onLte,
        Action onLt,
        Action onIsnull,
        Action onIsnull2,
        Action onIcontains,
        Action onIcontains2,
        Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else if (this == Exact2) onExact2();
        else if (this == Gte) onGte();
        else if (this == Gt) onGt();
        else if (this == Lte) onLte();
        else if (this == Lt) onLt();
        else if (this == Isnull) onIsnull();
        else if (this == Isnull2) onIsnull2();
        else if (this == Icontains) onIcontains();
        else if (this == Icontains2) onIcontains2();
        else otherwise(Value);
    }
}
