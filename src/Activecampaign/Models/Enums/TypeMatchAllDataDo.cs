using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeMatchAllDataDo>))]
public sealed class TypeMatchAllDataDo : OpenStringEnum<TypeMatchAllDataDo>
{
    private TypeMatchAllDataDo(string value) : base(value)
    {
    }

    public static readonly TypeMatchAllDataDo MatchAll = new("matchAll");

    public TResult Match<TResult>(Func<TResult> onMatchAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchAll => onMatchAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchAll, Action<string> otherwise)
    {
        if (this == MatchAll) onMatchAll();
        else otherwise(Value);
    }
}
