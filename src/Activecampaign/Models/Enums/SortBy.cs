using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy AccountName = new("account_name");

    public static readonly SortBy CreatedAt = new("created_at");

    public static readonly SortBy UpdatedAt = new("updated_at");

    public TResult Match<TResult>(Func<TResult> onAccountName,
        Func<TResult> onCreatedAt,
        Func<TResult> onUpdatedAt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountName => onAccountName(),
            _ when this == CreatedAt => onCreatedAt(),
            _ when this == UpdatedAt => onUpdatedAt(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountName, Action onCreatedAt, Action onUpdatedAt, Action<string> otherwise)
    {
        if (this == AccountName) onAccountName();
        else if (this == CreatedAt) onCreatedAt();
        else if (this == UpdatedAt) onUpdatedAt();
        else otherwise(Value);
    }
}
