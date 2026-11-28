# AspireApiTemplate

With the .NET SDK specified in `global.json`, a container runtime and a local HTTPS development certificate:

```sh
dotnet tool restore
dotnet build
dotnet tool run aspire start
```

Open the API's Scalar link from the Aspire dashboard. `GET /Example?limit=50` returns a page ordered by key; pass the last key as `after` for the next page. Empty pages return `[]`.

The `appdb` connection string targets SQL Server. The seeder applies migrations before the API starts and inserts sample rows only in Development. To create a migration:

```sh
dotnet ef migrations add MigrationName --project AspireApiTemplate.Data
```

`/alive` checks the process; `/health` also checks SQL connectivity. Both work in every environment. Scalar and OpenAPI are development-only.

`EndpointPolicies` in the WebAPI `appsettings.json` controls origin-side caching and request limits. Successful anonymous example reads are cached per query (30 seconds); successful probes for 2 seconds. Failed probes aren't cached. Each process has separate one-minute budgets for controllers (600), readiness (120), and liveness (120). Cache hits also count; exhausted budgets return `429`.

Behind a cloudflared tunnel these budgets protect the origin across all callers. They don't use client-supplied IP headers. Configure per-visitor limits at Cloudflare if needed, and bypass edge caching for probes so their freshness is controlled by the origin.
