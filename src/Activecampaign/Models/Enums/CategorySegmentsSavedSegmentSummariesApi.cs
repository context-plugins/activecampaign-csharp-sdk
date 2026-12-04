using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CategorySegmentsSavedSegmentSummariesApi>))]
public sealed class CategorySegmentsSavedSegmentSummariesApi : OpenStringEnum<CategorySegmentsSavedSegmentSummariesApi>
{
    private CategorySegmentsSavedSegmentSummariesApi(string value) : base(value)
    {
    }

    public static readonly CategorySegmentsSavedSegmentSummariesApi Audience = new("audience");

    public TResult Match<TResult>(Func<TResult> onAudience, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Audience => onAudience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudience, Action<string> otherwise)
    {
        if (this == Audience) onAudience();
        else otherwise(Value);
    }
}
