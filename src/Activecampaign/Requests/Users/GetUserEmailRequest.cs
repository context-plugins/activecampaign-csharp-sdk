namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the GetUserEmail operation.
/// </summary>
public sealed record GetUserEmailRequest
{
    /// <summary>
    /// Email address of the user you want to view
    /// </summary>
    public required string Email { get; init; }
}
