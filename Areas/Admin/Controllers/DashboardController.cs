using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly IAracRepository _aracRepo;
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IKategoriRepository _kategoriRepo;
    private readonly UserManager<Kullanici> _userManager;

    public DashboardController(IAracRepository aracRepo, IKiralamaRepository kiralamaRepo,
        IKategoriRepository kategoriRepo, UserManager<Kullanici> userManager)
    {
        _aracRepo = aracRepo;
        _kiralamaRepo = kiralamaRepo;
        _kategoriRepo = kategoriRepo;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var kategoriler = await _kategoriRepo.AraclariylaListeleAsync();

        var model = new DashboardViewModel
        {
            AracSayisi = await _aracRepo.CountAsync(),
            MusaitAracSayisi = await _aracRepo.CountAsync(x => x.MusaitMi),
            KiralamaSayisi = await _kiralamaRepo.CountAsync(),
            AktifKiralamaSayisi = await _kiralamaRepo.CountAsync(x => x.Durum == KiralamaDurumu.Teslimde),
            BekleyenKiralamaSayisi = await _kiralamaRepo.CountAsync(x => x.Durum == KiralamaDurumu.Beklemede),
            // Identity: role göre kullanıcı sayısı
            UyeSayisi = (await _userManager.GetUsersInRoleAsync(Roller.Uye)).Count,
            PersonelSayisi = (await _userManager.GetUsersInRoleAsync(Roller.Personel)).Count,
            ToplamGelir = await _kiralamaRepo.ToplamGelirAsync(),
            SonKiralamalar = await _kiralamaRepo.SonKiralamalarAsync(6),
            KategoriAdlari = kategoriler.Select(x => x.Ad).ToList(),
            KategoriAracSayilari = kategoriler.Select(x => x.Araclar.Count).ToList()
        };

        return View(model);
    }
}
