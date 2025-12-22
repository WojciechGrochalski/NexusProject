using Microsoft.EntityFrameworkCore;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;
using System.Linq.Expressions;

namespace NexusProject.Repo.Repositories;

public class RepositoryBase<TEntity> : IRrepositoryBase<TEntity> where TEntity : BaseModel
{
    protected readonly NexusDbContext _dbContext;
    protected readonly DbSet<TEntity> _dbSet;

    public RepositoryBase(NexusDbContext context)
    {
        _dbContext = context;
        _dbSet = context.Set<TEntity>();
    }


    public async Task<TEntity?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> filter, params string[] includeProperties)
    {
        var query = ApplyIncludes(_dbSet.AsSplitQuery(), includeProperties);
        return await query.FirstOrDefaultAsync(filter);
    }

    public async Task<IEnumerable<TEntity>> GetByAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<IEnumerable<TEntity>> GetFiltredAllAsync(Expression<Func<TEntity, bool>> filter, params string[] includeProperties)
    {
        var query = ApplyIncludes(_dbSet.AsSplitQuery(), includeProperties);

        if (filter != null)
        {
            query = query.Where(filter);
        }
        return await query.ToListAsync();
    }

    public async Task<bool> AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(TEntity entity)
    {
        _dbSet.Update(entity);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveAsync(TEntity entity)
    {
        _dbSet.Remove(entity);
        return await _dbContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> CreateRangeAsync(IEnumerable<TEntity> entities)
    {
        await _dbSet.AddRangeAsync(entities);
        return await _dbContext.SaveChangesAsync() > 0;

    }

    public async Task<bool> UpdateRangeAsync(IEnumerable<TEntity> models)
    {
        _dbSet.UpdateRange(models);
        return !_dbContext.ChangeTracker.HasChanges() || await _dbContext.SaveChangesAsync() > 0;
    }

    private static IQueryable<TEntity> ApplyIncludes(IQueryable<TEntity> query, params string[] includeProperties)
    {
        foreach (var includeProperty in includeProperties)
        {
            query = query.Include(includeProperty);
        }

        return query;
    }


}
