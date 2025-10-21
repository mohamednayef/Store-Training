using Store.G01.Domain.Entities;

namespace Store.G01.Domain.Contracts;

public interface IGenericRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
{
    Task<IEnumerable<TEntity>> GetAllAsync(bool changeTracking = false);
    Task<TEntity> GetAsync(TKey id);
    Task AddAsync(TEntity entity);
    void update(TEntity entity);
    void delete(TEntity entity);
}