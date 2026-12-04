using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SourceActiveCampaignSmsBroadcastAiApi>))]
public sealed class SourceActiveCampaignSmsBroadcastAiApi : OpenStringEnum<SourceActiveCampaignSmsBroadcastAiApi>
{
    private SourceActiveCampaignSmsBroadcastAiApi(string value) : base(value)
    {
    }

    public static readonly SourceActiveCampaignSmsBroadcastAiApi AiIndex = new("ai_index");

    public static readonly SourceActiveCampaignSmsBroadcastAiApi SmsIndex = new("sms_index");

    public static readonly SourceActiveCampaignSmsBroadcastAiApi AiBuilder = new("ai_builder");

    public TResult Match<TResult>(Func<TResult> onAiIndex,
        Func<TResult> onSmsIndex,
        Func<TResult> onAiBuilder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AiIndex => onAiIndex(),
            _ when this == SmsIndex => onSmsIndex(),
            _ when this == AiBuilder => onAiBuilder(),
            _ => otherwise(Value)
        };

    public void Match(Action onAiIndex, Action onSmsIndex, Action onAiBuilder, Action<string> otherwise)
    {
        if (this == AiIndex) onAiIndex();
        else if (this == SmsIndex) onSmsIndex();
        else if (this == AiBuilder) onAiBuilder();
        else otherwise(Value);
    }
}
