using Microsoft.EntityFrameworkCore;
using Store.G01.Domain.Contracts;
using Store.G01.Domain.Entities;
using Store.G01.Persistence.Data.Contexts;

namespace Store.G01.Persistence.Repositories;

public class GenericRepository<TKey, TEntity>(StoreDbContext _context) : IGenericRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
{
    public async Task<IEnumerable<TEntity>> GetAllAsync(bool changeTracking = false)
    {
        // return await _context.Set<TEntity>().ToListAsync();
        return changeTracking ? 
            await _context.Set<TEntity>().ToListAsync() :
            await _context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetAsync(TKey id)
    {
        return await _context.Set<TEntity>().FindAsync(id);
    }

    public async Task AddAsync(TEntity entity)
    {
        await _context.AddAsync(entity);
    }

    public void update(TEntity entity)
    {
        _context.Update(entity);
    }

    public void delete(TEntity entity)
    {
        _context.Remove(entity);
    }
}