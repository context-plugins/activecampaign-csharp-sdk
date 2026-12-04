using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FiltersEngagement>))]
public sealed class FiltersEngagement : OpenStringEnum<FiltersEngagement>
{
    private FiltersEngagement(string value) : base(value)
    {
    }

    public static readonly FiltersEngagement Clicks = new("clicks");

    public static readonly FiltersEngagement Replies = new("replies");

    public static readonly FiltersEngagement OptOuts = new("optOuts");

    public TResult Match<TResult>(Func<TResult> onClicks,
        Func<TResult> onReplies,
        Func<TResult> onOptOuts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Clicks => onClicks(),
            _ when this == Replies => onReplies(),
            _ when this == OptOuts => onOptOuts(),
            _ => otherwise(Value)
        };

    public void Match(Action onClicks, Action onReplies, Action onOptOuts, Action<string> otherwise)
    {
        if (this == Clicks) onClicks();
        else if (this == Replies) onReplies();
        else if (this == OptOuts) onOptOuts();
        else otherwise(Value);
    }
}
