using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Instant>))]
public sealed class Instant : OpenStringEnum<Instant>
{
    private Instant(string value) : base(value)
    {
    }

    public static readonly Instant Member = new("");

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
