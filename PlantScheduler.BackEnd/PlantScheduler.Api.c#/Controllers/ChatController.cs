using Microsoft.AspNetCore.Mvc;
using PlantScheduler.Api.Services;

namespace PlantScheduler.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ILogger<ChatController> _logger;
        private readonly FreeChatService _freeChatService;

        public ChatController( ILogger<ChatController> logger, FreeChatService chatService1)
        {
            _logger = logger;
            _freeChatService = chatService1;
        }

        [HttpPost]
        [Route("write")]
        public async Task<IActionResult> Write([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Message is required.");

            try
            {
                var chatAnswer = await _freeChatService.CallFreeChatApi(request.Message);
                return Ok(chatAnswer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling chat service.");
                return StatusCode(500, "An error occurred while processing the chat request.");
            }
        }
    }
}