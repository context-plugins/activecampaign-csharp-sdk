namespace Activecampaign.Requests.Forms;

/// <summary>
/// The inputs of the PutFormsId operation.
/// </summary>
public sealed record PutFormsIdRequest
{
    public required int Id { get; init; }
}
