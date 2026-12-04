using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>CREATED</c> - Created</description></item>
///   <item><description><c>FLOW</c> - Flow</description></item>
///   <item><description><c>NEW</c> - New</description></item>
///   <item><description><c>IN_PROGRESS</c> - In Progress</description></item>
///   <item><description><c>RESOLVED</c> - Resolved</description></item>
///   <item><description><c>CLOSED</c> - Closed</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConversationStatusEnum>))]
public sealed class ConversationStatusEnum : OpenStringEnum<ConversationStatusEnum>
{
    private ConversationStatusEnum(string value) : base(value)
    {
    }

    public static readonly ConversationStatusEnum Created = new("CREATED");

    public static readonly ConversationStatusEnum Flow = new("FLOW");

    public static readonly ConversationStatusEnum New = new("NEW");

    public static readonly ConversationStatusEnum InProgress = new("IN_PROGRESS");

    public static readonly ConversationStatusEnum Resolved = new("RESOLVED");

    public static readonly ConversationStatusEnum Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onFlow,
        Func<TResult> onNew,
        Func<TResult> onInProgress,
        Func<TResult> onResolved,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Flow => onFlow(),
            _ when this == New => onNew(),
            _ when this == InProgress => onInProgress(),
            _ when this == Resolved => onResolved(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onFlow,
        Action onNew,
        Action onInProgress,
        Action onResolved,
        Action onClosed,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Flow) onFlow();
        else if (this == New) onNew();
        else if (this == InProgress) onInProgress();
        else if (this == Resolved) onResolved();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
