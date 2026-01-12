using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyCoachManagement.Core.Entities;
using MyCoachManagement.Core.Interfaces;

namespace MyCoachManagement.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly ITenantService _tenantService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantService tenantService) : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Coach> Coaches { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Session> Sessions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Tenant
        builder.Entity<Tenant>(entity =>
        {
            entity.HasIndex(e => e.Subdomain).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Subdomain).IsRequired().HasMaxLength(100);
        });

        // Configure Coach with multi-tenant filter
        builder.Entity<Coach>(entity =>
        {
            entity.HasOne(e => e.Tenant)
                .WithMany(e => e.Coaches)
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => e.TenantId == _tenantService.GetCurrentTenantId());
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
        });

        // Configure Client with multi-tenant filter
        builder.Entity<Client>(entity =>
        {
            entity.HasOne(e => e.Tenant)
                .WithMany(e => e.Clients)
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => e.TenantId == _tenantService.GetCurrentTenantId());
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
        });

        // Configure Session with multi-tenant filter
        builder.Entity<Session>(entity =>
        {
            entity.HasOne(e => e.Tenant)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Coach)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.CoachId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Client)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => e.TenantId == _tenantService.GetCurrentTenantId());
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
        });
    }

    public override int SaveChanges()
    {
        ApplyTenantId();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTenantId();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTenantId()
    {
        var currentTenantId = _tenantService.GetCurrentTenantId();
        if (currentTenantId == null) return;

        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added && 
                       e.Entity.GetType().GetProperty("TenantId") != null);

        foreach (var entry in entries)
        {
            var tenantIdProperty = entry.Property("TenantId");
            if (tenantIdProperty.CurrentValue == null || (int)tenantIdProperty.CurrentValue == 0)
            {
                tenantIdProperty.CurrentValue = currentTenantId.Value;
            }
        }
    }
}
