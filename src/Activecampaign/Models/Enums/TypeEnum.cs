using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum SegmentCountHistory = new("SegmentCountHistory");

    public TResult Match<TResult>(Func<TResult> onSegmentCountHistory, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SegmentCountHistory => onSegmentCountHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onSegmentCountHistory, Action<string> otherwise)
    {
        if (this == SegmentCountHistory) onSegmentCountHistory();
        else otherwise(Value);
    }
}
