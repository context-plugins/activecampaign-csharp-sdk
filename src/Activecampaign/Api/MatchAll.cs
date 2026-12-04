using System;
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
using Activecampaign.Requests.MatchAll;

namespace Activecampaign.Api;

/// <summary>
/// Return all Contact id's that match the given Segment and provided Additional Criteria
/// </summary>
public sealed class MatchAll
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MatchAll(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Create a Match All Request for a new Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchAllResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMatchAllRequestError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Find all Contact Id's that match the given Segment. The provided segment will be saved with a 24 hour TTL. A new match-all request will be initiated. If results are not ready within 4 seconds, a response that lacks a result-set will be returned. Use the returned segmentId and runId to poll and check back later to see if the result-set is ready.
    /// </remarks>
    public Task<MatchAllResponseRootDo> CreateMatchAllRequest(CreateMatchAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentMatchAll"),
            [],
            [
                new Param("sort", request.Sort),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("instant", request.Instant),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MatchAllResponseRootDo>(),
            CreateMatchAllRequestError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Match All Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchAllResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMatchAllRequestWithSegmentIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A new match-all request will be initiated. If results are not ready within 4 seconds, a response that lacks a result-set will be returned and the response's <c>is_ready</c> attribute will be equal to <c>false</c>. Use the returned segmentId and runId to poll and check back later to see if the result-set is ready
    /// </remarks>
    public Task<MatchAllResponseRootDo> CreateMatchAllRequestWithSegmentId(CreateMatchAllRequestWithSegmentIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentMatchAll/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [
                new Param("sort", request.Sort),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("instant", request.Instant),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchAllResponseRootDo>(),
            CreateMatchAllRequestWithSegmentIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Match Some Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchAllResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="FindContactIdByAcPlayloadError"/> when the server returns an error response.</exception>
    public Task<MatchAllResponseRootDo> FindContactIdByAcPlayload(FindContactIdByAcPlayloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentMatchSome/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [
                new Param("sort", request.Sort),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("instant", request.Instant),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MatchAllResponseRootDo>(),
            FindContactIdByAcPlayloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Return Match All result-set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchAllResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResultSetByIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// If the result-set is not ready yet, the response's <c>is_ready</c> attribute will be equal to <c>false</c>. The match-all request has errored out if the <c>is_ready</c> attribute is false and the <c>run_id_end</c> attribute contains a valid timestamp`; when this occurs please try your request again or alert the support team. If either the RunId or the SegmentId have expired or otherwise do not exist, a 404 with error details will be returned.
    /// <para>
    /// result-sets are cached and returned in the same <c>sort</c> order that's requested. If the <c>sort</c> param is not provided it defaults to <c>id</c>. You can specify a different <c>sort</c> order than the original request, however this will break the result's cache for this <c>runId</c> and re-kick-off a new search for results using the same <c>runId</c>
    /// </para>
    /// </remarks>
    public Task<MatchAllResponseRootDo> GetResultSetById(GetResultSetByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentMatchAll/{segmentId}/{runId}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("runId", request.RunId)],
            [
                new Param("sort", request.Sort),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchAllResponseRootDo>(),
            GetResultSetByIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Return a Match Some result-set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchAllResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetResultSetByRunIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// If the result-set is not ready yet, the response's <c>is_ready</c> attribute will be equal to <c>false</c>. The match-all request has errored out if the <c>is_ready</c> attribute is false and the <c>run_id_end</c> attribute contains a valid timestamp`; when this occurs please try your request again or alert the support team. If either the RunId or the SegmentId have expired or otherwise do not exist, a 404 with error details will be returned.
    /// <para>
    /// Sorting is not supported for this endpoint. This endpoint can be used to pull results from a Match All or a Match Some request. The original sort value will be preserved and there is no risk kicking off a new request
    /// </para>
    /// </remarks>
    public Task<MatchAllResponseRootDo> GetResultSetByRunId(GetResultSetByRunIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultSegmentsCountHistoryApi("/api/3/segmentMatchSome/{segmentId}/{runId}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("runId", request.RunId)],
            [new Param("page", request.Page), new Param("page_size", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchAllResponseRootDo>(),
            GetResultSetByRunIdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
