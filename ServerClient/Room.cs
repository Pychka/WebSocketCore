using System.Collections.Concurrent;
using AdditionalHelpers;
using AdditionalHelpers.Results;
using ServerClient.EndPoints;

namespace ServerClient;

public class Room(string name, Client client, CancellationTokenSource tokenSource, ILogService logService) : IDisposable
{
    public string Name { get; private set; } = name;

    private readonly ILogService _logService = logService;

    private readonly Client _client = client;

    private CancellationTokenSource _tokenSource = tokenSource;

    private readonly ConcurrentDictionary<string, IEndPoint<IResult>> _responseEndPoints = [];

    public virtual async Task HandleMessages()
    {
        try
        {
            while (!_tokenSource.IsCancellationRequested)
            {
                IResult? result = await _client.ReceiveAsync(_tokenSource);
                if (result is null)
                {
                    _logService.LogInfo(LogType.Info, "Empty result");
                    continue;
                }
                if (!_responseEndPoints.TryGetValue(result.EndPoint, out IEndPoint<IResult>? endPoint))
                {
                    _logService.LogInfo(LogType.Error, $"Not exist endPoint handler {result.EndPoint}");
                    continue;
                }

                await endPoint.Invoke(result);
            }
        }
        catch (Exception ex)
        {
            _logService.LogInfo(LogType.Error, ex.Message);
        }
    }

    public virtual async Task SendMessage(Message message) 
    {
        await _client.SendAsync(JsonService.Serialize(message), _tokenSource.Token);
    }

    /// <summary>
    /// Add the server message handler
    /// </summary>
    /// <param name="endPoint"></param>
    /// <returns></returns>
    public bool TryAddResponseEndPoint(IEndPoint<IResult> endPoint) =>
        _responseEndPoints.TryAdd(endPoint.Name.ToLower(), endPoint);

    public void Dispose()
    {
        _tokenSource.Cancel();
    }

    public void Stop()
    {
        _tokenSource.Cancel();
    }
    public void Restart()
    {
        _tokenSource = new();
    }
}
