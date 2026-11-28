# Xoechz/AspireApiTemplate

A .NET 11 Web API template with Aspire, SQL Server, and a one-shot database seeder.

```sh
dotnet new install ./src
dotnet new aspire-monolith --name MyApi --DbName MyDatabase --PortHttps 5799
cd MyApi
dotnet tool restore
dotnet build
dotnet tool run aspire start
```

Building requires the .NET 11 SDK and the Aspire 17 CLI bundle, which the AppHost resolves through the local tool manifest. A system-wide `aspire` installation can coexist with the pinned CLI. Running the AppHost also requires a container runtime and a local HTTPS development certificate.

Keep `aspire.cli` last in `src/.config/dotnet-tools.json` while using .NET SDK 11.0.100. This works around a [tool restore bug](https://github.com/dotnet/sdk/pull/56763) that can make a clean restore read Aspire's tool metadata for the next package.

In Development, the Web API serves Scalar at `/scalar` and OpenAPI at `/openapi/v1.json`. Health checks at `/alive` and `/health` are available in all environments; readiness includes SQL Server. The seeder applies migrations before the API starts and inserts missing sample rows only in Development. See the [generated README](src/README.md) for paging, migration commands, origin cache lifetimes and rate limits behind cloudflared.

Write OpenAPI descriptions in XML comments on controller actions and contract models. ASP.NET Core uses `<summary>`, `<response>`, and `<example>` comments to populate the document that Scalar displays. Use response attributes to declare status codes and payload types.

The generated solution includes `.editorconfig`, `Directory.Build.props`, and `Directory.Packages.props`. Put new dependency versions in `Directory.Packages.props` and use versionless `PackageReference` items in projects. NuGet rejects inline versions and `VersionOverride`, and `Directory.Build.targets` checks that shared settings are imported and Central Package Management stays enabled. New projects under the solution root inherit the shared files automatically; if a subdirectory adds its own props files, explicitly import the parent files to retain the shared settings.
