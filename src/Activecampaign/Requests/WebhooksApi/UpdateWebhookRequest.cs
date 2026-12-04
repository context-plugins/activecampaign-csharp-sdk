using Activecampaign.Models;

namespace Activecampaign.Requests.WebhooksApi;

/// <summary>
/// The inputs of the UpdateWebhook operation.
/// </summary>
public sealed record UpdateWebhookRequest
{
    /// <summary>
    /// The webhook id
    /// </summary>
    public required int Id { get; init; }

    public WebhooksRequestUpdateWebhook? Body { get; init; }
}
