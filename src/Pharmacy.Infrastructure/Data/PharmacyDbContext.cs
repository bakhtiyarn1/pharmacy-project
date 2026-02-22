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
    public DbSet<PharmacyChangeRequest> ChangeRequests => Set<PharmacyChangeRequest>();
    public DbSet<ProductWaitingList> ProductWaitingList => Set<ProductWaitingList>();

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
            entity.Property(p => p.City).IsRequired().HasMaxLength(100);
            entity.Property(p => p.District).HasMaxLength(200);
            entity.Property(p => p.StreetAddress).IsRequired().HasMaxLength(500);
            entity.Property(p => p.Phone).HasMaxLength(20);
            entity.Ignore(p => p.FullAddress);
            entity.HasIndex(p => new { p.Latitude, p.Longitude });
            entity.HasIndex(p => p.City);
            entity.HasIndex(p => p.OwnerId);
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

        modelBuilder.Entity<PharmacyChangeRequest>(entity =>
        {
            entity.ToTable("ChangeRequests");
            entity.HasKey(cr => cr.Id);
            entity.Property(cr => cr.Id).ValueGeneratedNever();
            entity.Property(cr => cr.NewDataJson).IsRequired();
            entity.Property(cr => cr.AdminComment).HasMaxLength(1000);
            entity.Property(cr => cr.Status).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(cr => cr.OwnerId);
            entity.HasIndex(cr => cr.Status);

            entity.HasOne(cr => cr.Pharmacy)
                .WithMany(p => p.ChangeRequests)
                .HasForeignKey(cr => cr.PharmacyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProductWaitingList>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Id).ValueGeneratedNever();
            entity.Property(w => w.TelegramChatId).IsRequired().HasMaxLength(50);
            entity.Property(w => w.City).IsRequired().HasMaxLength(100);

            entity.HasIndex(w => new { w.ProductId, w.City, w.IsNotified });
            entity.HasIndex(w => new { w.ProductId, w.TelegramChatId, w.City })
                .HasFilter("\"IsNotified\" = false")
                .IsUnique();

            entity.HasOne(w => w.Product)
                .WithMany()
                .HasForeignKey(w => w.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
