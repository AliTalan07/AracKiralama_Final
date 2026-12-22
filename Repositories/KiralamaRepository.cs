using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

public interface IKiralamaRepository : IRepository<Kiralama>
{
    Task<List<Kiralama>> DetayliListeAsync(KiralamaDurumu? durum = null, int? kullaniciId = null);
    Task<Kiralama?> DetayliGetirAsync(int id);
    Task<List<Kiralama>> SonKiralamalarAsync(int adet);
    Task<bool> AracMusaitMiAsync(int aracId, DateTime baslangic, DateTime bitis, int haricId = 0);
    Task<decimal> ToplamGelirAsync();
    Task<bool> AracinKiralamasiVarMiAsync(int aracId);
    Task<bool> KullanicininKiralamasiVarMiAsync(int kullaniciId);
}

public class KiralamaRepository : Repository<Kiralama>, IKiralamaRepository
{
    public KiralamaRepository(AppDbContext context) : base(context) { }

    public async Task<List<Kiralama>> DetayliListeAsync(KiralamaDurumu? durum = null, int? kullaniciId = null)
    {
        var sorgu = _dbSet.Include(x => x.Arac).Include(x => x.Kullanici).AsQueryable();

        if (durum.HasValue)
            sorgu = sorgu.Where(x => x.Durum == durum);

        if (kullaniciId.HasValue)
            sorgu = sorgu.Where(x => x.KullaniciId == kullaniciId);

        return await sorgu.OrderByDescending(x => x.BaslangicTarihi).ToListAsync();
    }

    public Task<Kiralama?> DetayliGetirAsync(int id)
        => _dbSet.Include(x => x.Arac).Include(x => x.Kullanici)
                 .FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<Kiralama>> SonKiralamalarAsync(int adet)
        => _dbSet.Include(x => x.Arac).Include(x => x.Kullanici)
                 .OrderByDescending(x => x.Id)
                 .Take(adet)
                 .ToListAsync();

    /// <summary>
    /// Aynı araç için tarihleri çakışan, iptal edilmemiş ve tamamlanmamış kiralama var mı?
    /// </summary>
    public async Task<bool> AracMusaitMiAsync(int aracId, DateTime baslangic, DateTime bitis, int haricId = 0)
    {
        var bas = baslangic.Date;
        var bit = bitis.Date;

        var cakisanVar = await _dbSet.AnyAsync(x =>
            x.AracId == aracId &&
            x.Id != haricId &&
            x.Durum != KiralamaDurumu.IptalEdildi &&
            x.Durum != KiralamaDurumu.Tamamlandi &&
            bas < x.BitisTarihi &&
            bit > x.BaslangicTarihi);

        return !cakisanVar;
    }

    public async Task<decimal> ToplamGelirAsync()
        => await _dbSet.Where(x => x.Durum != KiralamaDurumu.IptalEdildi)
                       .SumAsync(x => (decimal?)x.ToplamTutar) ?? 0;

    public Task<bool> AracinKiralamasiVarMiAsync(int aracId)
        => _dbSet.AnyAsync(x => x.AracId == aracId);

    public Task<bool> KullanicininKiralamasiVarMiAsync(int kullaniciId)
        => _dbSet.AnyAsync(x => x.KullaniciId == kullaniciId);
}
