using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>INBOUND_ANY_MESSAGE</c> - Inbound Any Message</description></item>
///   <item><description><c>INBOUND_SPECIFIC_MESSAGE</c> - Inbound Specific Message</description></item>
///   <item><description><c>OUTBOUND_CAMPAIGN_API</c> - Outbound Campaign Api</description></item>
///   <item><description><c>OUTBOUND_CAMPAIGN_CSV</c> - Outbound Campaign Csv</description></item>
///   <item><description><c>OUTBOUND_CAMPAIGN_SEGMENT</c> - Outbound Campaign Segment</description></item>
///   <item><description><c>OUTBOUND_ANY</c> - Outbound Any</description></item>
///   <item><description><c>META_C2WA</c> - Meta C2Wa</description></item>
///   <item><description><c>INTEGRATIONS_HUBSPOT</c> - Integrations Hubspot</description></item>
///   <item><description><c>INTEGRATIONS_ZAPIER</c> - Integrations Zapier</description></item>
///   <item><description><c>FROM_FLOW</c> - From Flow</description></item>
///   <item><description><c>CSAT</c> - Csat</description></item>
///   <item><description><c>OTHER</c> - Other</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerTypeEnum>))]
public sealed class TriggerTypeEnum : OpenStringEnum<TriggerTypeEnum>
{
    private TriggerTypeEnum(string value) : base(value)
    {
    }

    public static readonly TriggerTypeEnum InboundAnyMessage = new("INBOUND_ANY_MESSAGE");

    public static readonly TriggerTypeEnum InboundSpecificMessage = new("INBOUND_SPECIFIC_MESSAGE");

    public static readonly TriggerTypeEnum OutboundCampaignApi = new("OUTBOUND_CAMPAIGN_API");

    public static readonly TriggerTypeEnum OutboundCampaignCsv = new("OUTBOUND_CAMPAIGN_CSV");

    public static readonly TriggerTypeEnum OutboundCampaignSegment = new("OUTBOUND_CAMPAIGN_SEGMENT");

    public static readonly TriggerTypeEnum OutboundAny = new("OUTBOUND_ANY");

    public static readonly TriggerTypeEnum MetaC2Wa = new("META_C2WA");

    public static readonly TriggerTypeEnum IntegrationsHubspot = new("INTEGRATIONS_HUBSPOT");

    public static readonly TriggerTypeEnum IntegrationsZapier = new("INTEGRATIONS_ZAPIER");

    public static readonly TriggerTypeEnum FromFlow = new("FROM_FLOW");

    public static readonly TriggerTypeEnum Csat = new("CSAT");

    public static readonly TriggerTypeEnum Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onInboundAnyMessage,
        Func<TResult> onInboundSpecificMessage,
        Func<TResult> onOutboundCampaignApi,
        Func<TResult> onOutboundCampaignCsv,
        Func<TResult> onOutboundCampaignSegment,
        Func<TResult> onOutboundAny,
        Func<TResult> onMetaC2Wa,
        Func<TResult> onIntegrationsHubspot,
        Func<TResult> onIntegrationsZapier,
        Func<TResult> onFromFlow,
        Func<TResult> onCsat,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InboundAnyMessage => onInboundAnyMessage(),
            _ when this == InboundSpecificMessage => onInboundSpecificMessage(),
            _ when this == OutboundCampaignApi => onOutboundCampaignApi(),
            _ when this == OutboundCampaignCsv => onOutboundCampaignCsv(),
            _ when this == OutboundCampaignSegment => onOutboundCampaignSegment(),
            _ when this == OutboundAny => onOutboundAny(),
            _ when this == MetaC2Wa => onMetaC2Wa(),
            _ when this == IntegrationsHubspot => onIntegrationsHubspot(),
            _ when this == IntegrationsZapier => onIntegrationsZapier(),
            _ when this == FromFlow => onFromFlow(),
            _ when this == Csat => onCsat(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onInboundAnyMessage,
        Action onInboundSpecificMessage,
        Action onOutboundCampaignApi,
        Action onOutboundCampaignCsv,
        Action onOutboundCampaignSegment,
        Action onOutboundAny,
        Action onMetaC2Wa,
        Action onIntegrationsHubspot,
        Action onIntegrationsZapier,
        Action onFromFlow,
        Action onCsat,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == InboundAnyMessage) onInboundAnyMessage();
        else if (this == InboundSpecificMessage) onInboundSpecificMessage();
        else if (this == OutboundCampaignApi) onOutboundCampaignApi();
        else if (this == OutboundCampaignCsv) onOutboundCampaignCsv();
        else if (this == OutboundCampaignSegment) onOutboundCampaignSegment();
        else if (this == OutboundAny) onOutboundAny();
        else if (this == MetaC2Wa) onMetaC2Wa();
        else if (this == IntegrationsHubspot) onIntegrationsHubspot();
        else if (this == IntegrationsZapier) onIntegrationsZapier();
        else if (this == FromFlow) onFromFlow();
        else if (this == Csat) onCsat();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
