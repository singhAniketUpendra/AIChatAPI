
using AIChatAPI.Models;
using AIChatAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AIChatAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("chat")]
    public async Task<ActionResult<ChatResponse>> GetResponse(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message cannot be empty.");
        }

        var response = await _aiService.GetResponseAsync(
            request,
            cancellationToken);

        return Ok(response);
    }
}
