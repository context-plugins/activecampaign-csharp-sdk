using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>0</c> - Monday</description></item>
///   <item><description><c>1</c> - Tuesday</description></item>
///   <item><description><c>2</c> - Wednesday</description></item>
///   <item><description><c>3</c> - Thursday</description></item>
///   <item><description><c>4</c> - Friday</description></item>
///   <item><description><c>5</c> - Saturday</description></item>
///   <item><description><c>6</c> - Sunday</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(IntEnumConverter<WeekdayEnum>))]
public sealed class WeekdayEnum : OpenIntEnum<WeekdayEnum>
{
    private WeekdayEnum(long value) : base(value)
    {
    }

    public static readonly WeekdayEnum Value0 = new(0L);

    public static readonly WeekdayEnum Value1 = new(1L);

    public static readonly WeekdayEnum Value2 = new(2L);

    public static readonly WeekdayEnum Value3 = new(3L);

    public static readonly WeekdayEnum Value4 = new(4L);

    public static readonly WeekdayEnum Value5 = new(5L);

    public static readonly WeekdayEnum Value6 = new(6L);

    public TResult Match<TResult>(Func<TResult> onValue0,
        Func<TResult> onValue1,
        Func<TResult> onValue2,
        Func<TResult> onValue3,
        Func<TResult> onValue4,
        Func<TResult> onValue5,
        Func<TResult> onValue6,
        Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value0 => onValue0(),
            _ when this == Value1 => onValue1(),
            _ when this == Value2 => onValue2(),
            _ when this == Value3 => onValue3(),
            _ when this == Value4 => onValue4(),
            _ when this == Value5 => onValue5(),
            _ when this == Value6 => onValue6(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue0,
        Action onValue1,
        Action onValue2,
        Action onValue3,
        Action onValue4,
        Action onValue5,
        Action onValue6,
        Action<long> otherwise)
    {
        if (this == Value0) onValue0();
        else if (this == Value1) onValue1();
        else if (this == Value2) onValue2();
        else if (this == Value3) onValue3();
        else if (this == Value4) onValue4();
        else if (this == Value5) onValue5();
        else if (this == Value6) onValue6();
        else otherwise(Value);
    }
}
