using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>LIST</c> - LIST</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionCreateRequestExecuteForEnum>))]
public sealed class FlowExecutionCreateRequestExecuteForEnum : OpenStringEnum<FlowExecutionCreateRequestExecuteForEnum>
{
    private FlowExecutionCreateRequestExecuteForEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionCreateRequestExecuteForEnum List = new("LIST");

    public TResult Match<TResult>(Func<TResult> onList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == List => onList(),
            _ => otherwise(Value)
        };

    public void Match(Action onList, Action<string> otherwise)
    {
        if (this == List) onList();
        else otherwise(Value);
    }
}
