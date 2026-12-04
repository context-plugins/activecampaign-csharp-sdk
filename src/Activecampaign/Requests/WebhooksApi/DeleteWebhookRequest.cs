namespace Activecampaign.Requests.WebhooksApi;

/// <summary>
/// The inputs of the DeleteWebhook operation.
/// </summary>
public sealed record DeleteWebhookRequest
{
    /// <summary>
    /// The webhook id
    /// </summary>
    public required int Id { get; init; }
}
