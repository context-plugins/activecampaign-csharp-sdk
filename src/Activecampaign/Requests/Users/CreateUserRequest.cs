using Activecampaign.Models;

namespace Activecampaign.Requests.Users;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserRequest
{
    public UsersRequest? Body { get; init; }
}
