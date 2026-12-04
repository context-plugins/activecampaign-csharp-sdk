using Activecampaign.Servers;

namespace Activecampaign;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultPartnersAiCustomizationDocumentsApiOptions DefaultPartnersAiCustomizationDocumentsApi { get; set; } = new();
    public DefaultWhatsAppConversationsApiOptions DefaultWhatsAppConversationsApi { get; set; } = new();
    public DefaultSegmentsCountHistoryApiOptions DefaultSegmentsCountHistoryApi { get; set; } = new();
    public DefaultTrackcmpEventApiOptions DefaultTrackcmpEventApi { get; set; } = new();
    public DefaultV2TemplateApiOptions DefaultV2TemplateApi { get; set; } = new();
}
