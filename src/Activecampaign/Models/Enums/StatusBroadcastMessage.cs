using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Current status of the broadcast
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusBroadcastMessage>))]
public sealed class StatusBroadcastMessage : OpenStringEnum<StatusBroadcastMessage>
{
    private StatusBroadcastMessage(string value) : base(value)
    {
    }

    public static readonly StatusBroadcastMessage Draft = new("draft");

    public static readonly StatusBroadcastMessage Scheduled = new("scheduled");

    public static readonly StatusBroadcastMessage Sent = new("sent");

    public static readonly StatusBroadcastMessage PendingReview = new("pending_review");

    public static readonly StatusBroadcastMessage Sending = new("sending");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onScheduled,
        Func<TResult> onSent,
        Func<TResult> onPendingReview,
        Func<TResult> onSending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Sent => onSent(),
            _ when this == PendingReview => onPendingReview(),
            _ when this == Sending => onSending(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onScheduled,
        Action onSent,
        Action onPendingReview,
        Action onSending,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Scheduled) onScheduled();
        else if (this == Sent) onSent();
        else if (this == PendingReview) onPendingReview();
        else if (this == Sending) onSending();
        else otherwise(Value);
    }
}
