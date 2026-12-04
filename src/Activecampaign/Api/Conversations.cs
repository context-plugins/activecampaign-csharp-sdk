using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.ErrorResponse;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Models;
using Activecampaign.Requests.Conversations;

namespace Activecampaign.Api;

public sealed class Conversations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Conversations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Conversations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedConversationReadSimpleList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Conversations.
    /// </remarks>
    public Task<PaginatedConversationReadSimpleList> ListConversations(ListConversationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/inbox/conversation"),
            [],
            [
                new Param("contact", request.Contact),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedConversationReadSimpleList>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially Update a Conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationEdit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Partially update a Conversation
    /// </remarks>
    public Task<ConversationEdit> PartiallyUpdateAConversation(PartiallyUpdateAConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/inbox/conversation/{id}/update"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("contact", request.Contact),
                new Param("status", request.Status),
                new Param("assigned", request.Assigned),
                new Param("tags", request.Tags),
                new Param("created_on", request.CreatedOn),
                new Param("source", request.Source),
                new Param("assigned_team", request.AssignedTeam),
                new Param("channel", request.Channel)),
            JsonResponse.Create<ConversationEdit>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a conversation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ConversationEdit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Conversation
    /// </remarks>
    public Task<ConversationEdit> UpdateAConversation(UpdateAConversationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/inbox/conversation/{id}/update"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("contact", request.Contact),
                new Param("assigned", request.Assigned),
                new Param("created_on", request.CreatedOn),
                new Param("source", request.Source),
                new Param("status", request.Status),
                new Param("tags", request.Tags),
                new Param("assigned_team", request.AssignedTeam),
                new Param("channel", request.Channel)),
            JsonResponse.Create<ConversationEdit>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);
}
