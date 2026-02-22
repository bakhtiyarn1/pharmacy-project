using MediatR;

namespace Pharmacy.Application.Stocks.Commands;

public record UpdateStockCommand(
    Guid PharmacyId,
    Guid ProductId,
    decimal NewPrice,
    int NewQuantity,
    Guid OwnerId) : IRequest<Unit>;
