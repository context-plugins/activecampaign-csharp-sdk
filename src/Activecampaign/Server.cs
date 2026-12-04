using Activecampaign.Core.Models;
using Activecampaign.Servers;

namespace Activecampaign;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultPartnersAiCustomizationDocumentsApi(string path) =>
        _options.DefaultPartnersAiCustomizationDocumentsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultWhatsAppConversationsApi(string path) =>
        _options.DefaultWhatsAppConversationsApi.Resolve(_environment, path);
    internal UrlTemplate DefaultSegmentsCountHistoryApi(string path) =>
        _options.DefaultSegmentsCountHistoryApi.Resolve(_environment, path);
    internal UrlTemplate DefaultTrackcmpEventApi(string path) =>
        _options.DefaultTrackcmpEventApi.Resolve(_environment, path);
    internal UrlTemplate DefaultV2TemplateApi(string path) => _options.DefaultV2TemplateApi.Resolve(_environment, path);
}
