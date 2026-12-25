using FurnitureSales.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FurnitureSales.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<FurnitureModel> Models => Set<FurnitureModel>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Sale> Sales => Set<Sale>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Customer>().HasIndex(c => c.Code).IsUnique();
        mb.Entity<FurnitureModel>().HasIndex(m => m.Article).IsUnique();
        mb.Entity<Contract>().HasIndex(c => c.Number).IsUnique();

        mb.Entity<Contract>()
          .HasOne(c => c.Customer)
          .WithMany()
          .HasForeignKey(c => c.CustomerId)
          .OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Sale>()
          .HasOne(s => s.Contract)
          .WithMany()
          .HasForeignKey(s => s.ContractId)
          .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Sale>()
          .HasOne(s => s.Model)
          .WithMany()
          .HasForeignKey(s => s.ModelId)
          .OnDelete(DeleteBehavior.Restrict);
    }
}