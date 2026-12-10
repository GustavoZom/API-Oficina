using Microsoft.EntityFrameworkCore;
using Oficina.Domain.Interfaces;

namespace Oficina.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly OficinaDbContext _context;
    protected readonly DbSet<T> _set;

    public Repository(OficinaDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
        => await _set.AsNoTracking().ToListAsync();

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        var entity = await _set.FindAsync(id);
        if (entity is not null) _context.Entry(entity).State = EntityState.Detached;
        return entity;
    }

    public virtual async Task AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(int id)
    {
        var entity = await _set.FindAsync(id);
        if (entity is null) return;
        _set.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
