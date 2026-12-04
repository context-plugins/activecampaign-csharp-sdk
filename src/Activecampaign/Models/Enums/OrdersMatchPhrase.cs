using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrdersMatchPhrase>))]
public sealed class OrdersMatchPhrase : OpenStringEnum<OrdersMatchPhrase>
{
    private OrdersMatchPhrase(string value) : base(value)
    {
    }

    public static readonly OrdersMatchPhrase Desc = new("'DESC'");

    public static readonly OrdersMatchPhrase Asc = new("'ASC'");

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
