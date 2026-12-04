using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>SECOND</c> - Second</description></item>
///   <item><description><c>MINUTE</c> - Minute</description></item>
///   <item><description><c>HOUR</c> - Hour</description></item>
///   <item><description><c>DAY</c> - Day</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaxWaitTimeUnitEnum>))]
public sealed class MaxWaitTimeUnitEnum : OpenStringEnum<MaxWaitTimeUnitEnum>
{
    private MaxWaitTimeUnitEnum(string value) : base(value)
    {
    }

    public static readonly MaxWaitTimeUnitEnum Second = new("SECOND");

    public static readonly MaxWaitTimeUnitEnum Minute = new("MINUTE");

    public static readonly MaxWaitTimeUnitEnum Hour = new("HOUR");

    public static readonly MaxWaitTimeUnitEnum Day = new("DAY");

    public TResult Match<TResult>(Func<TResult> onSecond,
        Func<TResult> onMinute,
        Func<TResult> onHour,
        Func<TResult> onDay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Second => onSecond(),
            _ when this == Minute => onMinute(),
            _ when this == Hour => onHour(),
            _ when this == Day => onDay(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecond, Action onMinute, Action onHour, Action onDay, Action<string> otherwise)
    {
        if (this == Second) onSecond();
        else if (this == Minute) onMinute();
        else if (this == Hour) onHour();
        else if (this == Day) onDay();
        else otherwise(Value);
    }
}
