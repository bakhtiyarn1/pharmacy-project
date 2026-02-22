namespace Pharmacy.Application.Interfaces;

public interface ITelegramNotificationService
{
    Task SendProductAvailableAsync(
        string telegramChatId,
        string productName,
        string pharmacyName,
        string city,
        decimal price,
        CancellationToken cancellationToken = default);
}
