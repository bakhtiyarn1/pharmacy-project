using System.Threading.Channels;

namespace Pharmacy.Application.Notifications;

public class NotificationChannel : INotificationChannel
{
    private readonly Channel<StockAvailableEvent> _channel =
        Channel.CreateUnbounded<StockAvailableEvent>(new UnboundedChannelOptions
        {
            SingleReader = true
        });

    public ValueTask PublishAsync(StockAvailableEvent evt, CancellationToken cancellationToken = default)
        => _channel.Writer.WriteAsync(evt, cancellationToken);

    public IAsyncEnumerable<StockAvailableEvent> ReadAllAsync(CancellationToken cancellationToken = default)
        => _channel.Reader.ReadAllAsync(cancellationToken);
}
