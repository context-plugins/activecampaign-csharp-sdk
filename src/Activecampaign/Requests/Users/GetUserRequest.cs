namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the GetUser operation.
/// </summary>
public sealed record GetUserRequest
{
    /// <summary>
    /// ID of the user you want to view
    /// </summary>
    public required int Id { get; init; }
}
