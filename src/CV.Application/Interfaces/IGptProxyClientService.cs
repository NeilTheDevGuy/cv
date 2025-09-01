using System;
namespace CV.Application.Interfaces;

public interface IGptProxyClientService
{
    public Task<string> GetResponse(string input, CancellationToken token);
}
