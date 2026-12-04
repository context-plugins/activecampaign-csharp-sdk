using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypePartnersCrmSyncApi>))]
public sealed class TypePartnersCrmSyncApi : OpenStringEnum<TypePartnersCrmSyncApi>
{
    private TypePartnersCrmSyncApi(string value) : base(value)
    {
    }

    public static readonly TypePartnersCrmSyncApi All = new("all");

    public static readonly TypePartnersCrmSyncApi Label = new("label");

    public static readonly TypePartnersCrmSyncApi Manual = new("manual");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onLabel,
        Func<TResult> onManual,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Label => onLabel(),
            _ when this == Manual => onManual(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onLabel, Action onManual, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Label) onLabel();
        else if (this == Manual) onManual();
        else otherwise(Value);
    }
}
