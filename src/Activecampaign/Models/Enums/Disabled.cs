using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// 1 is for disabled and 0 is for active outcome.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Disabled>))]
public sealed class Disabled : OpenStringEnum<Disabled>
{
    private Disabled(string value) : base(value)
    {
    }

    public static readonly Disabled _0Or1 = new("0 or 1");

    public TResult Match<TResult>(Func<TResult> on_0Or1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _0Or1 => on_0Or1(),
            _ => otherwise(Value)
        };

    public void Match(Action on_0Or1, Action<string> otherwise)
    {
        if (this == _0Or1) on_0Or1();
        else otherwise(Value);
    }
}
