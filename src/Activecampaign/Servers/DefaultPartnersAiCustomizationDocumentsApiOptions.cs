using Activecampaign.Core.Models;

namespace Activecampaign.Servers;

public class DefaultPartnersAiCustomizationDocumentsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://agency-partner-hub-web.global-aws-use1-p.app-us1.com/";
    }
}
