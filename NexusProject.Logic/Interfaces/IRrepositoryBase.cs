using System.Linq.Expressions;

namespace NexusProject.Logic.Interfaces;

public interface IRrepositoryBase<TEntity>
{
    public Task<TEntity?> GetByIdAsync(Guid id);
    public Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> filter, params string[] includeProperties);
    public Task<IEnumerable<TEntity>> GetByAllAsync();
    public Task<IEnumerable<TEntity>> GetFiltredAllAsync(Expression<Func<TEntity, bool>> filter, params string[] includeProperties);
    public Task<bool> AddAsync(TEntity entity);
    public Task<bool> UpdateAsync(TEntity entity);
    public Task<bool> RemoveAsync(TEntity entity);
    Task<bool> CreateRangeAsync(IEnumerable<TEntity> entities);
    Task<bool> UpdateRangeAsync(IEnumerable<TEntity> models);
}
