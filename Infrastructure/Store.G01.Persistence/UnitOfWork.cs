using System.Collections.Concurrent;
using Store.G01.Domain.Contracts;
using Store.G01.Domain.Entities;
using Store.G01.Persistence.Data.Contexts;
using Store.G01.Persistence.Repositories;

namespace Store.G01.Persistence;

public class UnitOfWork(StoreDbContext _context) : IUnitOfWork
{
    // private Dictionary<string, object> _repositories = new Dictionary<string, object>();
    private ConcurrentDictionary<string, object> _repositories = new ConcurrentDictionary<string, object>();
    
    // public IGenericRepository<TKey, TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>
    // {
    //     var type = typeof(TEntity).Name;
    //     if (!_repositories.ContainsKey(type))
    //     {
    //         var repository = new GenericRepository<TKey, TEntity>(_context);
    //         _repositories.Add(type, repository);
    //     }
    //     return _repositories[type] as IGenericRepository<TKey, TEntity>;
    // }

    public IGenericRepository<TKey, TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>
    {
        return _repositories.GetOrAdd(typeof(TEntity).Name, _ => new GenericRepository<TKey, TEntity>(_context)) as IGenericRepository<TKey, TEntity>;
    }
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}