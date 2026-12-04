using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrderField>))]
public sealed class OrderField : OpenStringEnum<OrderField>
{
    private OrderField(string value) : base(value)
    {
    }

    public static readonly OrderField Name = new("name");

    public static readonly OrderField Phone = new("phone");

    public static readonly OrderField SentDate = new("sentDate");

    public static readonly OrderField Clicks = new("clicks");

    public static readonly OrderField Deliverability = new("deliverability");

    public static readonly OrderField OptOut = new("optOut");

    public static readonly OrderField Replies = new("replies");

    public TResult Match<TResult>(Func<TResult> onName,
        Func<TResult> onPhone,
        Func<TResult> onSentDate,
        Func<TResult> onClicks,
        Func<TResult> onDeliverability,
        Func<TResult> onOptOut,
        Func<TResult> onReplies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Name => onName(),
            _ when this == Phone => onPhone(),
            _ when this == SentDate => onSentDate(),
            _ when this == Clicks => onClicks(),
            _ when this == Deliverability => onDeliverability(),
            _ when this == OptOut => onOptOut(),
            _ when this == Replies => onReplies(),
            _ => otherwise(Value)
        };

    public void Match(Action onName,
        Action onPhone,
        Action onSentDate,
        Action onClicks,
        Action onDeliverability,
        Action onOptOut,
        Action onReplies,
        Action<string> otherwise)
    {
        if (this == Name) onName();
        else if (this == Phone) onPhone();
        else if (this == SentDate) onSentDate();
        else if (this == Clicks) onClicks();
        else if (this == Deliverability) onDeliverability();
        else if (this == OptOut) onOptOut();
        else if (this == Replies) onReplies();
        else otherwise(Value);
    }
}
