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
using Activecampaign.Requests.AiCustomizationProfiles;

namespace Activecampaign.Api;

/// <summary>
/// Manage AI customization profiles.
/// </summary>
public sealed class AiCustomizationProfiles
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AiCustomizationProfiles(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete profile by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAiCustomizationsProfilesDeleteError"/> when the server returns an error response.</exception>
    public Task DeleteAiCustomizationsProfilesDelete(DeleteAiCustomizationsProfilesDeleteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAiCustomizationsProfilesDeleteError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get profile by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsProfilesGetError"/> when the server returns an error response.</exception>
    public Task<ProfileResponse> GetAiCustomizationsProfilesGet(GetAiCustomizationsProfilesGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileResponse>(),
            GetAiCustomizationsProfilesGetError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the AI customization profile assigned to a child account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiAiCustomizationsV1ProfilesChildAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsProfilesGetByChildAccountError"/> when the server returns an error response.</exception>
    public Task<ApiAiCustomizationsV1ProfilesChildAccountsResponse> GetAiCustomizationsProfilesGetByChildAccount(GetAiCustomizationsProfilesGetByChildAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/child-accounts/{childAccountId}"),
            [new TemplateParam("childAccountId", request.ChildAccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiAiCustomizationsV1ProfilesChildAccountsResponse>(),
            GetAiCustomizationsProfilesGetByChildAccountError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of AI customization profiles
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsProfilesListError"/> when the server returns an error response.</exception>
    public Task<ProfileListResponse> GetAiCustomizationsProfilesList(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProfileListResponse>(),
            GetAiCustomizationsProfilesListError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assign child accounts to a profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAiCustomizationsProfilesAssignAccountsError"/> when the server returns an error response.</exception>
    public Task PatchAiCustomizationsProfilesAssignAccounts(PatchAiCustomizationsProfilesAssignAccountsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles/{id}/accounts"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PatchAiCustomizationsProfilesAssignAccountsError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update profile by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAiCustomizationsProfilesUpdateError"/> when the server returns an error response.</exception>
    public Task<ProfileResponse> PatchAiCustomizationsProfilesUpdate(PatchAiCustomizationsProfilesUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ProfileResponse>(),
            PatchAiCustomizationsProfilesUpdateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new AI customization profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProfileResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAiCustomizationsProfilesCreateError"/> when the server returns an error response.</exception>
    public Task<CreateProfileResponse> PostAiCustomizationsProfilesCreate(PostAiCustomizationsProfilesCreateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/ai-customizations/v1/profiles"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProfileResponse>(),
            PostAiCustomizationsProfilesCreateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
