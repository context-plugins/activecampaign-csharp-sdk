using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByPartnersCrmSyncApi>))]
public sealed class SortByPartnersCrmSyncApi : OpenStringEnum<SortByPartnersCrmSyncApi>
{
    private SortByPartnersCrmSyncApi(string value) : base(value)
    {
    }

    public static readonly SortByPartnersCrmSyncApi PipelineName = new("pipeline_name");

    public TResult Match<TResult>(Func<TResult> onPipelineName, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PipelineName => onPipelineName(),
            _ => otherwise(Value)
        };

    public void Match(Action onPipelineName, Action<string> otherwise)
    {
        if (this == PipelineName) onPipelineName();
        else otherwise(Value);
    }
}
