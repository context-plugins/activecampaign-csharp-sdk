using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusPartnersChildAccountSnapshotsApi>))]
public sealed class StatusPartnersChildAccountSnapshotsApi : OpenStringEnum<StatusPartnersChildAccountSnapshotsApi>
{
    private StatusPartnersChildAccountSnapshotsApi(string value) : base(value)
    {
    }

    public static readonly StatusPartnersChildAccountSnapshotsApi Failed = new("failed");

    public static readonly StatusPartnersChildAccountSnapshotsApi Success = new("success");

    public static readonly StatusPartnersChildAccountSnapshotsApi Cancelled = new("cancelled");

    public static readonly StatusPartnersChildAccountSnapshotsApi InProgress = new("in_progress");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onSuccess,
        Func<TResult> onCancelled,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Success => onSuccess(),
            _ when this == Cancelled => onCancelled(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onSuccess,
        Action onCancelled,
        Action onInProgress,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Success) onSuccess();
        else if (this == Cancelled) onCancelled();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
