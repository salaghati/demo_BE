using ECommerceApp.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IMessageQueueService _messageQueue;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IMessageQueueService messageQueue, ILogger<NotificationService> logger)
    {
        _messageQueue = messageQueue;
        _logger = logger;
    }

    public async Task SendOrderStatusUpdateAsync(int orderId, string status, int customerId)
    {
        try
        {
            var notification = new
            {
                Type = "OrderStatusUpdate",
                OrderId = orderId,
                CustomerId = customerId,
                Status = status,
                Message = $"Trạng thái đơn hàng #{orderId} đã được cập nhật thành: {status}",
                Timestamp = DateTime.UtcNow
            };

            await _messageQueue.PublishAsync("notifications", notification);
            _logger.LogInformation("Order status notification sent for order {OrderId}", orderId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send order status notification for order {OrderId}", orderId);
        }
    }

    public async Task SendProductLowStockAlertAsync(int productId, string productName, int currentStock)
    {
        try
        {
            var alert = new
            {
                Type = "LowStockAlert",
                ProductId = productId,
                ProductName = productName,
                CurrentStock = currentStock,
                Message = $"Sản phẩm '{productName}' chỉ còn {currentStock} trong kho",
                Timestamp = DateTime.UtcNow
            };

            await _messageQueue.PublishAsync("alerts", alert);
            _logger.LogInformation("Low stock alert sent for product {ProductId}", productId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send low stock alert for product {ProductId}", productId);
        }
    }

    public async Task SendWelcomeMessageAsync(int customerId, string customerName)
    {
        try
        {
            var welcomeMessage = new
            {
                Type = "WelcomeMessage",
                CustomerId = customerId,
                CustomerName = customerName,
                Message = $"Chào mừng {customerName} đến với hệ thống E-Commerce!",
                Timestamp = DateTime.UtcNow
            };

            await _messageQueue.PublishAsync("notifications", welcomeMessage);
            _logger.LogInformation("Welcome message sent to customer {CustomerId}", customerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome message to customer {CustomerId}", customerId);
        }
    }
}
