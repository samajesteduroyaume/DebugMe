using DebugMe.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace DebugMe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthCheckController : ControllerBase
    {
        private readonly ILogger<HealthCheckController> _logger;

        public HealthCheckController(ILogger<HealthCheckController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var response = new
                {
                    status = "OK",
                    timestamp = DateTime.UtcNow,
                    version = "1.0.0",
                    environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
                    server = Environment.MachineName
                };
                
                _logger.LogInformation("Health check successful at {Timestamp}", DateTime.UtcNow);
                return Ok(ApiResponse<object>.SuccessResponse(response, "Service is healthy"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(500, ApiResponse<object>.ErrorResponse("Service is unhealthy", new List<string> { ex.Message }));
            }
        }
    }
}
