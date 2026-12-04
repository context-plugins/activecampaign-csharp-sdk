using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeSegmentsMatchOneApi>))]
public sealed class TypeSegmentsMatchOneApi : OpenStringEnum<TypeSegmentsMatchOneApi>
{
    private TypeSegmentsMatchOneApi(string value) : base(value)
    {
    }

    public static readonly TypeSegmentsMatchOneApi MatchMember = new("match");

    public TResult Match<TResult>(Func<TResult> onMatchMember, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchMember => onMatchMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchMember, Action<string> otherwise)
    {
        if (this == MatchMember) onMatchMember();
        else otherwise(Value);
    }
}
