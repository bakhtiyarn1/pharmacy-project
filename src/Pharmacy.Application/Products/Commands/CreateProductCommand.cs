using MediatR;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Products.Commands;

public record CreateProductCommand(
    string Name,
    decimal Price,
    int StockQuantity = 0
) : IRequest<Product>;
