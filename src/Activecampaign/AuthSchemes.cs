using Activecampaign.Core;
using Activecampaign.Core.Authentication;
using Activecampaign.Core.Authentication.ApiKey;
using Activecampaign.Core.Authentication.Bearer;

namespace Activecampaign;

internal sealed class AuthSchemes
{
    public IAuthScheme Sec0 { get; }
    public IAuthScheme ApiToken { get; }
    public IAuthScheme PartnerApiKey { get; }
    public IAuthScheme PartnerJwtBearerAuth { get; }
    public IAuthScheme TokenAuth { get; }

    public AuthSchemes(ActivecampaignClientOptions options)
    {
        Sec0 =
            ApiKeyHeaderScheme.Create(
                "Sec0",
                "Api-Token",
                options.Sec0Provider,
                options.Sec0 ?? EnvironmentVariables.Get("ACTIVECAMPAIGN_SEC0"));
        ApiToken =
            ApiKeyHeaderScheme.Create(
                "ApiToken",
                "Api-Token",
                options.ApiTokenProvider,
                options.ApiToken ?? EnvironmentVariables.Get("ACTIVECAMPAIGN_API_TOKEN"));
        PartnerApiKey =
            ApiKeyHeaderScheme.Create(
                "PartnerApiKey",
                "api-key",
                options.PartnerApiKeyProvider,
                options.PartnerApiKey ?? EnvironmentVariables.Get("ACTIVECAMPAIGN_PARTNER_API_KEY"));
        PartnerJwtBearerAuth =
            BearerAuthScheme.Create(
                "PartnerJwtBearerAuth",
                options.PartnerJwtBearerAuthProvider,
                options.PartnerJwtBearerAuth ?? EnvironmentVariables.Get("ACTIVECAMPAIGN_PARTNER_JWT_BEARER_AUTH"));
        TokenAuth =
            ApiKeyHeaderScheme.Create(
                "TokenAuth",
                "Token",
                options.TokenAuthProvider,
                options.TokenAuth ?? EnvironmentVariables.Get("ACTIVECAMPAIGN_TOKEN_AUTH"));
    }
}
