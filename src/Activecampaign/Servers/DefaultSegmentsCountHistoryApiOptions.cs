using Activecampaign.Core.Models;

namespace Activecampaign.Servers;

public class DefaultSegmentsCountHistoryApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("yourAccountName", Production.YourAccountName)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{yourAccountName}.api-us1.com";
        public string YourAccountName { get; set; } = "yourAccountName";
    }
}
