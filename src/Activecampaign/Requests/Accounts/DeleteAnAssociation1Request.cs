namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the DeleteAnAssociation1 operation.
/// </summary>
public sealed record DeleteAnAssociation1Request
{
    /// <summary>
    /// Association's ID
    /// </summary>
    public required int Id { get; init; }
}
