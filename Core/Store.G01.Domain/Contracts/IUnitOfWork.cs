using Store.G01.Domain.Entities;

namespace Store.G01.Domain.Contracts;

public interface IUnitOfWork
{
    // generate repository
    IGenericRepository<TKey, TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>;
    
    // save changes
    Task<int> SaveChangesAsync();
}