using Activecampaign.Models;

namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the CreateVariable operation.
/// </summary>
public sealed record CreateVariableRequest
{
    public PersonalizationsRequest? Body { get; init; }
}
