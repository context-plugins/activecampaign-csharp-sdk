using Activecampaign.Core.Models;

namespace Activecampaign.Servers;

public class DefaultWhatsAppConversationsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("youraccountname", Production.Youraccountname)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{youraccountname}.api-us1.com/api/3";
        public string Youraccountname { get; set; } = "youraccountnameDefaultValue";
    }
}
