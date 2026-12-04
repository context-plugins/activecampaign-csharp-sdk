using Activecampaign.Models;

namespace Activecampaign.Requests.CustomObjects;

/// <summary>
/// The inputs of the CreateAPublicSchema operation.
/// </summary>
public sealed record CreateAPublicSchemaRequest
{
    public CustomObjectsSchemasPublicRequest? Body { get; init; }
}
