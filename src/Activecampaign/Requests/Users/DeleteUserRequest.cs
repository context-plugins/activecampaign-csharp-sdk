namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserRequest
{
    /// <summary>
    /// ID of the user you wish to delete
    /// </summary>
    public required int Id { get; init; }
}
