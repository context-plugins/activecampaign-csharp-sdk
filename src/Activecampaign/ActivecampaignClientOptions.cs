using System;
using System.Collections.Generic;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Configuration;
using Activecampaign.Core.Hooks;
using Activecampaign.Servers;

namespace Activecampaign;

public class ActivecampaignClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Your ActiveCampaign API token
    /// </summary>
    public string? Sec0 { get; set; }
    public CredentialProvider<string>? Sec0Provider { get; set; }
    /// <summary>
    /// Your ActiveCampaign API token found in account settings under Developer tab
    /// </summary>
    public string? ApiToken { get; set; }
    public CredentialProvider<string>? ApiTokenProvider { get; set; }
    /// <summary>
    /// API Token Authorization from Partner Portal
    /// </summary>
    public string? PartnerApiKey { get; set; }
    public CredentialProvider<string>? PartnerApiKeyProvider { get; set; }
    /// <summary>
    /// JWT Authorization header using the Partner JWT token.
    /// </summary>
    public string? PartnerJwtBearerAuth { get; set; }
    public CredentialProvider<string>? PartnerJwtBearerAuthProvider { get; set; }
    /// <summary>
    /// Token-based authentication with required prefix "Token"
    /// </summary>
    public string? TokenAuth { get; set; }
    public CredentialProvider<string>? TokenAuthProvider { get; set; }
}
