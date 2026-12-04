using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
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
using Activecampaign.Requests.Deals;

namespace Activecampaign.Api;

public sealed class Deals
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Deals(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Bulk Create a Custom Deal Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataBulkCreateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataBulkCreateResponse> BulkCreateACustomDealFieldValue(BulkCreateACustomDealFieldValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData/bulkCreate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldDataBulkCreateResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Bulk Update a Custom Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataBulkUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataBulkUpdateResponse> BulkUpdateACustomFieldValue(BulkUpdateACustomFieldValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData/bulkUpdate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldDataBulkUpdateResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Bulk Update Deal Owners
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealsBulkUpdateResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BulkUpdateDealOwnersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing deal
    /// </remarks>
    public Task<DealsBulkUpdateResponse> BulkUpdateDealOwners(BulkUpdateDealOwnersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/bulkUpdate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealsBulkUpdateResponse>(),
            BulkUpdateDealOwnersError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateADealNewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new deal
    /// </remarks>
    public Task<JsonElement> CreateADealNew(CreateADealNewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            CreateADealNewError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Deal Note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealsNotesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new note for a deal
    /// </remarks>
    public Task<DealsNotesResponse> CreateADealNote(CreateADealNoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealsNotesResponse>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Deal Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealRolesResponseCreateADealRole"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateADealRoleError"/> when the server returns an error response.</exception>
    public Task<DealRolesResponseCreateADealRole> CreateADealRole(CreateADealRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealRoles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealRolesResponseCreateADealRole>(),
            CreateADealRoleError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealStagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateADealStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new stage for a pipeline
    /// </remarks>
    public Task<DealStagesResponse> CreateADealStage(CreateADealStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages"),
            [],
            [new Param("reorder", request.Reorder)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealStagesResponse>(),
            CreateADealStageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Task Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasktypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateADealTaskTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new task type
    /// </remarks>
    public Task<DealTasktypesResponse> CreateADealTaskType(CreateADealTaskTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealTasktypesResponse>(),
            CreateADealTaskTypeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAPipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new pipeline
    /// </remarks>
    public Task<DealGroupsResponse> CreateAPipeline(CreateAPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealGroupsResponse>(),
            CreateAPipelineError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Custom Field Meta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldMetaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCustomDealFieldMetaError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldMetaResponse> CreateCustomDealFieldMeta(CreateCustomDealFieldMetaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldMeta"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldMetaResponse>(),
            CreateCustomDealFieldMetaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Custom Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateCustomDealFieldValueError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataResponse> CreateCustomDealFieldValue(CreateCustomDealFieldValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldDataResponse>(),
            CreateCustomDealFieldValueError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new task
    /// </remarks>
    public Task<JsonElement> CreateTask(CreateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            CreateTaskError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Custom Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataResponseDeleteACustomDealFieldData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteACustomDealFieldDataError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataResponseDeleteACustomDealFieldData> DeleteACustomDealFieldData(DeleteACustomDealFieldDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldDataResponseDeleteACustomDealFieldData>(),
            DeleteACustomDealFieldDataError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Custom Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldMetaResponseDeleteACustomDealFieldMeta"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteACustomDealFieldMetaError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldMetaResponseDeleteACustomDealFieldMeta> DeleteACustomDealFieldMeta(DeleteACustomDealFieldMetaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldMeta/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldMetaResponseDeleteACustomDealFieldMeta>(),
            DeleteACustomDealFieldMetaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteADealError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing deal
    /// </remarks>
    public Task<JsonElement> DeleteADeal(DeleteADealRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DeleteADealError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Deal Role
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteADealRoleError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteADealRole(DeleteADealRoleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealRoles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteADealRoleError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing stage
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteADealStage(DeleteADealStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Task Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteADealTaskTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing task type
    /// </remarks>
    public Task DeleteADealTaskType(DeleteADealTaskTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteADealTaskTypeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing pipeline
    /// </remarks>
    public Task<JsonElement> DeleteAPipeline(DeleteAPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroups/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an existing task
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteTask(DeleteTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteTaskError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasksResponseGetTask"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing task
    /// </remarks>
    public Task<DealTasksResponseGetTask> GetTask(GetTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealTasksResponseGetTask>(),
            GetTaskError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Custom Field Values
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataResponseListAllCustomFielddataFieldValues"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataResponseListAllCustomFielddataFieldValues> ListAllCustomFielddataFieldValues(ListAllCustomFielddataFieldValuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData"),
            [],
            [new Param("filters[dealId]", request.FiltersDealId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldDataResponseListAllCustomFielddataFieldValues>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Deal Activities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDealActivitiesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// View a recent activity for Deals. A specific deal's activity can also be viewed using /api/3/deals/[dealID]/dealActivities.
    /// </remarks>
    public Task<JsonElement> ListAllDealActivities(ListAllDealActivitiesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealActivities"),
            [],
            [
                new Param("exclude", request.Exclude),
                new Param("deal", request.Deal),
                new Param("filters[data_type]", request.FiltersDataType),
                new Param("filters[data_id]", request.FiltersDataId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            ListAllDealActivitiesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Deal Roles
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealRolesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDealRolesError"/> when the server returns an error response.</exception>
    public Task<DealRolesResponse> ListAllDealRoles(ListAllDealRolesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealRoles"),
            [],
            [new Param("search", request.Search)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealRolesResponse>(),
            ListAllDealRolesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Stages
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealStagesResponseListAllDealStages"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDealStagesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing stages
    /// </remarks>
    public Task<DealStagesResponseListAllDealStages> ListAllDealStages(ListAllDealStagesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages"),
            [],
            [
                new Param("filters[title]", request.FiltersTitle),
                new Param("filters[d_groupid]", request.FiltersDGroupid),
                new Param("orders[title]", request.OrdersTitle),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealStagesResponseListAllDealStages>(),
            ListAllDealStagesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Task Types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasktypesResponseListAllDealTaskTypes"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDealTaskTypesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing task types
    /// </remarks>
    public Task<DealTasktypesResponseListAllDealTaskTypes> ListAllDealTaskTypes(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealTasktypesResponseListAllDealTaskTypes>(),
            ListAllDealTaskTypesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Deals
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDealsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing deals
    /// </remarks>
    public Task<DealsResponse> ListAllDeals(ListAllDealsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals"),
            [],
            [
                new Param("filters[search]", request.FiltersSearch),
                new Param("filters[search_field]", request.FiltersSearchField),
                new Param("filters[title]", request.FiltersTitle),
                new Param("filters[stage]", request.FiltersStage),
                new Param("filters[group]", request.FiltersGroup),
                new Param("filters[status]", request.FiltersStatus),
                new Param("filters[owner]", request.FiltersOwner),
                new Param("filters[nextdate_range]", request.FiltersNextdateRange),
                new Param("filters[tag]", request.FiltersTag),
                new Param("filters[tasktype]", request.FiltersTasktype),
                new Param("filters[created_before]", request.FiltersCreatedBefore?.ToDate()),
                new Param("filters[created_after]", request.FiltersCreatedAfter?.ToDate()),
                new Param("filters[updated_before]", request.FiltersUpdatedBefore?.ToDate()),
                new Param("filters[updated_after]", request.FiltersUpdatedAfter?.ToDate()),
                new Param("filters[organization]", request.FiltersOrganization),
                new Param("filters[minimum_value]", request.FiltersMinimumValue),
                new Param("filters[maximum_value]", request.FiltersMaximumValue),
                new Param("filters[score_greater_than]", request.FiltersScoreGreaterThan),
                new Param("filters[score_less_than]", request.FiltersScoreLessThan),
                new Param("filters[score]", request.FiltersScore),
                new Param("orders[title]", request.OrdersTitle),
                new Param("orders[value]", request.OrdersValue),
                new Param("orders[cdate]", request.OrdersCdate),
                new Param("orders[contact_name]", request.OrdersContactName),
                new Param("orders[contact_orgname]", request.OrdersContactOrgname),
                new Param("orders[next-action]", request.OrdersNextAction),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealsResponse>(),
            ListAllDealsError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Pipelines
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealGroupsResponseListAllPipelines"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllPipelinesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all existing pipelines
    /// </remarks>
    public Task<DealGroupsResponseListAllPipelines> ListAllPipelines(ListAllPipelinesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroups"),
            [],
            [
                new Param("filters[title]", request.FiltersTitle),
                new Param("filters[have_stages]", request.FiltersHaveStages),
                new Param("orders[title]", request.OrdersTitle),
                new Param("orders[popular]", request.OrdersPopular),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealGroupsResponseListAllPipelines>(),
            ListAllPipelinesError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllTasksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a list of existing tasks
    /// </remarks>
    public Task<DealTasksResponse> ListAllTasks(ListAllTasksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasks"),
            [],
            [
                new Param("filters[title]", request.FiltersTitle),
                new Param("filters[reltype]", request.FiltersReltype),
                new Param("filters[relid]", request.FiltersRelid),
                new Param("filters[status]", request.FiltersStatus),
                new Param("filters[note]", request.FiltersNote),
                new Param("filters[duedate]", request.FiltersDuedate?.ToDate()),
                new Param("filters[d_tasktypeid]", request.FiltersDTasktypeid),
                new Param("filters[userid]", request.FiltersUserid),
                new Param("filters[due_after]", request.FiltersDueAfter),
                new Param("Fitlers[due_before]", request.FitlersDueBefore),
                new Param("filters[duedate_range]", request.FiltersDuedateRange),
                new Param("filters[assignee_userid]", request.FiltersAssigneeUserid),
                new Param("filters[outcome_id]", request.FiltersOutcomeId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealTasksResponse>(),
            ListAllTasksError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Move Tasks to Another Task Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasktypesDealTasksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MoveDealTasksToAnotherDealTaskTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Move tasks to a different task type
    /// </remarks>
    public Task<DealTasktypesDealTasksResponse> MoveDealTasksToAnotherDealTaskType(MoveDealTasksToAnotherDealTaskTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes/{id}/dealTasks"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealTasktypesDealTasksResponse>(),
            MoveDealTasksToAnotherDealTaskTypeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Move Deals to Another Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealStagesDealsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MoveDealsToAnotherDealStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Move all deals in one stage to another stage
    /// </remarks>
    public Task<DealStagesDealsResponse> MoveDealsToAnotherDealStage(MoveDealsToAnotherDealStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages/{id}/deals"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealStagesDealsResponse>(),
            MoveDealsToAnotherDealStageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Custom Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldMetaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveACustomDealFieldMetaError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldMetaResponse> RetrieveACustomDealFieldMeta(RetrieveACustomDealFieldMetaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldMeta/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldMetaResponse>(),
            RetrieveACustomDealFieldMetaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Custom Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveACustomDealFieldValueError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataResponse> RetrieveACustomDealFieldValue(RetrieveACustomDealFieldValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldDataResponse>(),
            RetrieveACustomDealFieldValueError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealsResponseRetrieveADeal"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing deal
    /// </remarks>
    public Task<DealsResponseRetrieveADeal> RetrieveADeal(RetrieveADealRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealsResponseRetrieveADeal>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealStagesResponseRetrieveADealStage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveADealStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing stage
    /// </remarks>
    public Task<DealStagesResponseRetrieveADealStage> RetrieveADealStage(RetrieveADealStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealStagesResponseRetrieveADealStage>(),
            RetrieveADealStageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Task Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasktypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveADealTaskTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing task type
    /// </remarks>
    public Task<DealTasktypesResponse> RetrieveADealTaskType(RetrieveADealTaskTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealTasktypesResponse>(),
            RetrieveADealTaskTypeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealGroupsResponseRetrieveAPipeline"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveAPipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve an existing pipeline
    /// </remarks>
    public Task<DealGroupsResponseRetrieveAPipeline> RetrieveAPipeline(RetrieveAPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroups/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealGroupsResponseRetrieveAPipeline>(),
            RetrieveAPipelineError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Custom Fields
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta> RetrieveAllCustomDealFieldMeta(RetrieveAllCustomDealFieldMetaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldMeta"),
            [],
            [new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealCustomFieldMetaResponseRetrieveAllCustomDealFieldMeta>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve Inaccessible Pipelines by User
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealGroupGetInaccessibleDealGroupsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveInaccessiblePipelinesByUserError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve pipelines that given user doesn't have access to
    /// </remarks>
    public Task<DealGroupGetInaccessibleDealGroupsResponse> RetrieveInaccessiblePipelinesByUser(RetrieveInaccessiblePipelinesByUserRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroup/get_inaccessible_deal_groups"),
            [],
            [new Param("dealIds[]", request.DealIds), new Param("userId", request.UserId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DealGroupGetInaccessibleDealGroupsResponse>(),
            RetrieveInaccessiblePipelinesByUserError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Custom Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldMetaResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateACustomDealFieldMetaError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldMetaResponse> UpdateACustomDealFieldMeta(UpdateACustomDealFieldMetaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldMeta/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldMetaResponse>(),
            UpdateACustomDealFieldMetaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Custom Field Value
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealCustomFieldDataResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateACustomDealFieldValueError"/> when the server returns an error response.</exception>
    public Task<DealCustomFieldDataResponse> UpdateACustomDealFieldValue(UpdateACustomDealFieldValueRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealCustomFieldData/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealCustomFieldDataResponse>(),
            UpdateACustomDealFieldValueError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Deal
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateADealNewError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing deal
    /// </remarks>
    public Task<JsonElement> UpdateADealNew(UpdateADealNewRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            UpdateADealNewError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Deal Note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealsNotesResponseUpdateADealNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing note for a deal
    /// </remarks>
    public Task<DealsNotesResponseUpdateADealNote> UpdateADealNote(UpdateADealNoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/deals/{id}/notes/{noteId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("noteId", request.NoteId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealsNotesResponseUpdateADealNote>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealStagesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateADealStageError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing stage
    /// </remarks>
    public Task<DealStagesResponse> UpdateADealStage(UpdateADealStageRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealStages/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("reorder", request.Reorder)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealStagesResponse>(),
            UpdateADealStageError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Task Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealTasktypesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateADealTaskTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing task type
    /// </remarks>
    public Task<DealTasktypesResponse> UpdateADealTaskType(UpdateADealTaskTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasktypes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealTasktypesResponse>(),
            UpdateADealTaskTypeError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Pipeline
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DealGroupsResponseUpdateAPipeline"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAPipelineError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing pipeline
    /// </remarks>
    public Task<DealGroupsResponseUpdateAPipeline> UpdateAPipeline(UpdateAPipelineRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealGroups/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DealGroupsResponseUpdateAPipeline>(),
            UpdateAPipelineError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateTaskError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an existing task
    /// </remarks>
    public Task<JsonElement> UpdateTask(UpdateTaskRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dealTasks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<JsonElement>(),
            UpdateTaskError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
