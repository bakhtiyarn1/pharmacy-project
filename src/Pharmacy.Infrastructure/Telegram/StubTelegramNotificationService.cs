using Microsoft.Extensions.Logging;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Infrastructure.Telegram;

public class StubTelegramNotificationService(
    ILogger<StubTelegramNotificationService> logger) : ITelegramNotificationService
{
    public Task SendProductAvailableAsync(
        string telegramChatId,
        string productName,
        string pharmacyName,
        string city,
        decimal price,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "[TG BOT STUB] → Chat {ChatId}: \"{Product}\" appeared in \"{Pharmacy}\" ({City}) for {Price:F2} ₸",
            telegramChatId, productName, pharmacyName, city, price);

        return Task.CompletedTask;
    }
}
