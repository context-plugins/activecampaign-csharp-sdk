using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusActivecampaignTemplatesApi>))]
public sealed class StatusActivecampaignTemplatesApi : OpenStringEnum<StatusActivecampaignTemplatesApi>
{
    private StatusActivecampaignTemplatesApi(string value) : base(value)
    {
    }

    public static readonly StatusActivecampaignTemplatesApi Approved = new("approved");

    public static readonly StatusActivecampaignTemplatesApi Deleted = new("deleted");

    public static readonly StatusActivecampaignTemplatesApi Disabled = new("disabled");

    public static readonly StatusActivecampaignTemplatesApi Draft = new("draft");

    public static readonly StatusActivecampaignTemplatesApi InAppeal = new("in_appeal");

    public static readonly StatusActivecampaignTemplatesApi Pending = new("pending");

    public static readonly StatusActivecampaignTemplatesApi PendingDeletion = new("pending_deletion");

    public static readonly StatusActivecampaignTemplatesApi Rejected = new("rejected");

    public static readonly StatusActivecampaignTemplatesApi Submitted = new("submitted");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onDeleted,
        Func<TResult> onDisabled,
        Func<TResult> onDraft,
        Func<TResult> onInAppeal,
        Func<TResult> onPending,
        Func<TResult> onPendingDeletion,
        Func<TResult> onRejected,
        Func<TResult> onSubmitted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Deleted => onDeleted(),
            _ when this == Disabled => onDisabled(),
            _ when this == Draft => onDraft(),
            _ when this == InAppeal => onInAppeal(),
            _ when this == Pending => onPending(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == Rejected => onRejected(),
            _ when this == Submitted => onSubmitted(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved,
        Action onDeleted,
        Action onDisabled,
        Action onDraft,
        Action onInAppeal,
        Action onPending,
        Action onPendingDeletion,
        Action onRejected,
        Action onSubmitted,
        Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Deleted) onDeleted();
        else if (this == Disabled) onDisabled();
        else if (this == Draft) onDraft();
        else if (this == InAppeal) onInAppeal();
        else if (this == Pending) onPending();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == Rejected) onRejected();
        else if (this == Submitted) onSubmitted();
        else otherwise(Value);
    }
}
