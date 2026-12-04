namespace Activecampaign.Requests.Accounts;

/// <summary>
/// The inputs of the DeleteAnAccount operation.
/// </summary>
public sealed record DeleteAnAccountRequest
{
    /// <summary>
    /// Account's id
    /// </summary>
    public required int Id { get; init; }
}
