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

In Development, the Web API serves Scalar at `/scalar`, the OpenAPI document at `/openapi/v1.json`, and health checks at `/alive` and `/health`. The readiness check includes SQL Server. The API starts after the seeder has applied migrations and inserted any missing sample rows.

Write OpenAPI descriptions in XML comments on controller actions and contract models. ASP.NET Core uses `<summary>`, `<response>`, and `<example>` comments to populate the document that Scalar displays. Use response attributes to declare status codes and payload types.

The generated solution includes `.editorconfig`, `Directory.Build.props`, and `Directory.Packages.props`. Put new dependency versions in `Directory.Packages.props` and use versionless `PackageReference` items in projects. NuGet rejects inline versions and `VersionOverride`, and `Directory.Build.targets` checks that shared settings are imported and Central Package Management stays enabled. New projects under the solution root inherit the shared files automatically; if a subdirectory adds its own props files, explicitly import the parent files to retain the shared settings.
