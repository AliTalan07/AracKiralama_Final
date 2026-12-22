using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>
/// Kategori yönetimi tamamen AJAX ile çalışır:
/// liste, ekleme, düzenleme ve silme sayfa yenilenmeden yapılır.
/// FİNAL: Sadece Admin rolü erişebilir.
/// </summary>
[Authorize(Roles = Roller.Admin)]
public class KategoriController : AdminBaseController
{
    private readonly IKategoriRepository _kategoriRepo;
    private readonly IMapper _mapper;

    public KategoriController(IKategoriRepository kategoriRepo, IMapper mapper)
    {
        _kategoriRepo = kategoriRepo;
        _mapper = mapper;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Liste()
    {
        var liste = (await _kategoriRepo.AraclariylaListeleAsync())
            .Select(x => new
            {
                x.Id,
                x.Ad,
                x.Aciklama,
                AracSayisi = x.Araclar.Count
            });

        return Json(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Getir(int id)
    {
        var kategori = await _kategoriRepo.GetByIdAsync(id);
        if (kategori == null)
            return Json(new { basarili = false, mesaj = "Kategori bulunamadı." });

        // AutoMapper: Kategori → KategoriViewModel
        return Json(new { basarili = true, veri = _mapper.Map<KategoriViewModel>(kategori) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kaydet(KategoriViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var hata = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return Json(new { basarili = false, mesaj = hata });
        }

        if (await _kategoriRepo.AdVarMiAsync(model.Ad, model.Id))
            return Json(new { basarili = false, mesaj = "Bu isimde bir kategori zaten var." });

        if (model.Id == 0)
        {
            // AutoMapper: KategoriViewModel → yeni Kategori
            await _kategoriRepo.AddAsync(_mapper.Map<Kategori>(model));
        }
        else
        {
            var kategori = await _kategoriRepo.GetByIdAsync(model.Id);
            if (kategori == null)
                return Json(new { basarili = false, mesaj = "Kategori bulunamadı." });

            // AutoMapper: formdaki değerleri mevcut kategoriye aktar
            _mapper.Map(model, kategori);
            _kategoriRepo.Update(kategori);
        }

        await _kategoriRepo.SaveAsync();
        return Json(new { basarili = true, mesaj = model.Id == 0 ? "Kategori eklendi." : "Kategori güncellendi." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var kategori = await _kategoriRepo.GetByIdAsync(id);
        if (kategori == null)
            return Json(new { basarili = false, mesaj = "Kategori bulunamadı." });

        if (await _kategoriRepo.AraciVarMiAsync(id))
            return Json(new { basarili = false, mesaj = "Bu kategoride araç olduğu için silinemez." });

        _kategoriRepo.Delete(kategori);
        await _kategoriRepo.SaveAsync();
        return Json(new { basarili = true, mesaj = "Kategori silindi." });
    }
}
