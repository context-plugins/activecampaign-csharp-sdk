using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>draft</c> - Draft</description></item>
///   <item><description><c>approved</c> - Approved</description></item>
///   <item><description><c>in_appeal</c> - In Appeal</description></item>
///   <item><description><c>pending</c> - Pending</description></item>
///   <item><description><c>rejected</c> - Rejected</description></item>
///   <item><description><c>pending_deletion</c> - Pending Deletion</description></item>
///   <item><description><c>deleted</c> - Deleted</description></item>
///   <item><description><c>disabled</c> - Disabled</description></item>
///   <item><description><c>submitted</c> - Submitted</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WhatsAppTemplateStatusEnum>))]
public sealed class WhatsAppTemplateStatusEnum : OpenStringEnum<WhatsAppTemplateStatusEnum>
{
    private WhatsAppTemplateStatusEnum(string value) : base(value)
    {
    }

    public static readonly WhatsAppTemplateStatusEnum Draft = new("draft");

    public static readonly WhatsAppTemplateStatusEnum Approved = new("approved");

    public static readonly WhatsAppTemplateStatusEnum InAppeal = new("in_appeal");

    public static readonly WhatsAppTemplateStatusEnum Pending = new("pending");

    public static readonly WhatsAppTemplateStatusEnum Rejected = new("rejected");

    public static readonly WhatsAppTemplateStatusEnum PendingDeletion = new("pending_deletion");

    public static readonly WhatsAppTemplateStatusEnum Deleted = new("deleted");

    public static readonly WhatsAppTemplateStatusEnum Disabled = new("disabled");

    public static readonly WhatsAppTemplateStatusEnum Submitted = new("submitted");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onApproved,
        Func<TResult> onInAppeal,
        Func<TResult> onPending,
        Func<TResult> onRejected,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeleted,
        Func<TResult> onDisabled,
        Func<TResult> onSubmitted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Approved => onApproved(),
            _ when this == InAppeal => onInAppeal(),
            _ when this == Pending => onPending(),
            _ when this == Rejected => onRejected(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Deleted => onDeleted(),
            _ when this == Disabled => onDisabled(),
            _ when this == Submitted => onSubmitted(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onApproved,
        Action onInAppeal,
        Action onPending,
        Action onRejected,
        Action onPendingDeletion,
        Action onDeleted,
        Action onDisabled,
        Action onSubmitted,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Approved) onApproved();
        else if (this == InAppeal) onInAppeal();
        else if (this == Pending) onPending();
        else if (this == Rejected) onRejected();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Deleted) onDeleted();
        else if (this == Disabled) onDisabled();
        else if (this == Submitted) onSubmitted();
        else otherwise(Value);
    }
}
