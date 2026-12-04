namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the PatchNewEndpoint operation.
/// </summary>
public sealed record PatchNewEndpointRequest
{
    public required string VariableId { get; init; }
}
