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
using Activecampaign.Requests.MostRecentCountHistory;

namespace Activecampaign.Api;

public sealed class MostRecentCountHistory
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MostRecentCountHistory(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Retrieve the most recent result count for the given segments that were ran…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentCountHistoryResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRecentCountHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// One result per segment will be returned. Pagination not supported. Maximum 100 segmentIds per request. SegmentIds in the request that doesn't exist, will simply be ignored
    /// </remarks>
    public Task<SegmentCountHistoryResponseRootDo> GetRecentCountHistory(GetRecentCountHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentsV2/count-history"),
            [],
            [new Param("segmentIds", request.SegmentIds)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentCountHistoryResponseRootDo>(),
            GetRecentCountHistoryError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
