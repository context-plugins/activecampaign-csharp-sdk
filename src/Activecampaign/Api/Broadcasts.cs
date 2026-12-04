using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Extensions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.Broadcasts;

namespace Activecampaign.Api;

public sealed class Broadcasts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Broadcasts(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Create a New Broadcast Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBroadcastError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new SMS broadcast message
    /// </remarks>
    public Task<BroadcastMessage> CreateBroadcast(CreateBroadcastRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/broadcasts"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BroadcastMessage>(),
            CreateBroadcastError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete Broadcast Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteBroadcastError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs a soft-delete on the requested message
    /// </remarks>
    public Task<BroadcastMessage> DeleteBroadcast(DeleteBroadcastRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/broadcasts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<BroadcastMessage>(),
            DeleteBroadcastError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Get Broadcast Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBroadcastError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves the full details for one broadcast message
    /// </remarks>
    public Task<BroadcastMessage> GetBroadcast(GetBroadcastRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/broadcasts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BroadcastMessage>(),
            GetBroadcastError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Get All Broadcast Lists
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastListsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a paged list of all broadcast lists (SMS channel)
    /// </remarks>
    public Task<BroadcastListsResponse> ListBroadcastLists(ListBroadcastListsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/lists"),
            [],
            [
                new Param("offset", request.Offset),
                new Param("limit", request.Limit),
                new Param("filters[name]", request.FiltersName),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BroadcastListsResponse>(),
            RawErrorResponse.Instance,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Get All Broadcast Messages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBroadcastsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a paged list of all of a customer's broadcast messages with optional filtering
    /// </remarks>
    public Task<BroadcastListResponse> ListBroadcasts(ListBroadcastsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/broadcasts"),
            [],
            [
                new Param("offset", request.Offset),
                new Param("limit", request.Limit),
                new Param("filters[name]", request.FiltersName),
                new Param("filters[status]", request.FiltersStatus),
                new Param("filters[type]", request.FiltersType),
                new Param("orders[field]", request.OrdersField),
                new Param("start_date", request.StartDate?.ToDate()),
                new Param("end_date", request.EndDate?.ToDate()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BroadcastListResponse>(),
            ListBroadcastsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update Broadcast Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BroadcastMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBroadcastError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates an existing broadcast message
    /// </remarks>
    public Task<BroadcastMessage> UpdateBroadcast(UpdateBroadcastRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sms/broadcasts/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BroadcastMessage>(),
            UpdateBroadcastError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
