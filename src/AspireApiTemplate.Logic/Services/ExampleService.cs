using AspireApiTemplate.Contracts.Models;
using AspireApiTemplate.Contracts.Services;
using AspireApiTemplate.Data;
using Microsoft.EntityFrameworkCore;

namespace AspireApiTemplate.Logic.Services;

public class ExampleService(TemplateContext context) : IExampleService
{
    #region Private Members

    private readonly TemplateContext _context = context;

    #endregion Private Members

    #region Public Methods

    public async Task<IReadOnlyList<ExampleCore>> GetExamples(int? after, int limit, CancellationToken cancellationToken)
    {
        var examples = _context.Examples.AsQueryable();
        if (after.HasValue)
        {
            examples = examples.Where(example => example.ExampleKey > after.Value);
        }

        return await examples
            .OrderBy(example => example.ExampleKey)
            .Take(limit)
            .Select(example => new ExampleCore
            {
                ExampleKey = example.ExampleKey
            })
            .ToListAsync(cancellationToken);
    }

    #endregion Public Methods
}
