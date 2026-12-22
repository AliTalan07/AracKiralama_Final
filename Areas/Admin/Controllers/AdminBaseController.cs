using AracKiralama.Helpers;
using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Areas.Admin.Controllers;

/// <summary>
/// Yönetim panelindeki tüm controller'lar bundan türer.
/// FİNAL - Rol yönetimi: panele "Admin" ve "Personel" rolleri girebilir.
/// Sadece Admin'in girebileceği sayfalarda controller'ın üstüne ayrıca
/// [Authorize(Roles = Roller.Admin)] eklenir (Kullanıcı, Rol, Kategori, Şube).
/// </summary>
[Area("Admin")]
[Authorize(Roles = Roller.PanelErisimi)]
public abstract class AdminBaseController : Controller
{
    protected int AktifKullaniciId => User.KullaniciId() ?? 0;

    protected void Basari(string mesaj) => TempData["Basari"] = mesaj;
    protected void Hata(string mesaj) => TempData["Hata"] = mesaj;
}
