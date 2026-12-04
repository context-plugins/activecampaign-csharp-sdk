using System.Text.Json.Serialization;
using Activecampaign.Core.Models;

namespace Activecampaign.Models;

public record DealStageDealStagesRequestUpdateADealStage
{
    /// <summary>
    /// Deal stage's title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Deal stage's pipeline id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    /// <summary>
    /// Order of the deal stage. If more than one deal stage share the same order value, the order of those deal stages may not be always the same
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order")]
    public int? Order { get; init; }

    /// <summary>
    /// Option and direction to be used to sort deals in the deal stage. The option and direction should be delimited by a space. Direction can be either "ASC" or "DESC". See <see href="#section-deal-stage-parameters-available-values">available options</see>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dealOrder")]
    public string? DealOrder { get; init; }

    /// <summary>
    /// What to show in upper-left corner of Deal Cards. See <see href="#section-deal-stage-parameters-available-values">available values</see>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion1")]
    public string? CardRegion1 { get; init; }

    /// <summary>
    /// What to show in upper-right corner of Deal Cards. See <see href="#section-deal-stage-parameters-available-values">available values</see>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion2")]
    public string? CardRegion2 { get; init; }

    /// <summary>
    /// Whether to show the avatar in Deal Cards. Can be one of <c>show-avatar</c> and <c>hide-avatar</c>. If set to <c>show-avatar</c>, deal cards will show the avatars. If set to <c>hide-avatar</c>, deal cards will hide the avatars
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion3")]
    public string? CardRegion3 { get; init; }

    /// <summary>
    /// What to show next to the avatar in Deal Cards. See <see href="#section-deal-stage-parameters-available-values">available values</see>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion4")]
    public string? CardRegion4 { get; init; }

    /// <summary>
    /// What to show in lower-right corner of Deal Cards. See <see href="#section-deal-stage-parameters-available-values">available values</see>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cardRegion5")]
    public string? CardRegion5 { get; init; }

    /// <summary>
    /// Deal Stage's color. 6-character HEX color code without the hashtag. e.g. "434343" to assign the hex color value "#434343"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    /// <summary>
    /// Deal stage's width in pixels, without <c>px</c> unit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("width")]
    public int? Width { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
