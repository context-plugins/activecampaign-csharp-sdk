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
using Activecampaign.Requests.Flows;

namespace Activecampaign.Api;

public sealed class Flows
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Flows(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create a Flow Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlowExecutionEdit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Flow Execution of a Flow.
    /// </remarks>
    public Task<FlowExecutionEdit> CreateAFlowExecution(CreateAFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/flow/{id}/run"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("execute_for", request.ExecuteFor),
                new Param("contact_list", request.ContactList),
                new Param("has_priority", request.HasPriority)),
            JsonResponse.Create<FlowExecutionEdit>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Flow Execution
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlowExecutionReadDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Flow Execution by Id.
    /// </remarks>
    public Task<FlowExecutionReadDetail> GetFlowExecution(GetFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/flow-execution/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlowExecutionReadDetail>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Flow Execution Contact by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FlowExecutionContactReadDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get Flow Execution Contact by Id.
    /// </remarks>
    public Task<FlowExecutionContactReadDetail> GetFlowExecutionContact(GetFlowExecutionContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/flow-execution-contact/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FlowExecutionContactReadDetail>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Executions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedFlowExecutionListList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Flow Executions.
    /// </remarks>
    public Task<PaginatedFlowExecutionListList> ListFlowExecution(ListFlowExecutionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/flow-execution"),
            [],
            [
                new Param("flow", request.Flow),
                new Param("flow_version", request.FlowVersion),
                new Param("page", request.Page),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedFlowExecutionListList>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Flow Execution Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PaginatedFlowExecutionContactListSimpleList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists Flow Execution Contacts.
    /// </remarks>
    public Task<PaginatedFlowExecutionContactListSimpleList> ListFlowExecutionContact(ListFlowExecutionContactRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultWhatsAppConversationsApi("/channel/whatsapp/flow-execution-contact"),
            [],
            [
                new Param("contact", request.Contact),
                new Param("execution_steps__step_id", request.ExecutionStepsStepId),
                new Param("flow", request.Flow),
                new Param("flow_execution", request.FlowExecution),
                new Param("flow_version", request.FlowVersion),
                new Param("id", request.Id),
                new Param("is_active", request.IsActive),
                new Param("page", request.Page),
                new Param("page_size", request.PageSize),
                new Param("search", request.Search),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PaginatedFlowExecutionContactListSimpleList>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);
}
