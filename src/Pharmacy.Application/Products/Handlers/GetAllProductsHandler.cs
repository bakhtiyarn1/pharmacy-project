using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Products.Queries;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Products.Handlers;

public class GetAllProductsHandler(IPharmacyDbContext context) : IRequestHandler<GetAllProductsQuery, IReadOnlyList<Product>>
{
    public async Task<IReadOnlyList<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }
}
