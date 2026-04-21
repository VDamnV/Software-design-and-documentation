using Microsoft.AspNetCore.Mvc;
using Messenger.Api.Models;
using Messenger.Api.Services;

namespace Messenger.Api.Controllers
{
    [ApiController]
    [Route("[controller]")] 
    public class MessagesController : ControllerBase
    {
        private readonly MessageService _messageService;

        public MessagesController(MessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] Message request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
            {
                return BadRequest("Текст повідомлення не може бути порожнім.");
            }

            var savedMessage = await _messageService.ProcessIncomingMessageAsync(request);
            return StatusCode(201, savedMessage);
        }
    }
}