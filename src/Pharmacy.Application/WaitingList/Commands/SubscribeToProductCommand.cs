using MediatR;

namespace Pharmacy.Application.WaitingList.Commands;

public record SubscribeToProductCommand(
    Guid ProductId,
    string TelegramChatId,
    string City) : IRequest<Guid>;
