using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// 0 - Active status, 1 - Disabled status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActiveCampaignApiV3DealsApi>))]
public sealed class StatusActiveCampaignApiV3DealsApi : OpenStringEnum<StatusActiveCampaignApiV3DealsApi>
{
    private StatusActiveCampaignApiV3DealsApi(string value) : base(value)
    {
    }

    public static readonly StatusActiveCampaignApiV3DealsApi _0 = new("0");

    public static readonly StatusActiveCampaignApiV3DealsApi _1 = new("1");

    public TResult Match<TResult>(Func<TResult> on_0, Func<TResult> on_1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _0 => on_0(),
            _ when this == _1 => on_1(),
            _ => otherwise(Value)
        };

    public void Match(Action on_0, Action on_1, Action<string> otherwise)
    {
        if (this == _0) on_0();
        else if (this == _1) on_1();
        else otherwise(Value);
    }
}
