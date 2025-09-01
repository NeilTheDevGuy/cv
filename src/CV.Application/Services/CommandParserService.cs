using CV.Application.Factories;
using CV.Application.Interfaces;
using CV.Domain.Commands;
using CV.Domain.Enums;

namespace CV.Application.Services;

public interface ICommandParserService
{
    public Task<CommandResponse> GetCommandResponse(string input, CancellationToken token);
}

public class CommandParserService : ICommandParserService
{
    private readonly IStateService _stateService;
    private readonly ICommandHandlerFactory _commandHandlerFactory;
    private readonly IGptProxyClientService _gptProxyClientService;

    public CommandParserService(IStateService stateService, ICommandHandlerFactory commandHandlerFactory, IGptProxyClientService gptProxyClientService)
    {
        _stateService = stateService;
        _commandHandlerFactory = commandHandlerFactory;
        _gptProxyClientService = gptProxyClientService;
    }

    public async Task<CommandResponse> GetCommandResponse(string input, CancellationToken token)
    {
        var state = await _stateService.GetInputState();

        if (state == State.WaitingForAnswer)
        {
            var room = await _stateService.GetRoom();
            return await room.AnswerRiddle(input);
        }

        var components = input.Split(" ");

        var commandExists = Enum.TryParse(components[0], true, out CommandsEnum commandEnum);

        //If we are in chat mode, we can accept any input and pass to the Chat service.
        if (!commandExists && state != State.InChat)
        {
            return new CommandResponse { SlowText = "Unknown Command. Try HELP" };
        }
        else if (!commandExists && state == State.InChat)
        {
            var response = await _gptProxyClientService.GetResponse(input, token);
            return new CommandResponse { SlowText = response };
        }

        var command = _commandHandlerFactory.GetCommand(commandEnum);

        if (command == null)
        {
            return new CommandResponse { SlowText = "Hmm. I know that command, but don't know what to do with it." };
        }

        return await command.Execute(input);
    }
}
