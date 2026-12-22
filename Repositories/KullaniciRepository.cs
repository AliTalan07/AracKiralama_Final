using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

/// <summary>
/// Kullanıcı listeleme / sorgulama işlemleri.
/// Not: Kullanıcı ekleme, şifre ve rol atama işlemleri Identity'nin UserManager'ı ile yapılır
/// (şifre hash'leme, doğrulama gibi kurallar orada).
/// </summary>
public interface IKullaniciRepository : IRepository<Kullanici>
{
    Task<List<Kullanici>> KiralamalariylaListeleAsync();
    Task<List<Kullanici>> AktifKullanicilarAsync();
    Task<bool> EmailVarMiAsync(string email, int haricId = 0);
}

public class KullaniciRepository : Repository<Kullanici>, IKullaniciRepository
{
    public KullaniciRepository(AppDbContext context) : base(context) { }

    public Task<List<Kullanici>> KiralamalariylaListeleAsync()
        => _dbSet.Include(x => x.Kiralamalar).OrderBy(x => x.AdSoyad).ToListAsync();

    public Task<List<Kullanici>> AktifKullanicilarAsync()
        => _dbSet.Where(x => x.AktifMi).OrderBy(x => x.AdSoyad).ToListAsync();

    public Task<bool> EmailVarMiAsync(string email, int haricId = 0)
    {
        var temiz = email.Trim().ToUpperInvariant();
        return _dbSet.AnyAsync(x => x.NormalizedEmail == temiz && x.Id != haricId);
    }
}
