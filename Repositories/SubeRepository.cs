using AracKiralama.Data;
using AracKiralama.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Repositories;

public interface ISubeRepository : IRepository<Sube>
{
    Task<List<Sube>> AdaGoreListeleAsync();
    Task<List<Sube>> AraclariylaListeleAsync();
    Task<bool> AraciVarMiAsync(int subeId);
}

public class SubeRepository : Repository<Sube>, ISubeRepository
{
    public SubeRepository(AppDbContext context) : base(context) { }

    public Task<List<Sube>> AdaGoreListeleAsync()
        => _dbSet.OrderBy(x => x.Ad).ToListAsync();

    public Task<List<Sube>> AraclariylaListeleAsync()
        => _dbSet.Include(x => x.Araclar).OrderBy(x => x.Sehir).ThenBy(x => x.Ad).ToListAsync();

    public Task<bool> AraciVarMiAsync(int subeId)
        => _context.Araclar.AnyAsync(x => x.SubeId == subeId);
}
