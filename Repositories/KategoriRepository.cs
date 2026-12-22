using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

public interface IKategoriRepository : IRepository<Kategori>
{
    Task<List<Kategori>> AdaGoreListeleAsync();
    Task<List<Kategori>> AraclariylaListeleAsync();
    Task<bool> AdVarMiAsync(string ad, int haricId = 0);
    Task<bool> AraciVarMiAsync(int kategoriId);
}

public class KategoriRepository : Repository<Kategori>, IKategoriRepository
{
    public KategoriRepository(AppDbContext context) : base(context) { }

    public Task<List<Kategori>> AdaGoreListeleAsync()
        => _dbSet.OrderBy(x => x.Ad).ToListAsync();

    public Task<List<Kategori>> AraclariylaListeleAsync()
        => _dbSet.Include(x => x.Araclar).OrderBy(x => x.Ad).ToListAsync();

    public Task<bool> AdVarMiAsync(string ad, int haricId = 0)
    {
        var temiz = ad.Trim();
        return _dbSet.AnyAsync(x => x.Ad == temiz && x.Id != haricId);
    }

    public Task<bool> AraciVarMiAsync(int kategoriId)
        => _context.Araclar.AnyAsync(x => x.KategoriId == kategoriId);
}
