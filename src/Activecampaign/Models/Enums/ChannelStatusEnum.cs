using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>NEW</c> - New</description></item>
///   <item><description><c>ACTIVE</c> - Active</description></item>
///   <item><description><c>INACTIVE</c> - Inactive</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelStatusEnum>))]
public sealed class ChannelStatusEnum : OpenStringEnum<ChannelStatusEnum>
{
    private ChannelStatusEnum(string value) : base(value)
    {
    }

    public static readonly ChannelStatusEnum New = new("NEW");

    public static readonly ChannelStatusEnum Active = new("ACTIVE");

    public static readonly ChannelStatusEnum Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
