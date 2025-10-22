using Microsoft.EntityFrameworkCore;
using Store.G01.Domain.Contracts;
using Store.G01.Domain.Entities;
using Store.G01.Domain.Entities.Products;
using Store.G01.Persistence.Data.Contexts;

namespace Store.G01.Persistence.Repositories;

public class GenericRepository<TKey, TEntity>(StoreDbContext _context) : IGenericRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
{
    public async Task<IEnumerable<TEntity>> GetAllAsync(bool changeTracking = false)
    {
        if (typeof(TEntity) == typeof(Product))
        {
            return changeTracking ? 
                await _context.Products.Include(p => p.Brand).Include(p => p.Type).ToListAsync() as IEnumerable<TEntity>:
                await _context.Products.Include(p => p.Brand).Include(p => p.Type).AsNoTracking().ToListAsync() as IEnumerable<TEntity> ;
        }
        return changeTracking ? 
            await _context.Set<TEntity>().ToListAsync() :
            await _context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity> GetAsync(TKey key)
    {
        if (typeof(TEntity) == typeof(Product))
        {
            return await _context.Products.Include(p => p.Brand).Include(p => p.Type).FirstOrDefaultAsync(p => p.Id == key as int?) as TEntity;
        }
        return await _context.Set<TEntity>().FindAsync(key);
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