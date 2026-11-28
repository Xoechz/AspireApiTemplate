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

        var connectionString = builder.Configuration.GetConnectionString("DBTEMPLATENAME")
            ?? throw new InvalidOperationException("The 'DBTEMPLATENAME' connection string is not configured.");
        builder.Services.AddDbContext<TemplateContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddHealthChecks().AddDbContextCheck<TemplateContext>();
        builder.Services.AddControllers();
        builder.Services.AddLogicServices();
        builder.Services.AddOpenApi();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.MapControllers();
        app.MapDefaultEndpoints();

        await app.RunAsync();
    }
}