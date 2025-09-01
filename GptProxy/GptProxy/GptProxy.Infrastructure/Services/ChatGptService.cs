using GptProxy.Application.Interfaces;
using GptProxy.Domain.Enums;
using OpenAI_API;
using OpenAI_API.Models;

namespace GptProxy.Infrastructure.Services;

public class ChatGptService : IChatGptService
{    
    private readonly string _apiKey;
    private OpenAIAPI _api;
    private OpenAI_API.Chat.Conversation _chat;
    private bool _isInitialised = false;
    
    public ChatGptService(string apiKey)
    {        
        _apiKey = apiKey;
    }

    public async Task<string> GetResponse(string input, UseCase useCase)
    {
        if (!_isInitialised)
            await InitialiseGpt(useCase);

        string response;

        try
        {
            _chat.AppendUserInput(input);
            response = await _chat.GetResponseFromChatbotAsync();
        }
        catch
        {
            response = "Sorry, there appears to be a glitch in the Matrix and CV-GPT is not responding right now. Please try again later, and feel free to explore the other rooms.";
        }

        return response;
    }

    public async Task InitialiseGpt(UseCase useCase)
    {    
        //Yeah yeah, could be a Factory/Strategy
        if (useCase == UseCase.ThemePark)
        {
            await InitialiseGpt_Tp();
        }
        else
        {
            await InitialiseGpt_Cv();
        }
    }

    public async Task InitialiseGpt_Cv()
    {
        var cvText = File.ReadAllText(@"Resources/cv.txt");
        var chatSetupPrompt = File.ReadAllText(@"Resources/SetupPrompt.txt");

        _api = new OpenAIAPI(_apiKey);

        _chat = _api.Chat.CreateConversation();
        _chat.Model = Model.GPT4_Turbo;
        _chat.AppendSystemMessage($"{chatSetupPrompt} {cvText}.");

        _isInitialised = true;
    }

    public async Task InitialiseGpt_Tp()
    {        
        var chatSetupPrompt = File.ReadAllText(@"Resources/SetupPrompt_TP.txt");

        _api = new OpenAIAPI(_apiKey);

        _chat = _api.Chat.CreateConversation();
        _chat.Model = Model.GPT4_Turbo;
        _chat.AppendSystemMessage($"{chatSetupPrompt}.");

        _isInitialised = true;
    }
}
