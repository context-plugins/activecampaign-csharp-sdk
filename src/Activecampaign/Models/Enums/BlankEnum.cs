using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BlankEnum>))]
public sealed class BlankEnum : OpenStringEnum<BlankEnum>
{
    private BlankEnum(string value) : base(value)
    {
    }

    public static readonly BlankEnum Member = new("");

    public TResult Match<TResult>(Func<TResult> onMember, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onMember, Action<string> otherwise)
    {
        if (this == Member) onMember();
        else otherwise(Value);
    }
}
