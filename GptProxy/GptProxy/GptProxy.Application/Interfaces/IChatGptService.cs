using GptProxy.Domain.Enums;

namespace GptProxy.Application.Interfaces;

public interface IChatGptService
{
    public Task<string> GetResponse(string input, UseCase useCase);
}
