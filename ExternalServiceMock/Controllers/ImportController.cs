using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ExternalServiceMock.Controllers
{
    [ApiController]
    [Route("/api/tickets/import")]
    public class ImportController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] JsonElement request)
        {
            if (!request.TryGetProperty("tickets", out var ticketsElement))
            {
                return BadRequest(new
                {
                    message = "Request must contain a 'tickets' property."
                });
            }

            if (ticketsElement.ValueKind != JsonValueKind.Array)
            {
                return BadRequest(new
                {
                    message = "'Tickets' property must be an array."
                });
            }

            var receivedCount = ticketsElement.GetArrayLength();

            Console.WriteLine($"Received {receivedCount} tickets.");

            return Ok(new
            {
                success = true,
                receivedCount,
                message = "Tickets imported successfully."
            });
        }
    }
}
