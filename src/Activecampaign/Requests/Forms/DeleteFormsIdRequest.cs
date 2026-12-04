namespace Activecampaign.Requests.Forms;

/// <summary>
/// The inputs of the DeleteFormsId operation.
/// </summary>
public sealed record DeleteFormsIdRequest
{
    /// <summary>
    /// form id
    /// </summary>
    public required int Id { get; init; }
}
