using CV.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CVService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatGptProxyController : ControllerBase
    {
        private readonly IChatGptService _chatGptService;
        
        public ChatGptProxyController(IChatGptService chatGptService)
        {
            _chatGptService = chatGptService;
        }

        public IActionResult GetChatResponse(string input)
        {
            var response = _chatGptService.GetResponse(input);
            return Ok(response);
        }
    }
}
