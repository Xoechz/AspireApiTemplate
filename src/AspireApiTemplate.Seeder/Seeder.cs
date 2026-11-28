using AspireApiTemplate.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace AspireApiTemplate.Seeder;

internal class Seeder(TemplateContext context, IHostEnvironment environment)
{
    public async Task Seed(CancellationToken cancellationToken)
    {
        await context.Database.MigrateAsync(cancellationToken);

        if (!environment.IsDevelopment())
        {
            return;
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            SET IDENTITY_INSERT dbo.Examples ON;

            INSERT INTO dbo.Examples (ExampleKey)
            SELECT seed.ExampleKey
            FROM (VALUES (1), (2)) AS seed(ExampleKey)
            WHERE NOT EXISTS (
                SELECT 1
                FROM dbo.Examples AS existing WITH (UPDLOCK, HOLDLOCK)
                WHERE existing.ExampleKey = seed.ExampleKey
            );

            SET IDENTITY_INSERT dbo.Examples OFF;
            """,
            cancellationToken);
    }
}
