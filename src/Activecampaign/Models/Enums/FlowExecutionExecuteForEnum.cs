using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>FILTERS</c> - Filters</description></item>
///   <item><description><c>LIST</c> - List</description></item>
///   <item><description><c>ALL</c> - All</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowExecutionExecuteForEnum>))]
public sealed class FlowExecutionExecuteForEnum : OpenStringEnum<FlowExecutionExecuteForEnum>
{
    private FlowExecutionExecuteForEnum(string value) : base(value)
    {
    }

    public static readonly FlowExecutionExecuteForEnum Filters = new("FILTERS");

    public static readonly FlowExecutionExecuteForEnum List = new("LIST");

    public static readonly FlowExecutionExecuteForEnum All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onFilters,
        Func<TResult> onList,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Filters => onFilters(),
            _ when this == List => onList(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onFilters, Action onList, Action onAll, Action<string> otherwise)
    {
        if (this == Filters) onFilters();
        else if (this == List) onList();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
