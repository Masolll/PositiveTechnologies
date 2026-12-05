using Microsoft.AspNetCore.Mvc;
using TestTask.Services.Interfaces;

namespace TestTask.Controllers
{
    [ApiController]
    [Route("api/export")]
    public class ExportController : ControllerBase
    {
        private readonly IExportService _exportService;
        private readonly ILogger<ExportController> _logger;

        public ExportController(
            IExportService exportService,
            ILogger<ExportController> logger)
        {
            _exportService = exportService;
            _logger = logger;
        }

        [HttpPost("tickets")]
        public async Task<IActionResult> Post(
            CancellationToken cancellationToken)
        {
            try
            {
                await _exportService.ExportAsync(cancellationToken);

                return Ok(new
                {
                    message = "Tickets exported successfully."
                });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to export tickets to external service.");

                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    message = "External service returned an error."
                });
            }
            catch (TaskCanceledException ex)
                when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogError(
                    ex,
                    "Timeout occurred while exporting tickets.");

                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    message = "External service did not respond in time."
                });
            }
        }
    }
}
