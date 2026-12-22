using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

public interface IAracRepository : IRepository<Arac>
{
    Task<List<Arac>> DetayliListeAsync();
    Task<Arac?> DetayliGetirAsync(int id);
    Task<List<Arac>> VitrinListesiAsync(int? kategoriId, string? arama, bool sadeceMusait);
    Task<bool> PlakaVarMiAsync(string plaka, int haricId = 0);
}

public class AracRepository : Repository<Arac>, IAracRepository
{
    public AracRepository(AppDbContext context) : base(context) { }

    public Task<List<Arac>> DetayliListeAsync()
        => _dbSet.Include(x => x.Kategori)
                 .Include(x => x.Sube)
                 .OrderByDescending(x => x.Id)
                 .ToListAsync();

    public Task<Arac?> DetayliGetirAsync(int id)
        => _dbSet.Include(x => x.Kategori)
                 .Include(x => x.Sube)
                 .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<List<Arac>> VitrinListesiAsync(int? kategoriId, string? arama, bool sadeceMusait)
    {
        var sorgu = _dbSet.Include(x => x.Kategori).Include(x => x.Sube).AsQueryable();

        if (sadeceMusait)
            sorgu = sorgu.Where(x => x.MusaitMi);

        if (kategoriId.HasValue && kategoriId > 0)
            sorgu = sorgu.Where(x => x.KategoriId == kategoriId);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            arama = arama.Trim();
            sorgu = sorgu.Where(x => x.Marka.Contains(arama) || x.Model.Contains(arama));
        }

        return await sorgu.OrderBy(x => x.GunlukFiyat).ToListAsync();
    }

    public Task<bool> PlakaVarMiAsync(string plaka, int haricId = 0)
    {
        var temiz = plaka.Trim().ToUpper();
        return _dbSet.AnyAsync(x => x.Plaka == temiz && x.Id != haricId);
    }
}
