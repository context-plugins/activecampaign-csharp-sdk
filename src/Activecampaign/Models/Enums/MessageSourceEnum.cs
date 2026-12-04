using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>INBOUND</c> - Inbound</description></item>
///   <item><description><c>INBOX</c> - Inbox</description></item>
///   <item><description><c>AUTO_RESPONSE</c> - Auto Response</description></item>
///   <item><description><c>API</c> - Api</description></item>
///   <item><description><c>BROADCAST</c> - Broadcast</description></item>
///   <item><description><c>FLOW</c> - Flow</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageSourceEnum>))]
public sealed class MessageSourceEnum : OpenStringEnum<MessageSourceEnum>
{
    private MessageSourceEnum(string value) : base(value)
    {
    }

    public static readonly MessageSourceEnum Inbound = new("INBOUND");

    public static readonly MessageSourceEnum Inbox = new("INBOX");

    public static readonly MessageSourceEnum AutoResponse = new("AUTO_RESPONSE");

    public static readonly MessageSourceEnum Api = new("API");

    public static readonly MessageSourceEnum Broadcast = new("BROADCAST");

    public static readonly MessageSourceEnum Flow = new("FLOW");

    public TResult Match<TResult>(Func<TResult> onInbound,
        Func<TResult> onInbox,
        Func<TResult> onAutoResponse,
        Func<TResult> onApi,
        Func<TResult> onBroadcast,
        Func<TResult> onFlow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == Inbox => onInbox(),
            _ when this == AutoResponse => onAutoResponse(),
            _ when this == Api => onApi(),
            _ when this == Broadcast => onBroadcast(),
            _ when this == Flow => onFlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound,
        Action onInbox,
        Action onAutoResponse,
        Action onApi,
        Action onBroadcast,
        Action onFlow,
        Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == Inbox) onInbox();
        else if (this == AutoResponse) onAutoResponse();
        else if (this == Api) onApi();
        else if (this == Broadcast) onBroadcast();
        else if (this == Flow) onFlow();
        else otherwise(Value);
    }
}
