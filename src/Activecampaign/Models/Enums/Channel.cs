using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Channel>))]
public sealed class Channel : OpenStringEnum<Channel>
{
    private Channel(string value) : base(value)
    {
    }

    public static readonly Channel All = new("\"all\"");

    public static readonly Channel AllSms = new("\"allSms\"");

    public static readonly Channel AllEmail = new("\"allEmail\"");

    public static readonly Channel Several = new("\"several\"");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAllSms,
        Func<TResult> onAllEmail,
        Func<TResult> onSeveral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == AllSms => onAllSms(),
            _ when this == AllEmail => onAllEmail(),
            _ when this == Several => onSeveral(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAllSms, Action onAllEmail, Action onSeveral, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == AllSms) onAllSms();
        else if (this == AllEmail) onAllEmail();
        else if (this == Several) onSeveral();
        else otherwise(Value);
    }
}
