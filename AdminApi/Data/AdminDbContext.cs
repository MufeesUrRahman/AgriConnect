using Microsoft.EntityFrameworkCore;
using AdminApi.Entities;

namespace AdminApi.Data;

public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }
    public DbSet<PlatformUser> PlatformUsers => Set<PlatformUser>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
}