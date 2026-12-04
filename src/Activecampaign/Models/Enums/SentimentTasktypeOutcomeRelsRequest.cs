using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// Sentiment of the outcome
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SentimentTasktypeOutcomeRelsRequest>))]
public sealed class SentimentTasktypeOutcomeRelsRequest : OpenStringEnum<SentimentTasktypeOutcomeRelsRequest>
{
    private SentimentTasktypeOutcomeRelsRequest(string value) : base(value)
    {
    }

    public static readonly SentimentTasktypeOutcomeRelsRequest Positive = new("Positive");

    public static readonly SentimentTasktypeOutcomeRelsRequest Neutral = new("Neutral");

    public static readonly SentimentTasktypeOutcomeRelsRequest Negative = new("Negative");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNeutral,
        Func<TResult> onNegative,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Neutral => onNeutral(),
            _ when this == Negative => onNegative(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNeutral, Action onNegative, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Neutral) onNeutral();
        else if (this == Negative) onNegative();
        else otherwise(Value);
    }
}
