namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the RetrieveAnAccount operation.
/// </summary>
public sealed record RetrieveAnAccountRequest
{
    /// <summary>
    /// Account's ID
    /// </summary>
    public required int Id { get; init; }
}
