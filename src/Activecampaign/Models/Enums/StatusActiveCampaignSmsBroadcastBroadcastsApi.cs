using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Status of the broadcast. pending_review starts kicks off the broadcast to be sent
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActiveCampaignSmsBroadcastBroadcastsApi>))]
public sealed class StatusActiveCampaignSmsBroadcastBroadcastsApi : OpenStringEnum<StatusActiveCampaignSmsBroadcastBroadcastsApi>
{
    private StatusActiveCampaignSmsBroadcastBroadcastsApi(string value) : base(value)
    {
    }

    public static readonly StatusActiveCampaignSmsBroadcastBroadcastsApi Draft = new("draft");

    public static readonly StatusActiveCampaignSmsBroadcastBroadcastsApi PendingReview = new("pending_review");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onPendingReview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == PendingReview => onPendingReview(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPendingReview, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == PendingReview) onPendingReview();
        else otherwise(Value);
    }
}
