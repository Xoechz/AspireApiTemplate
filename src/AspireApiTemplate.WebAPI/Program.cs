using AspireApiTemplate.Data;
using AspireApiTemplate.Logic.Extensions;
using AspireApiTemplate.ServiceDefaults;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace AspireApiTemplate.WebAPI;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();
        builder.WebHost.ConfigureKestrel(options =>
            options.ConfigureEndpointDefaults(endpoint => endpoint.Protocols = HttpProtocols.Http1AndHttp2AndHttp3));

        var connectionString = builder.Configuration.GetConnectionString("appdb")
            ?? throw new InvalidOperationException("The 'appdb' connection string is not configured.");
        builder.Services.AddDbContext<TemplateContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddHealthChecks().AddDbContextCheck<TemplateContext>();
        builder.Services.AddControllers();
        builder.AddEndpointPolicies();
        builder.Services.AddLogicServices();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseRouting();
        app.UseRateLimiter();
        app.UseOutputCache();
        app.MapControllers().RequireRateLimiting(EndpointPolicies.API);
        app.MapDefaultEndpoints();

        await app.RunAsync();
    }
}
