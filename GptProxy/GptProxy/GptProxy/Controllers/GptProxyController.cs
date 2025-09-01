using GptProxy.Application.Interfaces;
using GptProxy.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GptProxy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GptProxyController : ControllerBase
    {
        private readonly IChatGptService _chatGptService;

        public GptProxyController(IChatGptService chatGptService)
        {
            _chatGptService = chatGptService;
        }

        [Route("cv")]
        [HttpGet()]
        public async Task<string> GetCv(string input)
        {
            var response = await _chatGptService.GetResponse(input, UseCase.CV);
            return response;
        }

        [Route("tp")]
        [HttpGet()]
        public async Task<string> GetTp(string input)
        {
            var response = await _chatGptService.GetResponse(input, UseCase.ThemePark);
            return response;
        }
    }
}
