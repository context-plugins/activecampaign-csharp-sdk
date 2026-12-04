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
using Activecampaign.Requests.MatchOne;

namespace Activecampaign.Api;

/// <summary>
/// Evaluate Contact Id against the provided SegmentId. Returns <c>true</c> if Contact matches the given Segment
/// </summary>
public sealed class MatchOne
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MatchOne(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Match One Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateMatchOneRequestError"/> when the server returns an error response.</exception>
    public Task<MatchResponseRootDo> CreateMatchOneRequest(CreateMatchOneRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentMatch/{segmentId}/{contactId}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchResponseRootDo>(),
            CreateMatchOneRequestError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Check to see if a Contact matches a Segment using the given externalId
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchResponseRootDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SegmentMatchCheckByExternalIdError"/> when the server returns an error response.</exception>
    public Task<MatchResponseRootDo> SegmentMatchCheckByExternalId(SegmentMatchCheckByExternalIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentMatch/{segmentId}/{contactId}/{externalId}"),
            [
                new TemplateParam("segmentId", request.SegmentId),
                new TemplateParam("contactId", request.ContactId),
                new TemplateParam("externalId", request.ExternalId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchResponseRootDo>(),
            SegmentMatchCheckByExternalIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
