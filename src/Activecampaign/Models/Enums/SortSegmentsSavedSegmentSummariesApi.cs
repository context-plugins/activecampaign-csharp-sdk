using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortSegmentsSavedSegmentSummariesApi>))]
public sealed class SortSegmentsSavedSegmentSummariesApi : OpenStringEnum<SortSegmentsSavedSegmentSummariesApi>
{
    private SortSegmentsSavedSegmentSummariesApi(string value) : base(value)
    {
    }

    public static readonly SortSegmentsSavedSegmentSummariesApi UpdatedDate = new("updated_date");

    public static readonly SortSegmentsSavedSegmentSummariesApi UpdatedDate2 = new("-updated_date");

    public static readonly SortSegmentsSavedSegmentSummariesApi Name = new("name");

    public static readonly SortSegmentsSavedSegmentSummariesApi Name2 = new("-name");

    public static readonly SortSegmentsSavedSegmentSummariesApi Recent = new("recent");

    public static readonly SortSegmentsSavedSegmentSummariesApi Recent2 = new("-recent");

    public static readonly SortSegmentsSavedSegmentSummariesApi LastTotal = new("last_total");

    public static readonly SortSegmentsSavedSegmentSummariesApi LastTotal2 = new("-last_total");

    public static readonly SortSegmentsSavedSegmentSummariesApi LastActiveTotal = new("last_active_total");

    public static readonly SortSegmentsSavedSegmentSummariesApi LastActiveTotal2 = new("-last_active_total");

    public TResult Match<TResult>(Func<TResult> onUpdatedDate,
        Func<TResult> onUpdatedDate2,
        Func<TResult> onName,
        Func<TResult> onName2,
        Func<TResult> onRecent,
        Func<TResult> onRecent2,
        Func<TResult> onLastTotal,
        Func<TResult> onLastTotal2,
        Func<TResult> onLastActiveTotal,
        Func<TResult> onLastActiveTotal2,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpdatedDate => onUpdatedDate(),
            _ when this == UpdatedDate2 => onUpdatedDate2(),
            _ when this == Name => onName(),
            _ when this == Name2 => onName2(),
            _ when this == Recent => onRecent(),
            _ when this == Recent2 => onRecent2(),
            _ when this == LastTotal => onLastTotal(),
            _ when this == LastTotal2 => onLastTotal2(),
            _ when this == LastActiveTotal => onLastActiveTotal(),
            _ when this == LastActiveTotal2 => onLastActiveTotal2(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdatedDate,
        Action onUpdatedDate2,
        Action onName,
        Action onName2,
        Action onRecent,
        Action onRecent2,
        Action onLastTotal,
        Action onLastTotal2,
        Action onLastActiveTotal,
        Action onLastActiveTotal2,
        Action<string> otherwise)
    {
        if (this == UpdatedDate) onUpdatedDate();
        else if (this == UpdatedDate2) onUpdatedDate2();
        else if (this == Name) onName();
        else if (this == Name2) onName2();
        else if (this == Recent) onRecent();
        else if (this == Recent2) onRecent2();
        else if (this == LastTotal) onLastTotal();
        else if (this == LastTotal2) onLastTotal2();
        else if (this == LastActiveTotal) onLastActiveTotal();
        else if (this == LastActiveTotal2) onLastActiveTotal2();
        else otherwise(Value);
    }
}
