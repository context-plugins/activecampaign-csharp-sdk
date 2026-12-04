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
using Activecampaign.Requests.Tasks;

namespace Activecampaign.Api;

public sealed class Tasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Tasks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Create a Task Outcome
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskOutcomesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateATaskOutcomeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new task outcome
    /// </remarks>
    public Task<TaskOutcomesResponse> CreateATaskOutcome(CreateATaskOutcomeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskOutcomes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskOutcomesResponse>(),
            CreateATaskOutcomeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign WIP Create a Task Type - Outcome Relation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TasktypeOutcomeRelsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateATaskOutcome1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new task type
    /// </remarks>
    public Task<TasktypeOutcomeRelsResponse> CreateATaskOutcome1(CreateATaskOutcome1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasktypeOutcomeRels"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TasktypeOutcomeRelsResponse>(),
            CreateATaskOutcome1Error.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Task Reminder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateATaskReminderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new task reminder
    /// </remarks>
    public Task<JsonElement> CreateATaskReminder(CreateATaskReminderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskNotifications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            CreateATaskReminderError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Task Outcome
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteATaskOutcomeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing task outcome
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteATaskOutcome(DeleteATaskOutcomeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskOutccomes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteATaskOutcomeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Task Type - Outcome Relation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteATaskTypeOutcomeRelationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing task type - outcome relation
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteATaskTypeOutcomeRelation(DeleteATaskTypeOutcomeRelationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasktypeOutcomeRels/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteATaskTypeOutcomeRelationError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Task Outcomes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskOutcomesResponseListAllTaskOutcomes"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllTaskOutcomesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing task outcomes
    /// </remarks>
    public Task<TaskOutcomesResponseListAllTaskOutcomes> ListAllTaskOutcomes(ListAllTaskOutcomesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskOutcomes"),
            [],
            [new Param("filters[sentiment]", request.FiltersSentiment)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskOutcomesResponseListAllTaskOutcomes>(),
            ListAllTaskOutcomesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Task Type - Outcome Relations
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllTaskTypeOutcomeRelationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing task type - outcome relations
    /// </remarks>
    public Task<TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations> ListAllTaskTypeOutcomeRelations(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasktypeOutcomeRels"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TasktypeOutcomeRelsResponseListAllTaskTypeOutcomeRelations>(),
            ListAllTaskTypeOutcomeRelationsError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Task Outcome
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskOutcomesResponseRetrieveATaskOutcome"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveATaskOutcomeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing task outcome
    /// </remarks>
    public Task<TaskOutcomesResponseRetrieveATaskOutcome> RetrieveATaskOutcome(RetrieveATaskOutcomeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskOutcomes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TaskOutcomesResponseRetrieveATaskOutcome>(),
            RetrieveATaskOutcomeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Task Type - Outcome Relation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveATaskTypeOutcomeRelationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing task type - outcome relation
    /// </remarks>
    public Task<TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation> RetrieveATaskTypeOutcomeRelation(RetrieveATaskTypeOutcomeRelationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasktypeOutcomeRels/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TasktypeOutcomeRelsResponseRetrieveATaskTypeOutcomeRelation>(),
            RetrieveATaskTypeOutcomeRelationError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Task Outcome
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TaskOutccomesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateATaskOutcomeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing task outcome
    /// </remarks>
    public Task<TaskOutccomesResponse> UpdateATaskOutcome(UpdateATaskOutcomeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/taskOutccomes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TaskOutccomesResponse>(),
            UpdateATaskOutcomeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign WIP Update a Task Type - Outcome Relation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TasktypeOutcomeRelsResponseUpdateATaskOutcome1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateATaskOutcome1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing task type
    /// </remarks>
    public Task<TasktypeOutcomeRelsResponseUpdateATaskOutcome1> UpdateATaskOutcome1(UpdateATaskOutcome1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/tasktypeOutcomeRels/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TasktypeOutcomeRelsResponseUpdateATaskOutcome1>(),
            UpdateATaskOutcome1Error.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
