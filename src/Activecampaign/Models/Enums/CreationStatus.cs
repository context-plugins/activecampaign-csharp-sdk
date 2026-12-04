using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Internal snapshot creation status stored in our system. Possible values from CreateSnapshotStatusEnum. Fallbacks to "unknown" when no status is found.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CreationStatus>))]
public sealed class CreationStatus : OpenStringEnum<CreationStatus>
{
    private CreationStatus(string value) : base(value)
    {
    }

    public static readonly CreationStatus Failed = new("failed");

    public static readonly CreationStatus Success = new("success");

    public static readonly CreationStatus Cancelled = new("cancelled");

    public static readonly CreationStatus InProgress = new("in_progress");

    public static readonly CreationStatus Initialized = new("initialized");

    public static readonly CreationStatus Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onSuccess,
        Func<TResult> onCancelled,
        Func<TResult> onInProgress,
        Func<TResult> onInitialized,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Success => onSuccess(),
            _ when this == Cancelled => onCancelled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Initialized => onInitialized(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onSuccess,
        Action onCancelled,
        Action onInProgress,
        Action onInitialized,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Success) onSuccess();
        else if (this == Cancelled) onCancelled();
        else if (this == InProgress) onInProgress();
        else if (this == Initialized) onInitialized();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
