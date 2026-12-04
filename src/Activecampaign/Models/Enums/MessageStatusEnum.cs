using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>new</c> - New</description></item>
///   <item><description><c>retry</c> - Retry</description></item>
///   <item><description><c>accepted</c> - Accepted</description></item>
///   <item><description><c>sending</c> - Sending</description></item>
///   <item><description><c>sent</c> - Sent</description></item>
///   <item><description><c>receiving</c> - Receiving</description></item>
///   <item><description><c>received</c> - Received</description></item>
///   <item><description><c>delivered</c> - Delivered</description></item>
///   <item><description><c>undelivered</c> - Undelivered</description></item>
///   <item><description><c>failed</c> - Failed</description></item>
///   <item><description><c>read</c> - Read</description></item>
///   <item><description><c>deleted</c> - Deleted</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageStatusEnum>))]
public sealed class MessageStatusEnum : OpenStringEnum<MessageStatusEnum>
{
    private MessageStatusEnum(string value) : base(value)
    {
    }

    public static readonly MessageStatusEnum New = new("new");

    public static readonly MessageStatusEnum Retry = new("retry");

    public static readonly MessageStatusEnum Accepted = new("accepted");

    public static readonly MessageStatusEnum Sending = new("sending");

    public static readonly MessageStatusEnum Sent = new("sent");

    public static readonly MessageStatusEnum Receiving = new("receiving");

    public static readonly MessageStatusEnum Received = new("received");

    public static readonly MessageStatusEnum Delivered = new("delivered");

    public static readonly MessageStatusEnum Undelivered = new("undelivered");

    public static readonly MessageStatusEnum Failed = new("failed");

    public static readonly MessageStatusEnum Read = new("read");

    public static readonly MessageStatusEnum Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onRetry,
        Func<TResult> onAccepted,
        Func<TResult> onSending,
        Func<TResult> onSent,
        Func<TResult> onReceiving,
        Func<TResult> onReceived,
        Func<TResult> onDelivered,
        Func<TResult> onUndelivered,
        Func<TResult> onFailed,
        Func<TResult> onRead,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Retry => onRetry(),
            _ when this == Accepted => onAccepted(),
            _ when this == Sending => onSending(),
            _ when this == Sent => onSent(),
            _ when this == Receiving => onReceiving(),
            _ when this == Received => onReceived(),
            _ when this == Delivered => onDelivered(),
            _ when this == Undelivered => onUndelivered(),
            _ when this == Failed => onFailed(),
            _ when this == Read => onRead(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onRetry,
        Action onAccepted,
        Action onSending,
        Action onSent,
        Action onReceiving,
        Action onReceived,
        Action onDelivered,
        Action onUndelivered,
        Action onFailed,
        Action onRead,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Retry) onRetry();
        else if (this == Accepted) onAccepted();
        else if (this == Sending) onSending();
        else if (this == Sent) onSent();
        else if (this == Receiving) onReceiving();
        else if (this == Received) onReceived();
        else if (this == Delivered) onDelivered();
        else if (this == Undelivered) onUndelivered();
        else if (this == Failed) onFailed();
        else if (this == Read) onRead();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
