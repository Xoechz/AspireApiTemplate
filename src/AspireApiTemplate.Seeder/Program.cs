using AspireApiTemplate.Data;
using AspireApiTemplate.Seeder;
using AspireApiTemplate.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddScoped<Seeder>();

var connectionString = builder.Configuration.GetConnectionString("DBTEMPLATENAME")
    ?? throw new InvalidOperationException("The 'DBTEMPLATENAME' connection string is not configured.");

builder.Services.AddDbContext<TemplateContext>(options => options.UseSqlServer(connectionString));

using var host = builder.Build();
await host.StartAsync();

try
{
    await using var scope = host.Services.CreateAsyncScope();
    var worker = scope.ServiceProvider.GetRequiredService<Seeder>();
    var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
    await worker.Seed(lifetime.ApplicationStopping);
}
finally
{
    await host.StopAsync();
}