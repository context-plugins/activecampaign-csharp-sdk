using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.CountHistory;

namespace Activecampaign.Api;

public sealed class CountHistory
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal CountHistory(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Retrieve all result counts for the given segment that were ran without an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentCountHistoryResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCountHistoryBySegmentIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Up to 50 results will be returned at once. To get the next page, request again with the last result's timestamp formatted as an EPOCH seconds value
    /// </remarks>
    public Task<SegmentCountHistoryResponseRootDo> GetCountHistoryBySegmentId(GetCountHistoryBySegmentIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentsV2/{segmentId}/count-history"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentCountHistoryResponseRootDo>(),
            GetCountHistoryBySegmentIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve all result counts for the given segment that were ran without an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentCountHistoryResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCountHistoryWithTimestampError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Up to 50 results will be returned at once. To get the next page, request again with the last result's timestamp formatted as an EPOCH seconds value
    /// </remarks>
    public Task<SegmentCountHistoryResponseRootDo> GetCountHistoryWithTimestamp(GetCountHistoryWithTimestampRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentsV2/{segmentId}/count-history/{timestamp}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("timestamp", request.Timestamp)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentCountHistoryResponseRootDo>(),
            GetCountHistoryWithTimestampError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
