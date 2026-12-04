namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the GetUserUsername operation.
/// </summary>
public sealed record GetUserUsernameRequest
{
    /// <summary>
    /// Username of the user you want to view
    /// </summary>
    public required string Username { get; init; }
}
