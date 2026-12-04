using System;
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
using Activecampaign.Requests.Segments;

namespace Activecampaign.Api;

/// <summary>
/// Segment JSON structure is extremely flexible. Only segments that are supported by the segment-builder are guaranteed to work as expected. Specific Conditions types only support a subset of FieldDO and AggregateDO options. Please refer to your account's /app/segments/segment-builder page to verify what Segment JSON configurations are possible.
/// </summary>
public sealed class Segments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Segments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSegmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The Segment JSON structure is extremely flexible; Only segments that are supported by the segment-builder are guaranteed to work as expected. Specific Condition types only support a subset of FieldDO and AggregateDO options. Please refer to your account's /app/segments/segment-builder page to verify what Segment JSON configurations are possible.
    /// </remarks>
    public Task<RootSuccessDo> CreateSegment(CreateSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RootSuccessDo>(),
            CreateSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a Segment by SegmentId including its historic versions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSegmentError"/> when the server returns an error response.</exception>
    public Task<RootSuccessDo> DeleteSegment(DeleteSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<RootSuccessDo>(),
            DeleteSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a Segment's Historic Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentHistoricError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a Segment as it existed at the given point in time. Only segments with non-numeric SegmentIds are supported
    /// </remarks>
    public Task<RootSuccessDo> GetSegmentHistoric(GetSegmentHistoricRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2/{segmentId}/createdDate/{timestamp}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("timestamp", request.Timestamp)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RootSuccessDo>(),
            GetSegmentHistoricError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve a Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveSegmentError"/> when the server returns an error response.</exception>
    public Task<RootSuccessDo> RetrieveSegment(RetrieveSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RootSuccessDo>(),
            RetrieveSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revert a Segment to a Historic Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SegmentRevertToHistoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Revert a segment to how it looked at a specific point in time. Only segments with non-numeric SegmentIds are supported
    /// </remarks>
    public Task<RootSuccessDo> SegmentRevertToHistory(SegmentRevertToHistoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2/{segmentId}/createdDate/{timestamp}"),
            [new TemplateParam("segmentId", request.SegmentId), new TemplateParam("timestamp", request.Timestamp)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<RootSuccessDo>(),
            SegmentRevertToHistoryError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootSuccessDo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSegmentError"/> when the server returns an error response.</exception>
    public Task<RootSuccessDo> UpdateSegment(UpdateSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/segmentsV2/{segmentId}"),
            [new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RootSuccessDo>(),
            UpdateSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
