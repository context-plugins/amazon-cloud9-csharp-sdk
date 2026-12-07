using System.Net.Http;
using AmazonCloud9.Api;
using AmazonCloud9.Core;
using AmazonCloud9.Core.Configuration;
using AmazonCloud9.Core.Logging;
using AmazonCloud9.Core.Models;

namespace AmazonCloud9;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Cloud9. 4 operation(s).
/// </summary>
public sealed class AmazonCloud9Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCloud9Client(HttpClient httpClient, AmazonCloud9ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCloud9Client/2017-09-23 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2017-09-23"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_CLOUD9_LOG"),
            "AmazonCloud9Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public EnvironmentMembership EnvironmentMembership =>
        field ??= new EnvironmentMembership(_rawClient, _server, _auth);

    public Environments Environments => field ??= new Environments(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);
}
