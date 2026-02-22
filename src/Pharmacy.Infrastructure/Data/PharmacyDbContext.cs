using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Domain.Entities;
using Pharmacy.Infrastructure.Identity;

namespace Pharmacy.Infrastructure.Data;

public class PharmacyDbContext(DbContextOptions<PharmacyDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IPharmacyDbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<PharmacyEntity> Pharmacies => Set<PharmacyEntity>();
    public DbSet<Stock> Stocks => Set<Stock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<PharmacyEntity>(entity =>
        {
            entity.ToTable("Pharmacies");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.Name).IsRequired().HasMaxLength(300);
            entity.Property(p => p.Address).IsRequired().HasMaxLength(500);
            entity.Property(p => p.Phone).HasMaxLength(20);
            entity.HasIndex(p => new { p.Latitude, p.Longitude });
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Id).ValueGeneratedNever();
            entity.Property(s => s.Price).HasColumnType("decimal(18,2)");

            entity.HasIndex(s => new { s.PharmacyId, s.ProductId }).IsUnique();

            entity.HasOne(s => s.Pharmacy)
                .WithMany(p => p.Stocks)
                .HasForeignKey(s => s.PharmacyId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
