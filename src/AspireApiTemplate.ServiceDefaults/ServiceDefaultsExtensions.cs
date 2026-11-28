using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Diagnostics;

namespace AspireApiTemplate.ServiceDefaults;

public static class ServiceDefaultsExtensions
{
    private const string LIVENESS_TAG = "live";
    internal const string LIVENESS_PATH = "/alive";
    internal const string READINESS_PATH = "/health";

    public static void AddServiceDefaults(this IHostApplicationBuilder builder)
    {
        ConfigureOpenTelemetry(builder);

        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: [LIVENESS_TAG]);

        builder.Services.AddServiceDiscovery();
        builder.Services.ConfigureHttpClientDefaults(client =>
        {
            client.AddStandardResilienceHandler();
            client.AddServiceDiscovery();
        });
    }

    public static void MapDefaultEndpoints(this WebApplication app)
    {
        app.MapHealthChecks(READINESS_PATH)
            .CacheOutput(EndpointPolicies.PROBE)
            .RequireRateLimiting(READINESS_PATH);
        app.MapHealthChecks(LIVENESS_PATH, new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(LIVENESS_TAG)
        })
            .CacheOutput(EndpointPolicies.PROBE)
            .RequireRateLimiting(LIVENESS_PATH);
    }

    private static void ConfigureOpenTelemetry(IHostApplicationBuilder builder)
    {
        var serviceName = builder.Environment.ApplicationName;
        builder.Services.AddSingleton(_ => new ActivitySource(serviceName));

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        var telemetry = builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddSqlClientInstrumentation())
            .WithTracing(tracing => tracing
                .AddSource(serviceName)
                .AddAspNetCoreInstrumentation(options =>
                {
                    options.Filter = context => !context.Request.Path.StartsWithSegments(READINESS_PATH)
                        && !context.Request.Path.StartsWithSegments(LIVENESS_PATH);
                })
                .AddHttpClientInstrumentation()
                .AddSqlClientInstrumentation());

        if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
        {
            telemetry.UseOtlpExporter();
        }
    }
}
