using CV.Application.Interfaces;

namespace CV.Infrastructure.Services;

public class GptProxyClientService : IGptProxyClientService
{
    private readonly HttpClient _httpClient;
    private readonly string _url;    

    public GptProxyClientService(string url)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(url),
            Timeout = new TimeSpan(0, 5, 0)
        };
        _url = url;
    }

    public async Task<string> GetResponse(string input, CancellationToken token)
    {
        string response;
        try
        {
            response = await _httpClient.GetStringAsync(_url + input);         
        }
        catch
        {
            response = "It seems that CV-GPT is offline. In the meantime, please explore the other rooms.";
        }
        return response;
    }
}
