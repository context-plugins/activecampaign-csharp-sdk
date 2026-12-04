using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Snapshot status from the external AM2 system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAm2SnapshotResponse>))]
public sealed class StatusAm2SnapshotResponse : OpenStringEnum<StatusAm2SnapshotResponse>
{
    private StatusAm2SnapshotResponse(string value) : base(value)
    {
    }

    public static readonly StatusAm2SnapshotResponse Failed = new("failed");

    public static readonly StatusAm2SnapshotResponse Success = new("success");

    public static readonly StatusAm2SnapshotResponse Cancelled = new("cancelled");

    public static readonly StatusAm2SnapshotResponse InProgress = new("in_progress");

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
