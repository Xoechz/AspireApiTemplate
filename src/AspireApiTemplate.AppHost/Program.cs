using Microsoft.Extensions.Hosting;
using System.Net.Sockets;

const int HTTPS_PORT = 5_799;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithDataVolume();

var db = sql.AddDatabase("appdb", databaseName: "DBTEMPLATENAME");

var seeder = builder.AddDotnetProject("DatabaseSeeder", "../AspireApiTemplate.Seeder/AspireApiTemplate.Seeder.csproj")
    .WithIconName("Database")
    .WithReference(db)
    .WaitFor(db);

var api = builder.AddDotnetProject("WebAPI", "../AspireApiTemplate.WebAPI/AspireApiTemplate.WebAPI.csproj")
    .WithIconName("Server")
    .WithHttpsEndpoint(HTTPS_PORT, name: "https-tcp") // for HTTP/1.1, HTTP/2
    .WithEndpoint("https-udp", e =>
    {
        e.Port = HTTPS_PORT;
        e.Transport = "http3";
        e.Protocol = ProtocolType.Udp;
        e.UriScheme = "https";
    })
    .WithReference(db)
    .WaitForCompletion(seeder);

if (builder.ExecutionContext.IsRunMode && builder.Environment.IsDevelopment())
{
    seeder.WithEnvironment("DOTNET_ENVIRONMENT", Environments.Development);
    api.WithEnvironment("ASPNETCORE_ENVIRONMENT", Environments.Development)
        .WithUrlForEndpoint("https-tcp", endpoint => endpoint.Url = "/scalar");
}

await builder.Build().RunAsync();
