using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status InProgress = new("in_progress");

    public static readonly Status Error = new("error");

    public static readonly Status Success = new("success");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onError,
        Func<TResult> onSuccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Error => onError(),
            _ when this == Success => onSuccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onError, Action onSuccess, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Error) onError();
        else if (this == Success) onSuccess();
        else otherwise(Value);
    }
}
