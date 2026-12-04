using Activecampaign.Core.Models;

namespace Activecampaign.Servers;

public class DefaultTrackcmpEventApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://trackcmp.net";
    }
}
