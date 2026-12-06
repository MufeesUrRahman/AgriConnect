using Microsoft.EntityFrameworkCore;
using FarmerApi.Entities;

namespace FarmerApi.Data;

public class FarmerDbContext : DbContext
{
    public FarmerDbContext(DbContextOptions<FarmerDbContext> options) : base(options) { }
    public DbSet<Farmer> Farmers => Set<Farmer>();
    public DbSet<SupplyRequest> SupplyRequests => Set<SupplyRequest>();
    public DbSet<CropListing> CropListings => Set<CropListing>();
    public DbSet<FarmerOrder> FarmerOrders => Set<FarmerOrder>();
}
