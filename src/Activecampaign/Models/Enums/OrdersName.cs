using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrdersName>))]
public sealed class OrdersName : OpenStringEnum<OrdersName>
{
    private OrdersName(string value) : base(value)
    {
    }

    public static readonly OrdersName Desc = new("desc");

    public static readonly OrdersName Asc = new("asc");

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
