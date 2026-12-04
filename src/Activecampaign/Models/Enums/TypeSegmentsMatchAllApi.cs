using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeSegmentsMatchAllApi>))]
public sealed class TypeSegmentsMatchAllApi : OpenStringEnum<TypeSegmentsMatchAllApi>
{
    private TypeSegmentsMatchAllApi(string value) : base(value)
    {
    }

    public static readonly TypeSegmentsMatchAllApi AdditionalCriteria = new("additionalCriteria");

    public TResult Match<TResult>(Func<TResult> onAdditionalCriteria, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AdditionalCriteria => onAdditionalCriteria(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdditionalCriteria, Action<string> otherwise)
    {
        if (this == AdditionalCriteria) onAdditionalCriteria();
        else otherwise(Value);
    }
}
