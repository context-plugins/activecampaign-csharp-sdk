namespace Activecampaign.Requests.Automations;

/// <summary>
/// The inputs of the GetAutomations1 operation.
/// </summary>
public sealed record GetAutomations1Request
{
    public string AutomationId { get; init; } = "Id of the automation to be retrieved";
}
