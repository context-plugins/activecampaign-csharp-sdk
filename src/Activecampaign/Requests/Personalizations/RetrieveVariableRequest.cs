namespace Activecampaign.Requests.Personalizations;

/// <summary>
/// The inputs of the RetrieveVariable operation.
/// </summary>
public sealed record RetrieveVariableRequest
{
    /// <summary>
    /// ID (int) of variable
    /// </summary>
    public required int VariableId { get; init; }
}
