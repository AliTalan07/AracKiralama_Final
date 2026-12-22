using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>FİNAL: Sadece Admin rolü erişebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class SubeController : AdminBaseController
{
    private readonly ISubeRepository _subeRepo;
    private readonly IMapper _mapper;

    public SubeController(ISubeRepository subeRepo, IMapper mapper)
    {
        _subeRepo = subeRepo;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var liste = await _subeRepo.AraclariylaListeleAsync();
        return View(liste);
    }

    [HttpGet]
    public IActionResult Ekle() => View("Form", new SubeViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(SubeViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        // AutoMapper: SubeViewModel → Sube
        await _subeRepo.AddAsync(_mapper.Map<Sube>(model));
        await _subeRepo.SaveAsync();

        Basari("Şube eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var sube = await _subeRepo.GetByIdAsync(id);
        if (sube == null) return NotFound();

        // AutoMapper: Sube → SubeViewModel
        return View("Form", _mapper.Map<SubeViewModel>(sube));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(SubeViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var sube = await _subeRepo.GetByIdAsync(model.Id);
        if (sube == null) return NotFound();

        // AutoMapper: formdaki değerleri mevcut şubeye aktar
        _mapper.Map(model, sube);
        _subeRepo.Update(sube);
        await _subeRepo.SaveAsync();

        Basari("Şube güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var sube = await _subeRepo.GetByIdAsync(id);
        if (sube == null) return NotFound();

        if (await _subeRepo.AraciVarMiAsync(id))
        {
            Hata("Bu şubeye bağlı araçlar olduğu için silinemez.");
        }
        else
        {
            _subeRepo.Delete(sube);
            await _subeRepo.SaveAsync();
            Basari("Şube silindi.");
        }

        return RedirectToAction(nameof(Index));
    }
}
