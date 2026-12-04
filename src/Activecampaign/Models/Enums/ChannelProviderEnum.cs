using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>META_CLOUD_API</c> - Meta Cloud Api</description></item>
///   <item><description><c>TECH_PROVIDER_CLOUD_API</c> - Tech Provider Cloud Api</description></item>
///   <item><description><c>D360_CLOUD_API</c> - D360 Cloud Api</description></item>
///   <item><description><c>360DIALOG</c> - Dialog360</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChannelProviderEnum>))]
public sealed class ChannelProviderEnum : OpenStringEnum<ChannelProviderEnum>
{
    private ChannelProviderEnum(string value) : base(value)
    {
    }

    public static readonly ChannelProviderEnum MetaCloudApi = new("META_CLOUD_API");

    public static readonly ChannelProviderEnum TechProviderCloudApi = new("TECH_PROVIDER_CLOUD_API");

    public static readonly ChannelProviderEnum D360CloudApi = new("D360_CLOUD_API");

    public static readonly ChannelProviderEnum _360Dialog = new("360DIALOG");

    public TResult Match<TResult>(Func<TResult> onMetaCloudApi,
        Func<TResult> onTechProviderCloudApi,
        Func<TResult> onD360CloudApi,
        Func<TResult> on_360Dialog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MetaCloudApi => onMetaCloudApi(),
            _ when this == TechProviderCloudApi => onTechProviderCloudApi(),
            _ when this == D360CloudApi => onD360CloudApi(),
            _ when this == _360Dialog => on_360Dialog(),
            _ => otherwise(Value)
        };

    public void Match(Action onMetaCloudApi,
        Action onTechProviderCloudApi,
        Action onD360CloudApi,
        Action on_360Dialog,
        Action<string> otherwise)
    {
        if (this == MetaCloudApi) onMetaCloudApi();
        else if (this == TechProviderCloudApi) onTechProviderCloudApi();
        else if (this == D360CloudApi) onD360CloudApi();
        else if (this == _360Dialog) on_360Dialog();
        else otherwise(Value);
    }
}
