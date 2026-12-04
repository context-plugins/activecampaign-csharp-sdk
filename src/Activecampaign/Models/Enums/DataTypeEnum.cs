using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DataTypeEnum>))]
public sealed class DataTypeEnum : OpenStringEnum<DataTypeEnum>
{
    private DataTypeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeEnum String = new("string");

    public static readonly DataTypeEnum Number = new("number");

    public static readonly DataTypeEnum Decimal = new("decimal");

    public static readonly DataTypeEnum Date = new("date");

    public static readonly DataTypeEnum Datetime = new("datetime");

    public static readonly DataTypeEnum List = new("list");

    public static readonly DataTypeEnum Member = new("");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onDecimal,
        Func<TResult> onDate,
        Func<TResult> onDatetime,
        Func<TResult> onList,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Decimal => onDecimal(),
            _ when this == Date => onDate(),
            _ when this == Datetime => onDatetime(),
            _ when this == List => onList(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onString,
        Action onNumber,
        Action onDecimal,
        Action onDate,
        Action onDatetime,
        Action onList,
        Action onMember,
        Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Decimal) onDecimal();
        else if (this == Date) onDate();
        else if (this == Datetime) onDatetime();
        else if (this == List) onList();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
