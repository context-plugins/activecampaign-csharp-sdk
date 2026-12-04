using System.ComponentModel.DataAnnotations;
using Activecampaign.Models;

namespace Activecampaign.Requests.InsightCards;

/// <summary>
/// The inputs of the PatchInsightCardsUpdateState operation.
/// </summary>
public sealed record PatchInsightCardsUpdateStateRequest
{
    [RegularExpression("[0-9a-f]{8}-[0-9a-f]{4}-7[0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}")]
    public required string Id { get; init; }

    public required UpdateStateInsightCardRequest Body { get; init; }
}
