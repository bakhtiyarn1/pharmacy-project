using MediatR;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Products.Queries;

public record GetAllProductsQuery : IRequest<IReadOnlyList<Product>>;
