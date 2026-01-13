

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SmartGarage.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public sealed class TestAspireController : ApiController
{
    private readonly ILogger<TestAspireController> _logger;

    public TestAspireController(ILogger<TestAspireController> logger)
    {
        _logger = logger;
    }

    [HttpGet("TestLogForAspire")]
    public async Task<IActionResult> Test()
    {
        _logger.LogInformation("Test endpoint called for Aspire");

        await Task.Delay(1500); 

        return Ok("OK");
    }
}