using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusBroadcastCreateRequest>))]
public sealed class StatusBroadcastCreateRequest : OpenStringEnum<StatusBroadcastCreateRequest>
{
    private StatusBroadcastCreateRequest(string value) : base(value)
    {
    }

    public static readonly StatusBroadcastCreateRequest Draft = new("draft");

    public TResult Match<TResult>(Func<TResult> onDraft, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else otherwise(Value);
    }
}
