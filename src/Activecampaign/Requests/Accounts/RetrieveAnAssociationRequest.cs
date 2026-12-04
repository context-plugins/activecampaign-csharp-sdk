namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the RetrieveAnAssociation operation.
/// </summary>
public sealed record RetrieveAnAssociationRequest
{
    /// <summary>
    /// Association's ID
    /// </summary>
    public required int Id { get; init; }
}
