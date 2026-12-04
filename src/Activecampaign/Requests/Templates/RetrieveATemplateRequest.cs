namespace Activecampaign.Requests.Templates;

/// <summary>
/// The inputs of the RetrieveATemplate operation.
/// </summary>
public sealed record RetrieveATemplateRequest
{
    /// <summary>
    /// ID of the template to retrieve
    /// </summary>
    public required int Id { get; init; }
}
