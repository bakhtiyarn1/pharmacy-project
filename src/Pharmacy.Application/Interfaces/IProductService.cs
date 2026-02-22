using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<Product> CreateProductAsync(string name, decimal price, CancellationToken cancellationToken = default);
}
