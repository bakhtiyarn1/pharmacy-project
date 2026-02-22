using MediatR;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Products.Commands;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Products.Handlers;

public class CreateProductHandler(IPharmacyDbContext context) : IRequestHandler<CreateProductCommand, Product>
{
    public async Task<Product> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);

        return product;
    }
}
