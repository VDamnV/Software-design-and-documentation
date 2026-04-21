using Microsoft.AspNetCore.Mvc;
using Messenger.Api.Services;

namespace Messenger.Api.Controllers
{
    [ApiController]
    [Route("conversations")]
    public class ConversationsController : ControllerBase
    {
        private readonly MessageService _messageService;

        public ConversationsController(MessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("{id}/messages")]
        public async Task<IActionResult> GetMessages(Guid id)
        {
            var messages = await _messageService.GetConversationHistoryAsync(id);
            return Ok(messages);
        }
    }
}