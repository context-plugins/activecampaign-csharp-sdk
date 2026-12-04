using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Tag>))]
public sealed class Tag : OpenStringEnum<Tag>
{
    private Tag(string value) : base(value)
    {
    }

    public static readonly Tag SupportMaterial = new("support_material");

    public static readonly Tag CampaignMaterial = new("campaign_material");

    public static readonly Tag BrandRules = new("brand_rules");

    public static readonly Tag BenchmarkData = new("benchmark_data");

    public static readonly Tag ProductInfo = new("product_info");

    public TResult Match<TResult>(Func<TResult> onSupportMaterial,
        Func<TResult> onCampaignMaterial,
        Func<TResult> onBrandRules,
        Func<TResult> onBenchmarkData,
        Func<TResult> onProductInfo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SupportMaterial => onSupportMaterial(),
            _ when this == CampaignMaterial => onCampaignMaterial(),
            _ when this == BrandRules => onBrandRules(),
            _ when this == BenchmarkData => onBenchmarkData(),
            _ when this == ProductInfo => onProductInfo(),
            _ => otherwise(Value)
        };

    public void Match(Action onSupportMaterial,
        Action onCampaignMaterial,
        Action onBrandRules,
        Action onBenchmarkData,
        Action onProductInfo,
        Action<string> otherwise)
    {
        if (this == SupportMaterial) onSupportMaterial();
        else if (this == CampaignMaterial) onCampaignMaterial();
        else if (this == BrandRules) onBrandRules();
        else if (this == BenchmarkData) onBenchmarkData();
        else if (this == ProductInfo) onProductInfo();
        else otherwise(Value);
    }
}
