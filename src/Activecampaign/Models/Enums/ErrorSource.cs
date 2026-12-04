using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ErrorSource>))]
public sealed class ErrorSource : OpenStringEnum<ErrorSource>
{
    private ErrorSource(string value) : base(value)
    {
    }

    public static readonly ErrorSource Ac = new("ac");

    public static readonly ErrorSource Twilio = new("twilio");

    public TResult Match<TResult>(Func<TResult> onAc, Func<TResult> onTwilio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ac => onAc(),
            _ when this == Twilio => onTwilio(),
            _ => otherwise(Value)
        };

    public void Match(Action onAc, Action onTwilio, Action<string> otherwise)
    {
        if (this == Ac) onAc();
        else if (this == Twilio) onTwilio();
        else otherwise(Value);
    }
}
