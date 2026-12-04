using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>IN_WORKING_HOURS</c> - In Working Hours</description></item>
///   <item><description><c>CUSTOM</c> - Custom</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimeWindowTypeEnum>))]
public sealed class TimeWindowTypeEnum : OpenStringEnum<TimeWindowTypeEnum>
{
    private TimeWindowTypeEnum(string value) : base(value)
    {
    }

    public static readonly TimeWindowTypeEnum InWorkingHours = new("IN_WORKING_HOURS");

    public static readonly TimeWindowTypeEnum Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onInWorkingHours,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InWorkingHours => onInWorkingHours(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onInWorkingHours, Action onCustom, Action<string> otherwise)
    {
        if (this == InWorkingHours) onInWorkingHours();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
