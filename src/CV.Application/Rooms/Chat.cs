using CV.Application.Interfaces;
using CV.Application.Services;
using CV.Domain.Commands;
using CV.Domain.Enums;
using CV.Domain.Objects;
using CV.Domain.Rooms.Interfaces;

namespace CV.Application.Rooms;

public class Chat : IRoom
{
    private readonly ITextDownloaderService _textDownloaderService;
    private readonly IStateService _stateService;
    private readonly List<ILookableObject> _objects = new List<ILookableObject>();
    private readonly List<ILookableObject> _doors = new List<ILookableObject>();

    public Room Room => Room.Chat;
    public List<ILookableObject> Objects => _objects;
    public List<ILookableObject> Doors => _doors;

    public Chat(ITextDownloaderService textService, IStateService stateService)
    {
        _textDownloaderService = textService;
        _stateService = stateService;
    }

    public async Task InitializeRoom()
    {
        _doors.Add(new Door(
            Room.Lobby.ToString(),
            await _textDownloaderService.GetText("objects/door_lobby.txt"),
            ObjectTextType.Slow,
            new List<string> { "Lobby", "Lobby Door" }));
    }

    public async Task<CommandResponse> Look()
    {
        return new CommandResponse {
            SlowText = await _textDownloaderService.GetText("rooms/chat_look.txt"),
            PostTextImageUrl = "images/chatroom.webp"
        };
    }

    public async Task<CommandResponse> Enter()
    {
        await _stateService.SetRoom(this);
        await _stateService.SetInputState(State.InChat);
        return new CommandResponse { 
            SlowText = await _textDownloaderService.GetText("rooms/chat_enter.txt"),
            PostTextImageUrl = "images/chatroom.webp"
        };

    }


    public async Task<CommandResponse> Exit()
    {
        await _stateService.SetInputState(State.WaitingForCommand);

        return new CommandResponse { SlowText = await _textDownloaderService.GetText("rooms/chat_exit.txt") };
    }

    public async Task<CommandResponse> AnswerRiddle(string answer)
    {
        return new CommandResponse { SlowText = "Nobody asked you anything." };
    }
}
