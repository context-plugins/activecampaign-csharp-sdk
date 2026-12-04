namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the RetrieveAnAddress operation.
/// </summary>
public sealed record RetrieveAnAddressRequest
{
    /// <summary>
    /// ID of the Address to retrieve
    /// </summary>
    public required int Id { get; init; }
}
