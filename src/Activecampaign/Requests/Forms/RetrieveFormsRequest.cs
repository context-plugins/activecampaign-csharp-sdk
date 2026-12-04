namespace Activecampaign.Requests.Forms;

/// <summary>
/// The inputs of the RetrieveForms operation.
/// </summary>
public sealed record RetrieveFormsRequest
{
    /// <summary>
    /// ID of the form to retrieve
    /// </summary>
    public required string Id { get; init; }
}
