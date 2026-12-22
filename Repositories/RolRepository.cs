using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

/// <summary>
/// Rol listeleme / sorgulama işlemleri.
/// Rol ekleme, silme, kullanıcıya rol atama işlemleri Identity'nin RoleManager / UserManager'ı ile yapılır.
/// </summary>
public interface IRolRepository : IRepository<Rol>
{
    /// <summary>Her rolün kaç kullanıcıda olduğunu döner. (RolId → kullanıcı sayısı)</summary>
    Task<Dictionary<int, int>> KullaniciSayilariAsync();
    Task<List<Rol>> AdaGoreListeleAsync();
}

public class RolRepository : Repository<Rol>, IRolRepository
{
    public RolRepository(AppDbContext context) : base(context) { }

    public Task<Dictionary<int, int>> KullaniciSayilariAsync()
        => _context.UserRoles
                   .GroupBy(x => x.RoleId)
                   .Select(g => new { RolId = g.Key, Sayi = g.Count() })
                   .ToDictionaryAsync(x => x.RolId, x => x.Sayi);

    public Task<List<Rol>> AdaGoreListeleAsync()
        => _dbSet.OrderBy(x => x.Id).ToListAsync();
}
