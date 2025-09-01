using CV.Application.Interfaces;
using CV.Domain.Options;
using Microsoft.Extensions.Options;
using OpenAI_API;
using OpenAI_API.Models;

namespace CVService.Infrastructure.Services;

public class ChatGptService : IChatGptService
{
    private readonly ITextDownloaderService _textDownloaderService;
    private readonly string _apiKey;
    private OpenAIAPI _api;
    private OpenAI_API.Chat.Conversation _chat;
    private bool _isInitialised = false;
    private const string _chatSetupPrompt = @"You are a teacher who is here to provide information on Neil Drinkall, a non-fictional experienced software engineer.
        You should limit your responses to the information supplied here, and you should make Neil sound enthusiastic, professional and intelligent. Try and be a little humorous in your responses, but not too much - keep it professional, too.
        Your objective is to impress somebody who might want to hire him as a Software Engineer, a Team Lead, or an Engineering Manager.
        Neil's experience and resume is as follows: ";

    public ChatGptService(ITextDownloaderService textDownloaderService, string apiKey)
    {
        _textDownloaderService = textDownloaderService;
        _apiKey = apiKey;
    }

    public async Task<string> GetResponse(string input)
    {
        if (!_isInitialised)
            await InitialiseGpt();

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

    public async Task InitialiseGpt()
    {
        var cvText = await _textDownloaderService.GetText("cv.txt");

        _api = new OpenAIAPI(_apiKey);

        _chat = _api.Chat.CreateConversation();
        _chat.Model = Model.GPT4_Turbo;
        _chat.AppendSystemMessage($"{_chatSetupPrompt} {cvText}.");

        _isInitialised = true;
    }
}
