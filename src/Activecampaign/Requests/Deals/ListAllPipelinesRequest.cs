namespace Activecampaign.Requests.Deals;

/// <summary>
/// The inputs of the ListAllPipelines operation.
/// </summary>
public sealed record ListAllPipelinesRequest
{
    /// <summary>
    /// Filter by pipeline's title. The filter matches any pipeline titles that contain the provided title (i.e. "Contact" matches all of "In Contact", "To Contact", and "Contact Pipeline").
    /// </summary>
    public string? FiltersTitle { get; init; }

    /// <summary>
    /// Filter by whether pipelines have deal stages. Can be either <c>1</c> or <c>0</c>. If <c>1</c>, only pipelines with at least one stage will be returned.
    /// </summary>
    public int? FiltersHaveStages { get; init; }

    /// <summary>
    /// Order by Pipeline's title
    /// </summary>
    public string OrdersTitle { get; init; } = "ASC";

    /// <summary>
    /// Order by number of deals each pipeline has. If pipelines have same number of deals, pipelines' created dates are used to determine the order.
    /// </summary>
    public string OrdersPopular { get; init; } = "ASC";
}
