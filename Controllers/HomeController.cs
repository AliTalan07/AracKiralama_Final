using AracKiralama.Helpers;
using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.Services;
using AracKiralama.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers;

/// <summary>Kullanıcı arayüzü (site ön yüzü) sayfaları.</summary>
public class HomeController : Controller
{
    private readonly IAracRepository _aracRepo;
    private readonly IKategoriRepository _kategoriRepo;
    private readonly ISubeRepository _subeRepo;
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IBildirimServisi _bildirim;

    public HomeController(IAracRepository aracRepo, IKategoriRepository kategoriRepo, ISubeRepository subeRepo,
        IKiralamaRepository kiralamaRepo, IBildirimServisi bildirim)
    {
        _aracRepo = aracRepo;
        _kategoriRepo = kategoriRepo;
        _subeRepo = subeRepo;
        _kiralamaRepo = kiralamaRepo;
        _bildirim = bildirim;
    }

    public async Task<IActionResult> Index(int? kategoriId, string? arama)
    {
        var model = new VitrinViewModel
        {
            Araclar = await _aracRepo.VitrinListesiAsync(kategoriId, arama, sadeceMusait: false),
            Kategoriler = await _kategoriRepo.AdaGoreListeleAsync(),
            KategoriId = kategoriId,
            Arama = arama
        };
        return View(model);
    }

    public async Task<IActionResult> Detay(int id)
    {
        var arac = await _aracRepo.DetayliGetirAsync(id);
        if (arac == null) return NotFound();

        return View(new AracDetayViewModel { Arac = arac, Form = new KiralaViewModel { AracId = id } });
    }

    /// <summary>FİNAL: Şubelerimiz sayfası.</summary>
    public async Task<IActionResult> Subeler()
    {
        var liste = await _subeRepo.AraclariylaListeleAsync();
        return View(liste);
    }

    /// <summary>FİNAL: Hakkımızda ve iletişim sayfası.</summary>
    public IActionResult Iletisim() => View();

    /// <summary>AJAX: seçilen tarihlere göre fiyat ve müsaitlik bilgisi.</summary>
    [HttpGet]
    public async Task<IActionResult> FiyatHesapla(int aracId, DateTime baslangic, DateTime bitis)
    {
        var arac = await _aracRepo.GetByIdAsync(aracId);
        if (arac == null) return Json(new { basarili = false, mesaj = "Araç bulunamadı." });

        if (bitis.Date <= baslangic.Date)
            return Json(new { basarili = false, mesaj = "İade tarihi alış tarihinden sonra olmalı." });

        var gun = Kiralama.GunHesapla(baslangic, bitis);
        var musait = await _kiralamaRepo.AracMusaitMiAsync(aracId, baslangic, bitis);

        return Json(new
        {
            basarili = true,
            gun,
            toplam = arac.GunlukFiyat * gun,
            musait,
            mesaj = musait ? "Araç bu tarihlerde müsait." : "Araç bu tarihlerde başka bir kiralamada."
        });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kirala(KiralaViewModel form)
    {
        var arac = await _aracRepo.DetayliGetirAsync(form.AracId);
        if (arac == null) return NotFound();

        if (form.BaslangicTarihi.Date < DateTime.Today)
            ModelState.AddModelError(string.Empty, "Geçmiş bir tarih seçilemez.");

        if (form.BitisTarihi.Date <= form.BaslangicTarihi.Date)
            ModelState.AddModelError(string.Empty, "İade tarihi alış tarihinden sonra olmalı.");

        if (!arac.MusaitMi)
            ModelState.AddModelError(string.Empty, "Bu araç şu an kiralamaya kapalı.");

        if (ModelState.IsValid && !await _kiralamaRepo.AracMusaitMiAsync(arac.Id, form.BaslangicTarihi, form.BitisTarihi))
            ModelState.AddModelError(string.Empty, "Araç seçtiğiniz tarihlerde müsait değil.");

        if (!ModelState.IsValid)
            return View("Detay", new AracDetayViewModel { Arac = arac, Form = form });

        var kiralama = new Kiralama
        {
            AracId = arac.Id,
            KullaniciId = User.KullaniciId() ?? 0,
            BaslangicTarihi = form.BaslangicTarihi.Date,
            BitisTarihi = form.BitisTarihi.Date,
            ToplamTutar = arac.GunlukFiyat * Kiralama.GunHesapla(form.BaslangicTarihi, form.BitisTarihi),
            Durum = KiralamaDurumu.Beklemede,
            Not = form.Not
        };

        await _kiralamaRepo.AddAsync(kiralama);
        await _kiralamaRepo.SaveAsync();

        // FİNAL - SignalR: yönetim panelindeki herkese anlık "yeni kiralama talebi" bildirimi
        await _bildirim.YeniKiralamaAsync(kiralama, User.AdSoyad(), arac.TamAd);

        TempData["Basari"] = "Kiralama talebiniz alındı. Onaylandığında bu sayfada anlık olarak göreceksiniz.";
        return RedirectToAction("Kiralamalarim", "Hesap");
    }

    public IActionResult Hata() => View();
}
