using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>DRAFT</c> - Draft</description></item>
///   <item><description><c>PUBLISHED</c> - Published</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowStatusEnum>))]
public sealed class FlowStatusEnum : OpenStringEnum<FlowStatusEnum>
{
    private FlowStatusEnum(string value) : base(value)
    {
    }

    public static readonly FlowStatusEnum Draft = new("DRAFT");

    public static readonly FlowStatusEnum Published = new("PUBLISHED");

    public TResult Match<TResult>(Func<TResult> onDraft, Func<TResult> onPublished, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Published => onPublished(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPublished, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Published) onPublished();
        else otherwise(Value);
    }
}
