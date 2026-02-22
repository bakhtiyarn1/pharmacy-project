namespace Pharmacy.Application.Notifications;

public record StockAvailableEvent(
    Guid ProductId,
    Guid PharmacyId,
    string City);
