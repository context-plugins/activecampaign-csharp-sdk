using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.SavedSegmentSummaries;

namespace Activecampaign.Api;

/// <summary>
/// Saved Segments have a name and are visible on the app/segments page. Saved Segments have Summaries
/// </summary>
public sealed class SavedSegmentSummaries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SavedSegmentSummaries(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Summaries for Saved Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentSummaryRootDoWithData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSavedSegmentSummariesError"/> when the server returns an error response.</exception>
    public Task<SegmentSummaryRootDoWithData> GetSavedSegmentSummaries(GetSavedSegmentSummariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/audiences"),
            [],
            [
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("sort", request.Sort),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentSummaryRootDoWithData>(),
            GetSavedSegmentSummariesError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a Saved Segment's Summary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentSummaryRootDoWithData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSavedSegmentSummariesByIdError"/> when the server returns an error response.</exception>
    public Task<SegmentSummaryRootDoWithData> GetSavedSegmentSummariesById(GetSavedSegmentSummariesByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/audiences/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentSummaryRootDoWithData>(),
            GetSavedSegmentSummariesByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
