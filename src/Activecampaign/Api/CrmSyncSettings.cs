using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Activecampaign.Core;
using Activecampaign.Core.Exceptions;
using Activecampaign.Core.Models;
using Activecampaign.Core.Request;
using Activecampaign.Core.Response;
using Activecampaign.Errors;
using Activecampaign.Models;
using Activecampaign.Requests.CrmSyncSettings;

namespace Activecampaign.Api;

/// <summary>
/// Manage CRM synchronization settings.
/// </summary>
public sealed class CrmSyncSettings
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CrmSyncSettings(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get CRM sync settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCrmSyncSettingsGetError"/> when the server returns an error response.</exception>
    public Task<SettingsResponse> GetCrmSyncSettingsGet(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-sync/v1/settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SettingsResponse>(),
            GetCrmSyncSettingsGetError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update CRM sync settings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SettingsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCrmSyncSettingsUpdateError"/> when the server returns an error response.</exception>
    public Task<SettingsResponse> PutCrmSyncSettingsUpdate(PutCrmSyncSettingsUpdateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultPartnersAiCustomizationDocumentsApi("/api/crm-sync/v1/settings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SettingsResponse>(),
            PutCrmSyncSettingsUpdateError.Response,
            _auth.PartnerJwtBearerAuth,
            requestOptions,
            cancellationToken);
}
