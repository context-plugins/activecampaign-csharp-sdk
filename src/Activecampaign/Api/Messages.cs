using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.Messages;

namespace Activecampaign.Api;

public sealed class Messages
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Messages(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Create a Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateANewMessageError"/> when the server returns an error response.</exception>
    public Task<MessagesResponse> CreateANewMessage(CreateANewMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/messages"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MessagesResponse>(),
            CreateANewMessageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAMessageError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAMessage(DeleteAMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/messages/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAMessageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Messages
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagesResponseListAllMessages"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllMessagesError"/> when the server returns an error response.</exception>
    public Task<MessagesResponseListAllMessages> ListAllMessages(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/messages"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MessagesResponseListAllMessages>(),
            ListAllMessagesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagesResponseRetrieveAMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveAMessageError"/> when the server returns an error response.</exception>
    public Task<MessagesResponseRetrieveAMessage> RetrieveAMessage(RetrieveAMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/messages/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MessagesResponseRetrieveAMessage>(),
            RetrieveAMessageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Message
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MessagesResponseUpdateAMessage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAMessageError"/> when the server returns an error response.</exception>
    public Task<MessagesResponseUpdateAMessage> UpdateAMessage(UpdateAMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/messages/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MessagesResponseUpdateAMessage>(),
            UpdateAMessageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
