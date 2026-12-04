using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Deliverability>))]
public sealed class Deliverability : OpenStringEnum<Deliverability>
{
    private Deliverability(string value) : base(value)
    {
    }

    public static readonly Deliverability Delivered = new("delivered");

    public static readonly Deliverability Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onDelivered, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Delivered => onDelivered(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDelivered, Action onFailed, Action<string> otherwise)
    {
        if (this == Delivered) onDelivered();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
