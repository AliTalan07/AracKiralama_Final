using System.Linq.Expressions;

namespace AracKiralama.Repositories;

/// <summary>
/// Ortak (generic) repository arayüzü. Bütün tabloların temel işlemleri burada.
/// Her tablonun kendi repository'si (KategoriRepository, AracRepository ...) bundan türer
/// ve o tabloya özel metotları ekler.
/// </summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();

    Task<List<T>> GetAllAsync(
        Expression<Func<T, bool>>? filtre = null,
        params Expression<Func<T, object>>[] includes);

    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> filtre);

    Task<bool> AnyAsync(Expression<Func<T, bool>> filtre);

    Task<int> CountAsync(Expression<Func<T, bool>>? filtre = null);

    Task AddAsync(T entity);

    void Update(T entity);

    void Delete(T entity);

    Task<int> SaveAsync();
}
