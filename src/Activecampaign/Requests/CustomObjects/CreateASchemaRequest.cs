using Activecampaign.Models;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the CreateASchema operation.
/// </summary>
public sealed record CreateASchemaRequest
{
    public CustomObjectsSchemasRequest? Body { get; init; }
}
