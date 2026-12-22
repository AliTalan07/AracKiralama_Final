using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>
/// FİNAL: Rol (yetki) yönetimi. Roller ASP.NET Identity'nin RoleManager'ı ile yönetilir.
/// Hazır roller (Admin, Personel, Uye) silinemez ve adları değiştirilemez.
/// Kullanıcılara rol atama "Kullanıcılar" sayfasındaki düzenleme formundan yapılır.
/// Sadece Admin rolü erişebilir.
/// </summary>
[Authorize(Roles = Roller.Admin)]
public class RolController : AdminBaseController
{
    private readonly RoleManager<Rol> _roleManager;
    private readonly UserManager<Kullanici> _userManager;
    private readonly IRolRepository _rolRepo;
    private readonly IMapper _mapper;

    public RolController(RoleManager<Rol> roleManager, UserManager<Kullanici> userManager,
        IRolRepository rolRepo, IMapper mapper)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _rolRepo = rolRepo;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var roller = await _rolRepo.AdaGoreListeleAsync();
        var sayilar = await _rolRepo.KullaniciSayilariAsync();

        // AutoMapper: Rol → RolListeViewModel
        var liste = _mapper.Map<List<RolListeViewModel>>(roller);
        foreach (var r in liste)
            r.KullaniciSayisi = sayilar.TryGetValue(r.Id, out var sayi) ? sayi : 0;

        return View(liste);
    }

    /// <summary>Bir roldeki kullanıcıları gösterir.</summary>
    public async Task<IActionResult> Kullanicilar(int id)
    {
        var rol = await _roleManager.FindByIdAsync(id.ToString());
        if (rol == null) return NotFound();

        ViewBag.RolAdi = rol.Name;
        var kullanicilar = await _userManager.GetUsersInRoleAsync(rol.Name!);
        return View(kullanicilar.OrderBy(x => x.AdSoyad).ToList());
    }

    [HttpGet]
    public IActionResult Ekle() => View("Form", new RolViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(RolViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        // AutoMapper: RolViewModel → Rol
        var rol = _mapper.Map<Rol>(model);

        // Identity: rolü oluşturur (aynı isimde rol varsa hata döner)
        var sonuc = await _roleManager.CreateAsync(rol);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View("Form", model);
        }

        Basari($"\"{rol.Name}\" rolü oluşturuldu.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var rol = await _roleManager.FindByIdAsync(id.ToString());
        if (rol == null) return NotFound();

        ViewBag.SistemRolu = Roller.SistemRolleri.Contains(rol.Name ?? "");
        // AutoMapper: Rol → RolViewModel
        return View("Form", _mapper.Map<RolViewModel>(rol));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(RolViewModel model)
    {
        var rol = await _roleManager.FindByIdAsync(model.Id.ToString());
        if (rol == null) return NotFound();

        var sistemRolu = Roller.SistemRolleri.Contains(rol.Name ?? "");
        ViewBag.SistemRolu = sistemRolu;

        // Hazır rollerin adı değişirse [Authorize(Roles = "Admin")] gibi yerler bozulur
        if (sistemRolu && model.Name.Trim() != rol.Name)
            ModelState.AddModelError(nameof(model.Name), "Hazır rollerin adı değiştirilemez, sadece açıklaması değişebilir.");

        if (!ModelState.IsValid) return View("Form", model);

        // AutoMapper: formdaki değerleri mevcut role aktar
        _mapper.Map(model, rol);

        var sonuc = await _roleManager.UpdateAsync(rol);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View("Form", model);
        }

        Basari("Rol güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        var rol = await _roleManager.FindByIdAsync(id.ToString());
        if (rol == null) return NotFound();

        if (Roller.SistemRolleri.Contains(rol.Name ?? ""))
        {
            Hata("Hazır roller (Admin, Personel, Uye) silinemez.");
            return RedirectToAction(nameof(Index));
        }

        var kullaniciVar = (await _userManager.GetUsersInRoleAsync(rol.Name!)).Any();
        if (kullaniciVar)
        {
            Hata("Bu role atanmış kullanıcılar var. Önce kullanıcıların rolünü değiştirin.");
            return RedirectToAction(nameof(Index));
        }

        await _roleManager.DeleteAsync(rol);
        Basari($"\"{rol.Name}\" rolü silindi.");
        return RedirectToAction(nameof(Index));
    }
}
