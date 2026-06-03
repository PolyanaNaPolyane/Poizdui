using Microsoft.AspNetCore.Mvc;
using Poizdui.Infrastructure.Interfaces;

namespace Poizdui.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssistantController(IChatService chatService) : ControllerBase
{
    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        var result = await chatService.ChatAsync(request.Message, request.History, cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });
        return Ok(new ChatResponse(result.Value!));
    }
}

public sealed record ChatRequest(string Message, IEnumerable<ChatMessage> History);

public sealed record ChatResponse(string Reply);