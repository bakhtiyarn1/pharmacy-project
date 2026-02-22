using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Notifications;
using Pharmacy.Application.Stocks.Commands;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Stocks.Handlers;

public class UpdateStockHandler(
    IPharmacyDbContext context,
    INotificationChannel notificationChannel) : IRequestHandler<UpdateStockCommand, Unit>
{
    public async Task<Unit> Handle(UpdateStockCommand request, CancellationToken cancellationToken)
    {
        var pharmacy = await context.Pharmacies
            .FirstOrDefaultAsync(p => p.Id == request.PharmacyId, cancellationToken)
            ?? throw new ApplicationException("Pharmacy not found");

        if (pharmacy.OwnerId != request.OwnerId)
            throw new UnauthorizedAccessException("You do not own this pharmacy");

        var productExists = await context.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists)
            throw new ApplicationException("Product not found");

        var stock = await context.Stocks
            .FirstOrDefaultAsync(s => s.PharmacyId == request.PharmacyId && s.ProductId == request.ProductId, cancellationToken);

        int previousQuantity = stock?.Quantity ?? 0;

        if (stock is null)
        {
            stock = new Stock
            {
                PharmacyId = request.PharmacyId,
                ProductId = request.ProductId,
                Price = request.NewPrice,
                Quantity = request.NewQuantity
            };
            context.Stocks.Add(stock);
        }
        else
        {
            stock.Price = request.NewPrice;
            stock.Quantity = request.NewQuantity;
        }

        await context.SaveChangesAsync(cancellationToken);

        if (previousQuantity == 0 && request.NewQuantity > 0)
        {
            await notificationChannel.PublishAsync(
                new StockAvailableEvent(request.ProductId, request.PharmacyId, pharmacy.City),
                cancellationToken);
        }

        return Unit.Value;
    }
}
