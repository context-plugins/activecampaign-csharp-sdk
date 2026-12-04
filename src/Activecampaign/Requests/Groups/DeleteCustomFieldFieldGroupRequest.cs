using System.Text.Json;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the DeleteCustomFieldFieldGroup operation.
/// </summary>
public sealed record DeleteCustomFieldFieldGroupRequest
{
    /// <summary>
    /// Group ID
    /// </summary>
    public required string GroupId { get; init; }

    public JsonElement? Body { get; init; }
}
