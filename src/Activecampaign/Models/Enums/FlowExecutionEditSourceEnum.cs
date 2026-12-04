using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>HUBSPOT</c> - Hubspot</description></item>
///   <item><description><c>API</c> - Api</description></item>
///   <item><description><c>FRONTEND</c> - Frontend</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionEditSourceEnum>))]
public sealed class FlowExecutionEditSourceEnum : OpenStringEnum<FlowExecutionEditSourceEnum>
{
    private FlowExecutionEditSourceEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionEditSourceEnum Hubspot = new("HUBSPOT");

    public static readonly FlowExecutionEditSourceEnum Api = new("API");

    public static readonly FlowExecutionEditSourceEnum Frontend = new("FRONTEND");

    public TResult Match<TResult>(Func<TResult> onHubspot,
        Func<TResult> onApi,
        Func<TResult> onFrontend,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hubspot => onHubspot(),
            _ when this == Api => onApi(),
            _ when this == Frontend => onFrontend(),
            _ => otherwise(Value)
        };

    public void Match(Action onHubspot, Action onApi, Action onFrontend, Action<string> otherwise)
    {
        if (this == Hubspot) onHubspot();
        else if (this == Api) onApi();
        else if (this == Frontend) onFrontend();
        else otherwise(Value);
    }
}
