using AmazonCloud9.Core;
using AmazonCloud9.Core.Authentication;
using AmazonCloud9.Core.Authentication.ApiKey;

namespace AmazonCloud9;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloud9ClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUD9_SIGV4"));
    }
}
