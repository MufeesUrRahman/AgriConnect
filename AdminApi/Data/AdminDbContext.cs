
using Microsoft.EntityFrameworkCore;
using AdminApi.Entities;

namespace AdminApi.Data;

public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options)
        : base(options) { }

    public DbSet<PlatformUser> PlatformUsers => Set<PlatformUser>();

    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<AuthAccount> AuthAccounts => Set<AuthAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuthAccount>()
            .HasIndex(account => account.Email)
            .IsUnique();

        modelBuilder.Entity<AuthAccount>()
            .Property(account => account.Email)
            .HasMaxLength(256)
            .IsRequired();

        modelBuilder.Entity<AuthAccount>()
            .Property(account => account.Role)
            .HasMaxLength(30)
            .IsRequired();

        modelBuilder.Entity<AuthAccount>()
            .Property(account => account.PasswordHash)
            .IsRequired();
    }
}
