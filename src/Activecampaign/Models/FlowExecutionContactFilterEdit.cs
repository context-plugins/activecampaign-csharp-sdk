using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Models;
using Activecampaign.Models.Enums;

namespace Activecampaign.Models;

public record FlowExecutionContactFilterEdit
{
    [JsonPropertyName("field")]
    public required string Field
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>exact</c> - Exact</description></item>
    ///   <item><description><c>!exact</c> - Different</description></item>
    ///   <item><description><c>gte</c> - Gte</description></item>
    ///   <item><description><c>gt</c> - Gt</description></item>
    ///   <item><description><c>lte</c> - Lte</description></item>
    ///   <item><description><c>lt</c> - Lt</description></item>
    ///   <item><description><c>isnull</c> - Is Null</description></item>
    ///   <item><description><c>!isnull</c> - Not Null</description></item>
    ///   <item><description><c>icontains</c> - Contains</description></item>
    ///   <item><description><c>!icontains</c> - Not Contains</description></item>
    /// </list>
    /// </summary>
    [JsonPropertyName("comparison")]
    public required ComparisonEnum Comparison
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
