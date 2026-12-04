using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SyncEvery>))]
public sealed class SyncEvery : OpenStringEnum<SyncEvery>
{
    private SyncEvery(string value) : base(value)
    {
    }

    public static readonly SyncEvery Never = new("never");

    public static readonly SyncEvery Hour = new("hour");

    public static readonly SyncEvery Day = new("day");

    public TResult Match<TResult>(Func<TResult> onNever,
        Func<TResult> onHour,
        Func<TResult> onDay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Never => onNever(),
            _ when this == Hour => onHour(),
            _ when this == Day => onDay(),
            _ => otherwise(Value)
        };

    public void Match(Action onNever, Action onHour, Action onDay, Action<string> otherwise)
    {
        if (this == Never) onNever();
        else if (this == Hour) onHour();
        else if (this == Day) onDay();
        else otherwise(Value);
    }
}
