using Microsoft.AspNetCore.Mvc;

namespace ObservabilityDemo.Api.Controllers;

[ApiController]
[Route("api")]
public class DiagnosticsController : ControllerBase
{
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(ILogger<DiagnosticsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("hello")]
    public IActionResult Hello()
    {
        _logger.LogInformation("Hello endpoint hit");
        return Ok(new { message = "Hello from ObservabilityDemo API" });
    }

    [HttpGet("work")]
    public async Task<IActionResult> Work([FromQuery] int ms = 200)
    {
        if (ms < 0)
        {
            ms = 0;
        }

        _logger.LogInformation("Work endpoint requested with {DelayMs}ms delay", ms);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        await Task.Delay(ms);
        sw.Stop();

        return Ok(new { requestedMs = ms, elapsedMs = sw.ElapsedMilliseconds });
    }

    [HttpGet("error")]
    public IActionResult Error()
    {
        _logger.LogWarning("Error endpoint invoked");
        throw new InvalidOperationException("Simulated failure for observability demo");
    }
}
