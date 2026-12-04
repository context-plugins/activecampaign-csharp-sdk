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
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.Templates;

namespace Activecampaign.Api;

public sealed class Templates
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Templates(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete WhatsApp Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a WhatsApp Template by Id.
    /// </remarks>
    public Task DeleteWhatsAppTemplate(DeleteWhatsAppTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/channels/whatsapp/template/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get WhatsApp Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WhatsAppTemplateRead"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a WhatsApp Template by Id.
    /// </remarks>
    public Task<WhatsAppTemplateRead> GetWhatsAppTemplate(GetWhatsAppTemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/channels/whatsapp/template/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<WhatsAppTemplateRead>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List WhatsApp Templates
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedWhatsAppTemplateSimpleReadList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists WhatsApp Templates. You can search with the <c>name</c> and <c>status</c> fields using the <c>?seach=my-template-name</c> query parameter.
    /// </remarks>
    public Task<PaginatedWhatsAppTemplateSimpleReadList> ListWhatsAppTemplates(ListWhatsAppTemplatesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/channels/whatsapp/template"),
            [],
            [
                new Param("category", request.Category),
                new Param("category__in", request.CategoryIn, SerializationFormat.Csv),
                new Param("channel", request.Channel),
                new Param("channel__in", request.ChannelIn, SerializationFormat.Csv),
                new Param("ordering", request.Ordering),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("search", request.Search),
                new Param("status", request.Status),
                new Param("status__in", request.StatusIn, SerializationFormat.Csv),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedWhatsAppTemplateSimpleReadList>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send a WhatsApp Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WhatsAppTemplateSendPublicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Send a single WhatsApp message: select a template to use and call our endpoint with the recipient phone number and the variables the template needs. That's it!
    /// </remarks>
    public Task<WhatsAppTemplateSendPublicResponse> SendAWhatsAppTemplateMessage(SendAWhatsAppTemplateMessageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/channels/whatsapp/template/{id}/send"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("phone", request.Phone), new Param("variables", request.Variables)),
            JsonResponse.Create<WhatsAppTemplateSendPublicResponse>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update WhatsApp Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="WhatsAppTemplateRead"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a WhatsApp Template by Id.
    /// </remarks>
    public Task<WhatsAppTemplateRead> ChannelsWhatsappTemplateUpdate(ChannelsWhatsappTemplateUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/channels/whatsapp/template/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("language", request.Language),
                new Param("id", request.Id),
                new Param("category", request.Category),
                new Param("channel", request.Channel),
                new Param("components", request.Components),
                new Param("status", request.Status),
                new Param("rejected_reason", request.RejectedReason),
                new Param("is_deleted", request.IsDeleted),
                new Param("is_sample", request.IsSample),
                new Param("show_in_sandbox", request.ShowInSandbox)),
            JsonResponse.Create<WhatsAppTemplateRead>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Template
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TemplatesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveATemplateError"/> when the server returns an error response.</exception>
    public Task<TemplatesResponse> RetrieveATemplate(RetrieveATemplateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/templates/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TemplatesResponse>(),
            RetrieveATemplateError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
