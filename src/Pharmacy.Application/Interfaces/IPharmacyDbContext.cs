using Microsoft.EntityFrameworkCore;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Interfaces;

public interface IPharmacyDbContext
{
    DbSet<Product> Products { get; }
    DbSet<PharmacyEntity> Pharmacies { get; }
    DbSet<Stock> Stocks { get; }
    DbSet<PharmacyChangeRequest> ChangeRequests { get; }
    DbSet<ProductWaitingList> ProductWaitingList { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
