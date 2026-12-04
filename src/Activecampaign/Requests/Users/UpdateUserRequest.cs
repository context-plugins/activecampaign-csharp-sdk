using Activecampaign.Models;

namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the UpdateUser operation.
/// </summary>
public sealed record UpdateUserRequest
{
    /// <summary>
    /// ID of the user
    /// </summary>
    public required int Id { get; init; }

    public UsersRequestUpdateUser? Body { get; init; }
}
