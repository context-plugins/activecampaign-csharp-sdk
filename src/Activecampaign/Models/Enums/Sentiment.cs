using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Sentiment of the outcome. Only three values are currently allowed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Sentiment>))]
public sealed class Sentiment : OpenStringEnum<Sentiment>
{
    private Sentiment(string value) : base(value)
    {
    }

    public static readonly Sentiment Positive = new("Positive");

    public static readonly Sentiment Neutral = new("Neutral");

    public static readonly Sentiment OrNegative = new("or Negative");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNeutral,
        Func<TResult> onOrNegative,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Neutral => onNeutral(),
            _ when this == OrNegative => onOrNegative(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNeutral, Action onOrNegative, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Neutral) onNeutral();
        else if (this == OrNegative) onOrNegative();
        else otherwise(Value);
    }
}
