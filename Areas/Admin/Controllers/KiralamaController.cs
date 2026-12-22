using AracKiralama.Helpers;
using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.Services;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>Kiralama yönetimi. Admin ve Personel erişebilir.</summary>
public class KiralamaController : AdminBaseController
{
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IAracRepository _aracRepo;
    private readonly IKullaniciRepository _kullaniciRepo;
    private readonly IMapper _mapper;
    private readonly IBildirimServisi _bildirim;

    public KiralamaController(IKiralamaRepository kiralamaRepo, IAracRepository aracRepo,
        IKullaniciRepository kullaniciRepo, IMapper mapper, IBildirimServisi bildirim)
    {
        _kiralamaRepo = kiralamaRepo;
        _aracRepo = aracRepo;
        _kullaniciRepo = kullaniciRepo;
        _mapper = mapper;
        _bildirim = bildirim;
    }

    public async Task<IActionResult> Index(KiralamaDurumu? durum)
    {
        ViewBag.SeciliDurum = durum;
        var liste = await _kiralamaRepo.DetayliListeAsync(durum);
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        var model = new KiralamaFormViewModel();
        await ListeleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KiralamaFormViewModel model)
    {
        var arac = await FormuDogrulaAsync(model);
        if (!ModelState.IsValid || arac == null)
        {
            await ListeleriDoldurAsync(model);
            return View("Form", model);
        }

        // AutoMapper: KiralamaFormViewModel → Kiralama
        var kiralama = _mapper.Map<Kiralama>(model);
        kiralama.ToplamTutar = TutarHesapla(model, arac);

        await _kiralamaRepo.AddAsync(kiralama);
        AracDurumunuGuncelle(arac, kiralama.Durum);
        await _kiralamaRepo.SaveAsync();

        Basari("Kiralama oluşturuldu.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var k = await _kiralamaRepo.GetByIdAsync(id);
        if (k == null) return NotFound();

        // AutoMapper: Kiralama → KiralamaFormViewModel
        var model = _mapper.Map<KiralamaFormViewModel>(k);
        await ListeleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(KiralamaFormViewModel model)
    {
        var kiralama = await _kiralamaRepo.GetByIdAsync(model.Id);
        if (kiralama == null) return NotFound();

        var arac = await FormuDogrulaAsync(model);
        if (!ModelState.IsValid || arac == null)
        {
            await ListeleriDoldurAsync(model);
            return View("Form", model);
        }

        var eskiDurum = kiralama.Durum;

        // AutoMapper: formdaki değerleri mevcut kiralamaya aktar
        _mapper.Map(model, kiralama);
        kiralama.ToplamTutar = TutarHesapla(model, arac);

        _kiralamaRepo.Update(kiralama);
        AracDurumunuGuncelle(arac, kiralama.Durum);
        await _kiralamaRepo.SaveAsync();

        // SignalR: durum değiştiyse üyeye ve diğer yöneticilere anlık bildirim
        if (eskiDurum != kiralama.Durum)
            await _bildirim.KiralamaDurumuDegistiAsync(kiralama, arac.TamAd);

        Basari("Kiralama güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>AJAX: listeden kiralama durumunu değiştirir.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, KiralamaDurumu durum)
    {
        var kiralama = await _kiralamaRepo.GetByIdAsync(id, x => x.Arac!);
        if (kiralama == null)
            return Json(new { basarili = false, mesaj = "Kiralama bulunamadı." });

        kiralama.Durum = durum;
        if (kiralama.Arac != null)
            AracDurumunuGuncelle(kiralama.Arac, durum);

        await _kiralamaRepo.SaveAsync();

        // FİNAL - SignalR: kiralamanın sahibi olan üyeye ve diğer yöneticilere anlık bildirim
        await _bildirim.KiralamaDurumuDegistiAsync(kiralama, kiralama.Arac?.TamAd ?? "");

        return Json(new
        {
            basarili = true,
            mesaj = $"#{kiralama.Id} numaralı kiralama \"{durum.GorunenAd()}\" olarak güncellendi.",
            rozet = durum.RozetSinifi()
        });
    }

    /// <summary>AJAX: formda araç ve tarih değişince tutarı hesaplar.</summary>
    [HttpGet]
    public async Task<IActionResult> FiyatHesapla(int aracId, DateTime baslangic, DateTime bitis, int haricId = 0)
    {
        var arac = await _aracRepo.GetByIdAsync(aracId);
        if (arac == null || bitis.Date <= baslangic.Date)
            return Json(new { basarili = false });

        var gun = Kiralama.GunHesapla(baslangic, bitis);
        var musait = await _kiralamaRepo.AracMusaitMiAsync(aracId, baslangic, bitis, haricId);

        return Json(new { basarili = true, gun, toplam = arac.GunlukFiyat * gun, musait });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var kiralama = await _kiralamaRepo.GetByIdAsync(id, x => x.Arac!);
        if (kiralama == null) return NotFound();

        if (kiralama.Durum == KiralamaDurumu.Teslimde && kiralama.Arac != null)
            kiralama.Arac.MusaitMi = true;

        _kiralamaRepo.Delete(kiralama);
        await _kiralamaRepo.SaveAsync();

        Basari("Kiralama silindi.");
        return RedirectToAction(nameof(Index));
    }

    // ---------- yardımcılar ----------

    private async Task<Arac?> FormuDogrulaAsync(KiralamaFormViewModel model)
    {
        if (model.BitisTarihi.Date <= model.BaslangicTarihi.Date)
            ModelState.AddModelError(nameof(model.BitisTarihi), "İade tarihi alış tarihinden sonra olmalı.");

        var arac = await _aracRepo.GetByIdAsync(model.AracId);
        if (arac == null)
        {
            ModelState.AddModelError(nameof(model.AracId), "Araç seçiniz.");
            return null;
        }

        if (!await _kullaniciRepo.AnyAsync(x => x.Id == model.KullaniciId))
            ModelState.AddModelError(nameof(model.KullaniciId), "Müşteri seçiniz.");

        var iptalVeyaBitmis = model.Durum is KiralamaDurumu.IptalEdildi or KiralamaDurumu.Tamamlandi;
        if (ModelState.IsValid && !iptalVeyaBitmis &&
            !await _kiralamaRepo.AracMusaitMiAsync(model.AracId, model.BaslangicTarihi, model.BitisTarihi, model.Id))
        {
            ModelState.AddModelError(string.Empty, "Bu araç seçilen tarihlerde başka bir kiralamada.");
        }

        return arac;
    }

    /// <summary>Tutarı her zaman sunucu hesaplar: gün sayısı × günlük fiyat.</summary>
    private static decimal TutarHesapla(KiralamaFormViewModel model, Arac arac)
        => arac.GunlukFiyat * Kiralama.GunHesapla(model.BaslangicTarihi, model.BitisTarihi);

    /// <summary>Araç teslim edilince kiralamaya kapanır, iade/iptal olunca tekrar açılır.</summary>
    private static void AracDurumunuGuncelle(Arac arac, KiralamaDurumu durum)
    {
        if (durum == KiralamaDurumu.Teslimde)
            arac.MusaitMi = false;
        else if (durum is KiralamaDurumu.Tamamlandi or KiralamaDurumu.IptalEdildi)
            arac.MusaitMi = true;
    }

    private async Task ListeleriDoldurAsync(KiralamaFormViewModel model)
    {
        model.Araclar = (await _aracRepo.GetAllAsync())
            .OrderBy(x => x.Marka).ThenBy(x => x.Model)
            .Select(x => new SelectListItem($"{x.Plaka} - {x.TamAd} ({x.GunlukFiyat:N0} ₺/gün)", x.Id.ToString()));

        model.Kullanicilar = (await _kullaniciRepo.AktifKullanicilarAsync())
            .Select(x => new SelectListItem($"{x.AdSoyad} ({x.Email})", x.Id.ToString()));
    }
}
