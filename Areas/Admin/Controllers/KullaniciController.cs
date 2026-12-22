using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>
/// FİNAL: Kullanıcı yönetimi ASP.NET Identity ile.
/// Listeleme repository ile, ekleme / şifre / rol atama UserManager ile yapılır.
/// Sadece Admin rolü erişebilir.
/// </summary>
[Authorize(Roles = Roller.Admin)]
public class KullaniciController : AdminBaseController
{
    private readonly UserManager<Kullanici> _userManager;
    private readonly IKullaniciRepository _kullaniciRepo;
    private readonly IRolRepository _rolRepo;
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IMapper _mapper;

    public KullaniciController(UserManager<Kullanici> userManager, IKullaniciRepository kullaniciRepo,
        IRolRepository rolRepo, IKiralamaRepository kiralamaRepo, IMapper mapper)
    {
        _userManager = userManager;
        _kullaniciRepo = kullaniciRepo;
        _rolRepo = rolRepo;
        _kiralamaRepo = kiralamaRepo;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var kullanicilar = await _kullaniciRepo.KiralamalariylaListeleAsync();
        var liste = new List<KullaniciListeViewModel>();

        foreach (var k in kullanicilar)
        {
            // AutoMapper: Kullanici → KullaniciListeViewModel
            var satir = _mapper.Map<KullaniciListeViewModel>(k);
            satir.Roller = await _userManager.GetRolesAsync(k);   // Identity: kullanıcının rolleri
            liste.Add(satir);
        }

        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        var model = new KullaniciFormViewModel { SeciliRoller = new List<string> { Roller.Uye } };
        await RolleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(KullaniciFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Sifre))
            ModelState.AddModelError(nameof(model.Sifre), "Yeni kullanıcı için şifre zorunludur.");

        if (!model.SeciliRoller.Any())
            ModelState.AddModelError(nameof(model.SeciliRoller), "En az bir rol seçiniz.");

        if (!ModelState.IsValid)
        {
            await RolleriDoldurAsync(model);
            return View("Form", model);
        }

        // AutoMapper: KullaniciFormViewModel → Kullanici
        var kullanici = _mapper.Map<Kullanici>(model);
        kullanici.EmailConfirmed = true;

        // Identity: şifreyi hash'leyerek kullanıcıyı oluşturur (e-posta tekrarını da kontrol eder)
        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre!);
        if (!sonuc.Succeeded)
        {
            HatalariEkle(sonuc);
            await RolleriDoldurAsync(model);
            return View("Form", model);
        }

        // Identity: seçilen rolleri ata
        await _userManager.AddToRolesAsync(kullanici, model.SeciliRoller);

        Basari("Kullanıcı eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var kullanici = await _userManager.FindByIdAsync(id.ToString());
        if (kullanici == null) return NotFound();

        // AutoMapper: Kullanici → KullaniciFormViewModel
        var model = _mapper.Map<KullaniciFormViewModel>(kullanici);
        model.SeciliRoller = (await _userManager.GetRolesAsync(kullanici)).ToList();
        await RolleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(KullaniciFormViewModel model)
    {
        var kullanici = await _userManager.FindByIdAsync(model.Id.ToString());
        if (kullanici == null) return NotFound();

        if (model.Id == AktifKullaniciId && (!model.SeciliRoller.Contains(Roller.Admin) || !model.AktifMi))
            ModelState.AddModelError(string.Empty, "Kendi Admin yetkinizi kaldıramaz veya hesabınızı pasifleştiremezsiniz.");

        if (!model.SeciliRoller.Any())
            ModelState.AddModelError(nameof(model.SeciliRoller), "En az bir rol seçiniz.");

        if (!ModelState.IsValid)
        {
            await RolleriDoldurAsync(model);
            return View("Form", model);
        }

        // AutoMapper: formdaki değerleri mevcut kullanıcıya aktar
        _mapper.Map(model, kullanici);

        var sonuc = await _userManager.UpdateAsync(kullanici);
        if (!sonuc.Succeeded)
        {
            HatalariEkle(sonuc);
            await RolleriDoldurAsync(model);
            return View("Form", model);
        }

        // Şifre girildiyse değiştir (Identity: eski hash silinir, yenisi eklenir)
        if (!string.IsNullOrWhiteSpace(model.Sifre))
        {
            await _userManager.RemovePasswordAsync(kullanici);
            var sifreSonuc = await _userManager.AddPasswordAsync(kullanici, model.Sifre);
            if (!sifreSonuc.Succeeded)
            {
                HatalariEkle(sifreSonuc);
                await RolleriDoldurAsync(model);
                return View("Form", model);
            }
        }

        // Rolleri güncelle: eskiden olup şimdi seçilmeyenleri çıkar, yeni seçilenleri ekle
        var mevcutRoller = await _userManager.GetRolesAsync(kullanici);
        await _userManager.RemoveFromRolesAsync(kullanici, mevcutRoller.Except(model.SeciliRoller));
        await _userManager.AddToRolesAsync(kullanici, model.SeciliRoller.Except(mevcutRoller));

        // Rolleri değişen kullanıcının oturumu bir sonraki istekte yenilensin
        await _userManager.UpdateSecurityStampAsync(kullanici);

        Basari("Kullanıcı güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>AJAX: kullanıcıyı aktif / pasif yapar.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AktiflikDegistir(int id)
    {
        if (id == AktifKullaniciId)
            return Json(new { basarili = false, mesaj = "Kendi hesabınızı pasifleştiremezsiniz." });

        var kullanici = await _userManager.FindByIdAsync(id.ToString());
        if (kullanici == null)
            return Json(new { basarili = false, mesaj = "Kullanıcı bulunamadı." });

        kullanici.AktifMi = !kullanici.AktifMi;
        await _userManager.UpdateAsync(kullanici);

        // Pasif yapılan kullanıcının açık oturumu da geçersiz olsun
        await _userManager.UpdateSecurityStampAsync(kullanici);

        return Json(new
        {
            basarili = true,
            aktif = kullanici.AktifMi,
            mesaj = $"{kullanici.AdSoyad} {(kullanici.AktifMi ? "aktifleştirildi" : "pasifleştirildi")}."
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        if (id == AktifKullaniciId)
        {
            Hata("Kendi hesabınızı silemezsiniz.");
            return RedirectToAction(nameof(Index));
        }

        var kullanici = await _userManager.FindByIdAsync(id.ToString());
        if (kullanici == null) return NotFound();

        if (await _kiralamaRepo.KullanicininKiralamasiVarMiAsync(id))
        {
            Hata("Kiralama geçmişi olan kullanıcı silinemez, pasifleştirebilirsiniz.");
        }
        else
        {
            await _userManager.DeleteAsync(kullanici);
            Basari("Kullanıcı silindi.");
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------- yardımcılar ----------

    private async Task RolleriDoldurAsync(KullaniciFormViewModel model)
    {
        model.TumRoller = (await _rolRepo.AdaGoreListeleAsync())
            .Select(x => x.Name ?? "")
            .Where(x => x != "")
            .ToList();
    }

    private void HatalariEkle(IdentityResult sonuc)
    {
        foreach (var hata in sonuc.Errors)
            ModelState.AddModelError(string.Empty, hata.Description);
    }
}
