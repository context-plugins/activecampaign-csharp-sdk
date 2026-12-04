using System;
using System.Net.Http;
using System.Text.Json;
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
using Activecampaign.Models.AnyOf;
using Activecampaign.Requests.CustomObjects;

namespace Activecampaign.Api;

public sealed class CustomObjects
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomObjects(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ActiveCampaign Create a Child Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasChildResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAChildSchemaError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsSchemasChildResponse> CreateAChildSchema(CreateAChildSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/{id}/child"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsSchemasChildResponse>(),
            CreateAChildSchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Public Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasPublicResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAPublicSchemaError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsSchemasPublicResponse> CreateAPublicSchema(CreateAPublicSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/public"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomObjectsSchemasPublicResponse>(),
            CreateAPublicSchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create a Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasResponseWithSchema"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateASchemaError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsSchemasResponseWithSchema> CreateASchema(CreateASchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomObjectsSchemasResponseWithSchema>(),
            CreateASchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Create or Update Record
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsRecordsResponseCreateOrUpdateRecord"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateOrUpdateRecordError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsRecordsResponseCreateOrUpdateRecord> CreateOrUpdateRecord(CreateOrUpdateRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/records/{schemaId}"),
            [new TemplateParam("schemaId", request.SchemaId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomObjectsRecordsResponseCreateOrUpdateRecord>(),
            CreateOrUpdateRecordError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasFieldsResponseDeleteAField1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deleting a schema field is an irreversible process.
    /// <para>
    /// Assuming a valid <c>202 Accepted</c> response is received, any associated field data on associated records will immediately be unavailable to the user. There may be a small delay if record requests are in the midst of processing when the field delete request is issued.
    /// </para>
    /// <para>
    /// The deleted field id will *not* be immediately recycled for reuse. Users are encouraged to leverage the <c>?showFields=all</c> query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a <c>status: marked_for_deletion</c> attribute.
    /// </para>
    /// <para>
    /// The field delete operation is only permitted for admin users.
    /// Field deletion is not permitted on public or child schemas (private schemas only).
    /// </para>
    /// </remarks>
    public Task<CustomObjectsSchemasFieldsResponseDeleteAField1> DeleteAField1(DeleteAField1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/{schemaId}/fields/{fieldId}"),
            [new TemplateParam("schemaId", request.SchemaId), new TemplateParam("fieldId", request.FieldId)],
            [new Param("showFields", request.ShowFields)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsSchemasFieldsResponseDeleteAField1>(),
            RawErrorResponse.Instance,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Record by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteARecordError"/> when the server returns an error response.</exception>
    public Task<JsonElement> DeleteARecord(DeleteARecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/records/{schemaId}/{recordId}"),
            [new TemplateParam("schemaId", request.SchemaId), new TemplateParam("recordId", request.RecordId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DeleteARecordError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Record by External ID
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteARecordByExternalIdError"/> when the server returns an error response.</exception>
    public Task<JsonElement> DeleteARecordByExternalId(DeleteARecordByExternalIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/records/{schemaId}/external/{externalId}"),
            [new TemplateParam("schemaId", request.SchemaId), new TemplateParam("externalId", request.ExternalId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DeleteARecordByExternalIdError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Delete a Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteASchemaError"/> when the server returns an error response.</exception>
    public Task<JsonElement> DeleteASchema(DeleteASchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<JsonElement>(),
            DeleteASchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Get a Record by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsRecordsResponseGetASingleRecord"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetASingleRecordError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsRecordsResponseGetASingleRecord> GetASingleRecord(GetASingleRecordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/records/{schemaId}/{recordId}"),
            [new TemplateParam("schemaId", request.SchemaId), new TemplateParam("recordId", request.RecordId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsRecordsResponseGetASingleRecord>(),
            GetASingleRecordError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List All Schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllSchemasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve all schemas available within an account.
    /// <para>
    /// Users are encouraged to leverage the <c>?showFields=all</c> query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a <c>status: marked_for_deletion</c> attribute.
    /// </para>
    /// </remarks>
    public Task<CustomObjectsSchemasResponse> ListAllSchemas(ListAllSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas"),
            [],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("orders", request.Orders),
                new Param("filters", request.Filters),
                new Param("showFields", request.ShowFields),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsSchemasResponse>(),
            ListAllSchemasError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign List Records by Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsRecordsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRecordsCreatedFromASchemaError"/> when the server returns an error response.</exception>
    public Task<CustomObjectsRecordsResponse> ListRecordsCreatedFromASchema(ListRecordsCreatedFromASchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/records/{schemaId}"),
            [new TemplateParam("schemaId", request.SchemaId)],
            [
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("filters", request.Filters),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsRecordsResponse>(),
            ListRecordsCreatedFromASchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Retrieve a Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasResponseWithSchema"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RetrieveASchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a specific schema by id.
    /// <para>
    /// Users are encouraged to leverage the <c>?showFields=all</c> query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a <c>status: marked_for_deletion</c> attribute.
    /// </para>
    /// </remarks>
    public Task<CustomObjectsSchemasResponseWithSchema> RetrieveASchema(RetrieveASchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFields", request.ShowFields)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomObjectsSchemasResponseWithSchema>(),
            RetrieveASchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// ActiveCampaign Update a Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomObjectsSchemasResponseUpdateASchema"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateASchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Make an update to a given schema.
    /// <para>
    /// To delete a schema field, reference the field delete endpoint: https://developers.activecampaign.com/reference/delete-a-field-1
    /// </para>
    /// <para>
    /// Users are encouraged to leverage the <c>?showFields=all</c> query parameter when programmatically creating new schema fields, to ensure field id uniqueness. Fields that have been deleted will contain a <c>status: marked_for_deletion</c> attribute.
    /// </para>
    /// </remarks>
    public Task<CustomObjectsSchemasResponseUpdateASchema> UpdateASchema(UpdateASchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/customObjects/schemas/{schemaId}"),
            [new TemplateParam("schemaId", request.SchemaId)],
            [new Param("showFields", request.ShowFields)],
            [new HeaderParam("validateOnly", request.ValidateOnly), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomObjectsSchemasResponseUpdateASchema>(),
            UpdateASchemaError.Response,
            _auth.ApiToken,
            requestOptions,
            cancellationToken);
}
