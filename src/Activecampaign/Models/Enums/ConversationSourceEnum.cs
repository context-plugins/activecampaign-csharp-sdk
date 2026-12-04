using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>INBOX</c> - Inbox</description></item>
///   <item><description><c>AUTO_RESPONSE</c> - Auto Response</description></item>
///   <item><description><c>API</c> - Api</description></item>
///   <item><description><c>BROADCAST</c> - Broadcast</description></item>
///   <item><description><c>FLOW</c> - Flow</description></item>
///   <item><description><c>UNKNOWN</c> - Unknown</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConversationSourceEnum>))]
public sealed class ConversationSourceEnum : OpenStringEnum<ConversationSourceEnum>
{
    private ConversationSourceEnum(string value) : base(value)
    {
    }

    public static readonly ConversationSourceEnum Inbox = new("INBOX");

    public static readonly ConversationSourceEnum AutoResponse = new("AUTO_RESPONSE");

    public static readonly ConversationSourceEnum Api = new("API");

    public static readonly ConversationSourceEnum Broadcast = new("BROADCAST");

    public static readonly ConversationSourceEnum Flow = new("FLOW");

    public static readonly ConversationSourceEnum Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onInbox,
        Func<TResult> onAutoResponse,
        Func<TResult> onApi,
        Func<TResult> onBroadcast,
        Func<TResult> onFlow,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbox => onInbox(),
            _ when this == AutoResponse => onAutoResponse(),
            _ when this == Api => onApi(),
            _ when this == Broadcast => onBroadcast(),
            _ when this == Flow => onFlow(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbox,
        Action onAutoResponse,
        Action onApi,
        Action onBroadcast,
        Action onFlow,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Inbox) onInbox();
        else if (this == AutoResponse) onAutoResponse();
        else if (this == Api) onApi();
        else if (this == Broadcast) onBroadcast();
        else if (this == Flow) onFlow();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
