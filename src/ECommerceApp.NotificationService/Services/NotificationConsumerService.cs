using ECommerceApp.Core.Interfaces;

namespace ECommerceApp.NotificationService.Services;

public class NotificationConsumerService : BackgroundService
{
    private readonly IMessageQueueService _messageQueue;
    private readonly WebSocketConnectionManager _wsManager;
    private readonly ILogger<NotificationConsumerService> _logger;

    public NotificationConsumerService(
        IMessageQueueService messageQueue,
        WebSocketConnectionManager wsManager,
        ILogger<NotificationConsumerService> logger)
    {
        _messageQueue = messageQueue;
        _wsManager = wsManager;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Consumer Service started");

        try
        {
            // Subscribe to notifications queue
            await _messageQueue.SubscribeAsync<object>("notifications", async (notification) =>
            {
                _logger.LogInformation("Received notification: {Notification}", notification);
                await _wsManager.SendMessageToAllAsync(notification);
            });

            // Subscribe to alerts queue
            await _messageQueue.SubscribeAsync<object>("alerts", async (alert) =>
            {
                _logger.LogInformation("Received alert: {Alert}", alert);
                await _wsManager.SendMessageToAllAsync(alert);
            });

            // Keep the service running
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Notification Consumer Service");
        }

        _logger.LogInformation("Notification Consumer Service stopped");
    }
}
