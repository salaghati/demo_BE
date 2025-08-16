using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace ECommerceApp.NotificationService.Services;

public class WebSocketConnectionManager
{
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
    private readonly ILogger<WebSocketConnectionManager> _logger;

    public WebSocketConnectionManager(ILogger<WebSocketConnectionManager> logger)
    {
        _logger = logger;
    }

    public async Task AddConnectionAsync(WebSocket webSocket)
    {
        var connectionId = Guid.NewGuid().ToString();
        _connections.TryAdd(connectionId, webSocket);
        _logger.LogInformation("WebSocket connection added: {ConnectionId}", connectionId);

        try
        {
            await HandleConnectionAsync(connectionId, webSocket);
        }
        finally
        {
            RemoveConnection(connectionId);
        }
    }

    private async Task HandleConnectionAsync(string connectionId, WebSocket webSocket)
    {
        var buffer = new byte[1024 * 4];
        
        while (webSocket.State == WebSocketState.Open)
        {
            try
            {
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                
                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                    break;
                }
                
                // Handle received messages if needed
                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                _logger.LogInformation("Received message from {ConnectionId}: {Message}", connectionId, message);
            }
            catch (WebSocketException ex)
            {
                _logger.LogError(ex, "WebSocket error for connection {ConnectionId}", connectionId);
                break;
            }
        }
    }

    public void RemoveConnection(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
        _logger.LogInformation("WebSocket connection removed: {ConnectionId}", connectionId);
    }

    public async Task SendMessageToAllAsync(object message)
    {
        var jsonMessage = JsonSerializer.Serialize(message);
        var buffer = Encoding.UTF8.GetBytes(jsonMessage);

        var tasks = new List<Task>();

        foreach (var connection in _connections.Values)
        {
            if (connection.State == WebSocketState.Open)
            {
                tasks.Add(SendMessageAsync(connection, buffer));
            }
        }

        await Task.WhenAll(tasks);
        _logger.LogInformation("Message sent to {Count} connections", tasks.Count);
    }

    private async Task SendMessageAsync(WebSocket webSocket, byte[] buffer)
    {
        try
        {
            await webSocket.SendAsync(
                new ArraySegment<byte>(buffer), 
                WebSocketMessageType.Text, 
                true, 
                CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to WebSocket");
        }
    }

    public int GetConnectionCount()
    {
        return _connections.Count;
    }
}
