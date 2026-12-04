using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FiltersDeliverability>))]
public sealed class FiltersDeliverability : OpenStringEnum<FiltersDeliverability>
{
    private FiltersDeliverability(string value) : base(value)
    {
    }

    public static readonly FiltersDeliverability Deliveries = new("deliveries");

    public static readonly FiltersDeliverability Failures = new("failures");

    public TResult Match<TResult>(Func<TResult> onDeliveries,
        Func<TResult> onFailures,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deliveries => onDeliveries(),
            _ when this == Failures => onFailures(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeliveries, Action onFailures, Action<string> otherwise)
    {
        if (this == Deliveries) onDeliveries();
        else if (this == Failures) onFailures();
        else otherwise(Value);
    }
}
