using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrdersScore>))]
public sealed class OrdersScore : OpenStringEnum<OrdersScore>
{
    private OrdersScore(string value) : base(value)
    {
    }

    public static readonly OrdersScore Desc = new("desc");

    public static readonly OrdersScore Asc = new("asc");

    public TResult Match<TResult>(Func<TResult> onDesc, Func<TResult> onAsc, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Desc => onDesc(),
            _ when this == Asc => onAsc(),
            _ => otherwise(Value)
        };

    public void Match(Action onDesc, Action onAsc, Action<string> otherwise)
    {
        if (this == Desc) onDesc();
        else if (this == Asc) onAsc();
        else otherwise(Value);
    }
}
