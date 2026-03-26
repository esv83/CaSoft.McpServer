using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace CaSoft.StaffActivity.Infrastructure.Persistence;

public class StaffActivityDbContext : DbContext
{
    public StaffActivityDbContext(DbContextOptions<StaffActivityDbContext> options)
        : base(options)
    {
    }

    public DbSet<ActiviteJour> ActivitesJour => Set<ActiviteJour>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new ActiviteJourConfiguration());
    }
}
