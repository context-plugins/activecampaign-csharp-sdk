using Activecampaign.Models;

namespace Activecampaign.Requests.Groups;

/// <summary>
/// The inputs of the CreateACustomFieldGroup operation.
/// </summary>
public sealed record CreateACustomFieldGroupRequest
{
    /// <summary>
    /// Field Group Name
    /// </summary>
    public string? GroupDefinitionLabel { get; init; }

    /// <summary>
    /// The order the custom field group will be shown
    /// </summary>
    public int? GroupDefinitionOrdernum { get; init; }

    /// <summary>
    /// The group type (see note)
    /// </summary>
    public int? GroupDefinitionGroupType { get; init; }

    public GroupDefinitionsRequest? Body { get; init; }
}
