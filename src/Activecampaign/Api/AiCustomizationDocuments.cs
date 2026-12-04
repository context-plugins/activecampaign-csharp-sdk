using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.AiCustomizationDocuments;

namespace Activecampaign.Api;

/// <summary>
/// Manage documents attached to AI customization profiles.
/// </summary>
public sealed class AiCustomizationDocuments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AiCustomizationDocuments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete document by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAiCustomizationsDocumentsDeleteError"/> when the server returns an error response.</exception>
    public Task DeleteAiCustomizationsDocumentsDelete(DeleteAiCustomizationsDocumentsDeleteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents/{document_id}"),
            [new TemplateParam("profile_id", request.ProfileId), new TemplateParam("document_id", request.DocumentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAiCustomizationsDocumentsDeleteError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a presigned download URL for a document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DocumentDownloadUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsDocumentsDownloadError"/> when the server returns an error response.</exception>
    public Task<DocumentDownloadUrlResponse> GetAiCustomizationsDocumentsDownload(GetAiCustomizationsDocumentsDownloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents/{document_id}/download"),
            [new TemplateParam("profile_id", request.ProfileId), new TemplateParam("document_id", request.DocumentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DocumentDownloadUrlResponse>(),
            GetAiCustomizationsDocumentsDownloadError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get document by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDocumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsDocumentsGetError"/> when the server returns an error response.</exception>
    public Task<ProfileDocumentResponse> GetAiCustomizationsDocumentsGet(GetAiCustomizationsDocumentsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents/{document_id}"),
            [new TemplateParam("profile_id", request.ProfileId), new TemplateParam("document_id", request.DocumentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDocumentResponse>(),
            GetAiCustomizationsDocumentsGetError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of documents for a profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDocumentListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsDocumentsListError"/> when the server returns an error response.</exception>
    public Task<ProfileDocumentListResponse> GetAiCustomizationsDocumentsList(GetAiCustomizationsDocumentsListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents"),
            [new TemplateParam("profile_id", request.ProfileId)],
            [new Param("page", request.Page), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileDocumentListResponse>(),
            GetAiCustomizationsDocumentsListError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update document by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDocumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAiCustomizationsDocumentsUpdateError"/> when the server returns an error response.</exception>
    public Task<ProfileDocumentResponse> PatchAiCustomizationsDocumentsUpdate(PatchAiCustomizationsDocumentsUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents/{document_id}"),
            [new TemplateParam("profile_id", request.ProfileId), new TemplateParam("document_id", request.DocumentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileDocumentResponse>(),
            PatchAiCustomizationsDocumentsUpdateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload a document to a profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileDocumentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAiCustomizationsDocumentsUploadError"/> when the server returns an error response.</exception>
    public Task<ProfileDocumentResponse> PostAiCustomizationsDocumentsUpload(PostAiCustomizationsDocumentsUploadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/documents"),
            [new TemplateParam("profile_id", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("description", request.Description),
                new MultipartParam("tags", request.Tags)),
            JsonResponse.Create<ProfileDocumentResponse>(),
            PostAiCustomizationsDocumentsUploadError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
