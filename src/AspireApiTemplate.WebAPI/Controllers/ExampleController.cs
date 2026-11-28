using AspireApiTemplate.Contracts.Models;
using AspireApiTemplate.Contracts.Services;
using AspireApiTemplate.ServiceDefaults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using System.ComponentModel.DataAnnotations;

namespace AspireApiTemplate.WebAPI.Controllers;

/// <summary>Provides read access to stored examples.</summary>
/// <param name="exampleService">The service that retrieves examples.</param>
[Route("[controller]")]
[ApiController]
public class ExampleController(IExampleService exampleService) : ControllerBase
{
    #region Private Members

    private readonly IExampleService _exampleService = exampleService;

    #endregion Private Members

    #region Public Methods

    /// <summary>Lists the stored examples.</summary>
    /// <response code="200">The stored examples.</response>
    /// <param name="after">Return keys greater than this optional cursor.</param>
    /// <param name="limit">Maximum number of examples (1–100).</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    [HttpGet]
    [OutputCache(PolicyName = EndpointPolicies.API)]
    [ProducesResponseType<IEnumerable<ExampleCore>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<IEnumerable<ExampleCore>>> GetExamples(CancellationToken cancellationToken,
                                                                         [FromQuery] int? after = null,
                                                                         [FromQuery, Range(1, 100)] int limit = 50)
    {
        var examples = await _exampleService.GetExamples(after, limit, cancellationToken);
        return Ok(examples);
    }

    #endregion Public Methods
}
