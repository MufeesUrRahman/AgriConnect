using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Entities;

namespace AgriSupplierApi.Data;

public class SupplierDbContext : DbContext
{
    public SupplierDbContext(DbContextOptions<SupplierDbContext> options) : base(options) { }
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
}