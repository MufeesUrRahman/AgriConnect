using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Entities;

namespace AgriOfficerApi.Data;

public class OfficerDbContext : DbContext
{
    public OfficerDbContext(DbContextOptions<OfficerDbContext> options) : base(options) { }
    public DbSet<AgricultureOfficer> Officers => Set<AgricultureOfficer>();
    public DbSet<Verification> Verifications => Set<Verification>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
}