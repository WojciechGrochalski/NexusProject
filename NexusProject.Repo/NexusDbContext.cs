using Microsoft.EntityFrameworkCore;
using NexusProject.Logic.Models;

namespace NexusProject.Repo;

public class NexusDbContext : DbContext
{

    public NexusDbContext(DbContextOptions<NexusDbContext> options) : base(options) { }

    public DbSet<Rate> Rates { get; set; }
    public DbSet<CurrencyNbp> CurrencyNbps { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyNbp>()
            .HasMany(a => a.Rates)
            .WithOne(k => k.CurrencyNbp)
            .HasForeignKey(k => k.CurrencyNbpId);
    }
}
