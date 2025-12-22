using Microsoft.EntityFrameworkCore;
using NexusProject.Logic.Models;

namespace NexusProject.Repo;

public class NexusDbContext : DbContext
{

    public NexusDbContext(DbContextOptions<NexusDbContext> options) : base(options) { }

    public DbSet<CurrencyNbp> CurrencyNbps { get; set; }
    public DbSet<Rate> Rates { get; set; }
}
