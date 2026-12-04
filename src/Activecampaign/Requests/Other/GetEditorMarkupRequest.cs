namespace Activecampaign.Requests.Other;

/// <summary>
/// The inputs of the GetEditorMarkup operation.
/// </summary>
public sealed record GetEditorMarkupRequest
{
    /// <summary>
    /// required
    /// </summary>
    public required int MessageId { get; init; }
}
