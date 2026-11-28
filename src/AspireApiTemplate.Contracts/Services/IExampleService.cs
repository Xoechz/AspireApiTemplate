using AspireApiTemplate.Contracts.Models;

namespace AspireApiTemplate.Contracts.Services;

/// <summary>Provides access to stored examples.</summary>
public interface IExampleService
{
    /// <summary>Gets the stored examples.</summary>
    /// <returns>The examples, or an empty collection if none exist.</returns>
    Task<IReadOnlyList<ExampleCore>> GetExamples(int? after, int limit, CancellationToken cancellationToken);
}
