using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrdersSearch>))]
public sealed class OrdersSearch : OpenStringEnum<OrdersSearch>
{
    private OrdersSearch(string value) : base(value)
    {
    }

    public static readonly OrdersSearch Weight = new("weight");

    public static readonly OrdersSearch Asc = new("asc");

    public static readonly OrdersSearch Desc = new("desc");

    public TResult Match<TResult>(Func<TResult> onWeight,
        Func<TResult> onAsc,
        Func<TResult> onDesc,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Weight => onWeight(),
            _ when this == Asc => onAsc(),
            _ when this == Desc => onDesc(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeight, Action onAsc, Action onDesc, Action<string> otherwise)
    {
        if (this == Weight) onWeight();
        else if (this == Asc) onAsc();
        else if (this == Desc) onDesc();
        else otherwise(Value);
    }
}
