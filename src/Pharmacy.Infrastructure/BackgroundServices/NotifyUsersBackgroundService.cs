using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Notifications;

namespace Pharmacy.Infrastructure.BackgroundServices;

public class NotifyUsersBackgroundService(
    INotificationChannel channel,
    IServiceScopeFactory scopeFactory,
    ILogger<NotifyUsersBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("NotifyUsersBackgroundService started");

        await foreach (var evt in channel.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessEventAsync(evt, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process stock event for Product={ProductId} Pharmacy={PharmacyId}",
                    evt.ProductId, evt.PharmacyId);
            }
        }
    }

    private async Task ProcessEventAsync(StockAvailableEvent evt, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<IPharmacyDbContext>();
        var telegram = scope.ServiceProvider.GetRequiredService<ITelegramNotificationService>();

        var waiters = await context.ProductWaitingList
            .Where(w => w.ProductId == evt.ProductId
                     && w.City == evt.City
                     && !w.IsNotified)
            .ToListAsync(ct);

        if (waiters.Count == 0)
            return;

        var stock = await context.Stocks
            .AsNoTracking()
            .Include(s => s.Pharmacy)
            .Include(s => s.Product)
            .FirstOrDefaultAsync(s => s.PharmacyId == evt.PharmacyId && s.ProductId == evt.ProductId, ct);

        if (stock is null || stock.Quantity <= 0)
            return;

        logger.LogInformation("Notifying {Count} subscribers about {Product} in {City}",
            waiters.Count, stock.Product.Name, evt.City);

        foreach (var waiter in waiters)
        {
            await telegram.SendProductAvailableAsync(
                waiter.TelegramChatId,
                stock.Product.Name,
                stock.Pharmacy.Name,
                evt.City,
                stock.Price,
                ct);

            waiter.IsNotified = true;
            waiter.NotifiedAt = DateTime.UtcNow;
        }

        await context.SaveChangesAsync(ct);
    }
}
