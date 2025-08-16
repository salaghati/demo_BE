namespace ECommerceApp.Core.Interfaces;

public interface INotificationService
{
    Task SendOrderStatusUpdateAsync(int orderId, string status, int customerId);
    Task SendProductLowStockAlertAsync(int productId, string productName, int currentStock);
    Task SendWelcomeMessageAsync(int customerId, string customerName);
}

public interface IMessageQueueService
{
    Task PublishAsync<T>(string queueName, T message);
    Task SubscribeAsync<T>(string queueName, Func<T, Task> handler);
}

public interface ISearchService
{
    Task<IEnumerable<T>> SearchAsync<T>(string index, string searchTerm) where T : class;
    Task IndexDocumentAsync<T>(string index, string id, T document) where T : class;
    Task DeleteDocumentAsync(string index, string id);
}
