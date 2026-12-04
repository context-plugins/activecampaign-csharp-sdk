namespace Activecampaign.Requests.Automations;

/// <summary>
/// The inputs of the GetAutomationsById operation.
/// </summary>
public sealed record GetAutomationsByIdRequest
{
    public string Id { get; init; } = "ID of the automation to be retrieved";
}
