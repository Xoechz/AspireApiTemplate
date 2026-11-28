using AspireApiTemplate.Contracts.Models;
using AspireApiTemplate.Contracts.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspireApiTemplate.WebAPI.Controllers;

/// <summary>Provides read access to stored examples.</summary>
/// <param name="exampleService">The service that retrieves examples.</param>
[Route("[controller]")]
[ApiExplorerSettings(IgnoreApi = false)]
public class ExampleController(IExampleService exampleService) : ControllerBase
{
    #region Private Members

    private readonly IExampleService _exampleService = exampleService;

    #endregion Private Members

    #region Public Methods

    /// <summary>Lists the stored examples.</summary>
    /// <response code="200">The stored examples.</response>
    /// <response code="404">No examples are stored.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<ExampleCore>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<ExampleCore>> GetExamples()
    {
        var examples = _exampleService.GetExamples();
        return examples.Any() ? Ok(examples) : NotFound();
    }

    #endregion Public Methods
}