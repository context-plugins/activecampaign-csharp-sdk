using Activecampaign.Models;

namespace Activecampaign.Requests.WebhooksApi;

/// <summary>
/// The inputs of the CreateWebhook operation.
/// </summary>
public sealed record CreateWebhookRequest
{
    public WebhooksRequest? Body { get; init; }
}
