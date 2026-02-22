using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.WaitingList.Commands;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.WaitingList.Handlers;

public class SubscribeToProductHandler(IPharmacyDbContext context)
    : IRequestHandler<SubscribeToProductCommand, Guid>
{
    public async Task<Guid> Handle(SubscribeToProductCommand request, CancellationToken cancellationToken)
    {
        var productExists = await context.Products
            .AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productExists)
            throw new ApplicationException("Product not found");

        var alreadySubscribed = await context.ProductWaitingList
            .AnyAsync(w =>
                w.ProductId == request.ProductId
                && w.TelegramChatId == request.TelegramChatId
                && w.City == request.City
                && !w.IsNotified,
                cancellationToken);

        if (alreadySubscribed)
            throw new ApplicationException("You are already subscribed to this product in this city");

        var entry = new ProductWaitingList
        {
            ProductId = request.ProductId,
            TelegramChatId = request.TelegramChatId,
            City = request.City
        };

        context.ProductWaitingList.Add(entry);
        await context.SaveChangesAsync(cancellationToken);

        return entry.Id;
    }
}
