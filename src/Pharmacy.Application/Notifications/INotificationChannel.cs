namespace Pharmacy.Application.Notifications;

public interface INotificationChannel
{
    ValueTask PublishAsync(StockAvailableEvent evt, CancellationToken cancellationToken = default);
    IAsyncEnumerable<StockAvailableEvent> ReadAllAsync(CancellationToken cancellationToken = default);
}
