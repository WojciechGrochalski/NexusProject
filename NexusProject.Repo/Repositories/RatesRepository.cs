using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;

namespace NexusProject.Repo.Repositories;

public class RatesRepository : RepositoryBase<Rate>, IRatesRepository
{
    public RatesRepository(NexusDbContext context) : base(context)
    {
    }
}
