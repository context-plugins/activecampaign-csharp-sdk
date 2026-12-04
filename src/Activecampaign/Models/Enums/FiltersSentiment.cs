using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FiltersSentiment>))]
public sealed class FiltersSentiment : OpenStringEnum<FiltersSentiment>
{
    private FiltersSentiment(string value) : base(value)
    {
    }

    public static readonly FiltersSentiment _1 = new("1");

    public static readonly FiltersSentiment _2Or3 = new("2 or 3");

    public TResult Match<TResult>(Func<TResult> on_1, Func<TResult> on_2Or3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1 => on_1(),
            _ when this == _2Or3 => on_2Or3(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1, Action on_2Or3, Action<string> otherwise)
    {
        if (this == _1) on_1();
        else if (this == _2Or3) on_2Or3();
        else otherwise(Value);
    }
}
