namespace Pharmacy.Domain.Entities;

public class ProductWaitingList
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public required string TelegramChatId { get; set; }
    public required string City { get; set; }
    public bool IsNotified { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? NotifiedAt { get; set; }

    public Product Product { get; set; } = null!;
}
