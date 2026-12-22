using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>Araç yönetimi. Admin ve Personel erişebilir.</summary>
public class AracController : AdminBaseController
{
    private static readonly string[] IzinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IAracRepository _aracRepo;
    private readonly IKategoriRepository _kategoriRepo;
    private readonly ISubeRepository _subeRepo;
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _env;

    public AracController(IAracRepository aracRepo, IKategoriRepository kategoriRepo, ISubeRepository subeRepo,
        IKiralamaRepository kiralamaRepo, IMapper mapper, IWebHostEnvironment env)
    {
        _aracRepo = aracRepo;
        _kategoriRepo = kategoriRepo;
        _subeRepo = subeRepo;
        _kiralamaRepo = kiralamaRepo;
        _mapper = mapper;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await _aracRepo.DetayliListeAsync();
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        var model = new AracFormViewModel();
        await ListeleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AracFormViewModel model)
    {
        await FormuDogrulaAsync(model);
        if (!ModelState.IsValid)
        {
            await ListeleriDoldurAsync(model);
            return View("Form", model);
        }

        // AutoMapper: AracFormViewModel → Arac
        var arac = _mapper.Map<Arac>(model);
        arac.ResimYolu = await ResimKaydetAsync(model.Resim);

        await _aracRepo.AddAsync(arac);
        await _aracRepo.SaveAsync();

        Basari($"{arac.TamAd} eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var arac = await _aracRepo.GetByIdAsync(id);
        if (arac == null) return NotFound();

        // AutoMapper: Arac → AracFormViewModel
        var model = _mapper.Map<AracFormViewModel>(arac);
        await ListeleriDoldurAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(AracFormViewModel model)
    {
        var arac = await _aracRepo.GetByIdAsync(model.Id);
        if (arac == null) return NotFound();

        await FormuDogrulaAsync(model);
        if (!ModelState.IsValid)
        {
            model.MevcutResimYolu = arac.ResimYolu;
            await ListeleriDoldurAsync(model);
            return View("Form", model);
        }

        // AutoMapper: formdaki değerleri mevcut araca aktar
        _mapper.Map(model, arac);

        if (model.Resim != null)
        {
            ResimSil(arac.ResimYolu);
            arac.ResimYolu = await ResimKaydetAsync(model.Resim);
        }

        _aracRepo.Update(arac);
        await _aracRepo.SaveAsync();

        Basari($"{arac.TamAd} güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    /// <summary>AJAX: aracın müsaitlik durumunu tersine çevirir.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikDegistir(int id)
    {
        var arac = await _aracRepo.GetByIdAsync(id);
        if (arac == null)
            return Json(new { basarili = false, mesaj = "Araç bulunamadı." });

        arac.MusaitMi = !arac.MusaitMi;
        _aracRepo.Update(arac);
        await _aracRepo.SaveAsync();

        return Json(new
        {
            basarili = true,
            musait = arac.MusaitMi,
            mesaj = $"{arac.Plaka} artık {(arac.MusaitMi ? "müsait" : "kiralamaya kapalı")}."
        });
    }

    /// <summary>AJAX: aracı siler (kiralama geçmişi yoksa).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var arac = await _aracRepo.GetByIdAsync(id);
        if (arac == null)
            return Json(new { basarili = false, mesaj = "Araç bulunamadı." });

        if (await _kiralamaRepo.AracinKiralamasiVarMiAsync(id))
            return Json(new { basarili = false, mesaj = "Kiralama geçmişi olan araç silinemez. Bunun yerine kiralamaya kapatabilirsiniz." });

        ResimSil(arac.ResimYolu);
        _aracRepo.Delete(arac);
        await _aracRepo.SaveAsync();

        return Json(new { basarili = true, mesaj = $"{arac.TamAd} silindi." });
    }

    // ---------- yardımcılar ----------

    private async Task FormuDogrulaAsync(AracFormViewModel model)
    {
        if (!string.IsNullOrWhiteSpace(model.Plaka) && await _aracRepo.PlakaVarMiAsync(model.Plaka, model.Id))
            ModelState.AddModelError(nameof(model.Plaka), "Bu plaka başka bir araçta kayıtlı.");

        if (model.Resim != null)
        {
            var uzanti = Path.GetExtension(model.Resim.FileName).ToLowerInvariant();
            if (!IzinliUzantilar.Contains(uzanti))
                ModelState.AddModelError(nameof(model.Resim), "Sadece jpg, png veya webp yükleyebilirsiniz.");
            else if (model.Resim.Length > 3 * 1024 * 1024)
                ModelState.AddModelError(nameof(model.Resim), "Resim en fazla 3 MB olabilir.");
        }
    }

    private async Task<string?> ResimKaydetAsync(IFormFile? dosya)
    {
        if (dosya == null || dosya.Length == 0) return null;

        var klasor = Path.Combine(_env.WebRootPath, "images", "araclar");
        Directory.CreateDirectory(klasor);

        var dosyaAdi = $"{Guid.NewGuid():N}{Path.GetExtension(dosya.FileName).ToLowerInvariant()}";
        await using var akis = new FileStream(Path.Combine(klasor, dosyaAdi), FileMode.Create);
        await dosya.CopyToAsync(akis);

        return $"/images/araclar/{dosyaAdi}";
    }

    private void ResimSil(string? yol)
    {
        if (string.IsNullOrEmpty(yol)) return;
        var tamYol = Path.Combine(_env.WebRootPath, yol.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(tamYol)) System.IO.File.Delete(tamYol);
    }

    private async Task ListeleriDoldurAsync(AracFormViewModel model)
    {
        model.Kategoriler = (await _kategoriRepo.AdaGoreListeleAsync())
            .Select(x => new SelectListItem(x.Ad, x.Id.ToString()));

        model.Subeler = (await _subeRepo.AdaGoreListeleAsync())
            .Select(x => new SelectListItem($"{x.Ad} ({x.Sehir})", x.Id.ToString()));
    }
}
