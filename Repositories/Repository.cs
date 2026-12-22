using System.Linq.Expressions;
using AracKiralama.Data;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

/// <summary>
/// Generic repository'nin uygulaması. Doğrudan kullanılmaz;
/// her tablonun kendi repository sınıfı bu sınıftan türer.
/// </summary>
public abstract class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public async Task<List<T>> GetAllAsync(
        Expression<Func<T, bool>>? filtre = null,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> sorgu = _dbSet;

        foreach (var include in includes)
            sorgu = sorgu.Include(include);

        if (filtre != null)
            sorgu = sorgu.Where(filtre);

        // Bütün tablolarda "Id" kolonu var, en yeniler üstte
        return await sorgu.OrderByDescending(x => EF.Property<int>(x, "Id")).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> sorgu = _dbSet;

        foreach (var include in includes)
            sorgu = sorgu.Include(include);

        return await sorgu.FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id);
    }

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filtre)
        => _dbSet.FirstOrDefaultAsync(filtre);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filtre)
        => _dbSet.AnyAsync(filtre);

    public Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null)
        => filtre == null ? _dbSet.CountAsync() : _dbSet.CountAsync(filtre);

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity) => _dbSet.Update(entity);

    public void Delete(T entity) => _dbSet.Remove(entity);

    public Task<int> SaveAsync() => _context.SaveChangesAsync();
}
