using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>GET</c> - Get</description></item>
///   <item><description><c>POST</c> - Post</description></item>
///   <item><description><c>PUT</c> - Put</description></item>
///   <item><description><c>PATCH</c> - Patch</description></item>
///   <item><description><c>DELETE</c> - Delete</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionRequestMethodEnum>))]
public sealed class ActionRequestMethodEnum : OpenStringEnum<ActionRequestMethodEnum>
{
    private ActionRequestMethodEnum(string value) : base(value)
    {
    }

    public static readonly ActionRequestMethodEnum Get = new("GET");

    public static readonly ActionRequestMethodEnum Post = new("POST");

    public static readonly ActionRequestMethodEnum Put = new("PUT");

    public static readonly ActionRequestMethodEnum Patch = new("PATCH");

    public static readonly ActionRequestMethodEnum Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onGet,
        Func<TResult> onPost,
        Func<TResult> onPut,
        Func<TResult> onPatch,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Get => onGet(),
            _ when this == Post => onPost(),
            _ when this == Put => onPut(),
            _ when this == Patch => onPatch(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onGet,
        Action onPost,
        Action onPut,
        Action onPatch,
        Action onDelete,
        Action<string> otherwise)
    {
        if (this == Get) onGet();
        else if (this == Post) onPost();
        else if (this == Put) onPut();
        else if (this == Patch) onPatch();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
