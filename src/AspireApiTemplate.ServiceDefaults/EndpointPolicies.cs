using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AspireApiTemplate.ServiceDefaults;

public static class EndpointPolicies
{
    public const string API = "api";
    internal const string PROBE = "probe";

    public static void AddEndpointPolicies(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration.GetRequiredSection("EndpointPolicies");
        var apiCache = settings.GetRequiredSection("ApiCacheDuration").Get<TimeSpan>();
        var probeCache = settings.GetRequiredSection("ProbeCacheDuration").Get<TimeSpan>();
        var apiLimit = settings.GetRequiredSection("ApiRequestsPerMinute").Get<int>();
        var probeLimit = settings.GetRequiredSection("ProbeRequestsPerMinute").Get<int>();

        builder.Services.AddOutputCache(options =>
        {
            options.AddPolicy(API, policy => policy.Expire(apiCache));
            options.AddPolicy(PROBE, policy => policy.Expire(probeCache).SetVaryByQuery([]));
        });

        builder.Services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            AddLimit(options, API, apiLimit);
            AddLimit(options, ServiceDefaultsExtensions.READINESS_PATH, probeLimit);
            AddLimit(options, ServiceDefaultsExtensions.LIVENESS_PATH, probeLimit);
        });
    }

    private static void AddLimit(RateLimiterOptions options, string name, int permits)
    {
        options.AddFixedWindowLimiter(name, limiter =>
        {
            limiter.PermitLimit = permits;
            limiter.Window = TimeSpan.FromMinutes(1);
            limiter.QueueLimit = 0;
        });
    }
}
