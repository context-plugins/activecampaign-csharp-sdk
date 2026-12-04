namespace Activecampaign.Requests.Addresses;

/// <summary>
/// The inputs of the DeleteAnAddress operation.
/// </summary>
public sealed record DeleteAnAddressRequest
{
    /// <summary>
    /// ID of the Address to delete
    /// </summary>
    public required int Id { get; init; }
}
