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
using Activecampaign.Requests.AiCustomizationInstructions;

namespace Activecampaign.Api;

/// <summary>
/// Manage custom instructions for AI customization profiles.
/// </summary>
public sealed class AiCustomizationInstructions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal AiCustomizationInstructions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete custom instruction by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAiCustomizationsInstructionsDeleteError"/> when the server returns an error response.</exception>
    public Task DeleteAiCustomizationsInstructionsDelete(DeleteAiCustomizationsInstructionsDeleteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/instructions/{instruction_id}"),
            [
                new TemplateParam("profile_id", request.ProfileId),
                new TemplateParam("instruction_id", request.InstructionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAiCustomizationsInstructionsDeleteError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get custom instruction by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsInstructionsGetError"/> when the server returns an error response.</exception>
    public Task<CustomInstructionResponse> GetAiCustomizationsInstructionsGet(GetAiCustomizationsInstructionsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/instructions/{instruction_id}"),
            [
                new TemplateParam("profile_id", request.ProfileId),
                new TemplateParam("instruction_id", request.InstructionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomInstructionResponse>(),
            GetAiCustomizationsInstructionsGetError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of custom instructions for a profile
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomInstructionListResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAiCustomizationsInstructionsListError"/> when the server returns an error response.</exception>
    public Task<CustomInstructionListResponse> GetAiCustomizationsInstructionsList(GetAiCustomizationsInstructionsListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/instructions"),
            [new TemplateParam("profile_id", request.ProfileId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CustomInstructionListResponse>(),
            GetAiCustomizationsInstructionsListError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update custom instruction by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CustomInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAiCustomizationsInstructionsUpdateError"/> when the server returns an error response.</exception>
    public Task<CustomInstructionResponse> PatchAiCustomizationsInstructionsUpdate(PatchAiCustomizationsInstructionsUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/instructions/{instruction_id}"),
            [
                new TemplateParam("profile_id", request.ProfileId),
                new TemplateParam("instruction_id", request.InstructionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CustomInstructionResponse>(),
            PatchAiCustomizationsInstructionsUpdateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new custom instruction
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateCustomInstructionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAiCustomizationsInstructionsCreateError"/> when the server returns an error response.</exception>
    public Task<CreateCustomInstructionResponse> PostAiCustomizationsInstructionsCreate(PostAiCustomizationsInstructionsCreateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi(
                "/api/ai-customizations/v1/profiles/{profile_id}/instructions"),
            [new TemplateParam("profile_id", request.ProfileId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateCustomInstructionResponse>(),
            PostAiCustomizationsInstructionsCreateError.Response,
            AuthScheme.Any(_auth.PartnerApiKey, _auth.PartnerJwtBearerAuth),
            requestOptions,
            cancellationToken);
}
