using AracKiralama.Helpers;
using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.Services;
using AracKiralama.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AracKiralama.Controllers;

/// <summary>
/// FİNAL: Üyelik işlemleri artık ASP.NET Identity ile yapılıyor.
/// UserManager   → kullanıcı oluşturma, şifre, rol işlemleri
/// SignInManager → giriş / çıkış (cookie'yi Identity oluşturur)
/// </summary>
public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _userManager;
    private readonly SignInManager<Kullanici> _signInManager;
    private readonly IKiralamaRepository _kiralamaRepo;
    private readonly IMapper _mapper;
    private readonly IBildirimServisi _bildirim;

    public HesapController(UserManager<Kullanici> userManager, SignInManager<Kullanici> signInManager,
        IKiralamaRepository kiralamaRepo, IMapper mapper, IBildirimServisi bildirim)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _kiralamaRepo = kiralamaRepo;
        _mapper = mapper;
        _bildirim = bildirim;
    }

    // ==================== GİRİŞ ====================

    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new GirisViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (kullanici == null)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        if (!kullanici.AktifMi)
        {
            ModelState.AddModelError(string.Empty, "Hesabınız pasif durumda. Yönetici ile iletişime geçin.");
            return View(model);
        }

        // Identity şifreyi hash ile karşılaştırır, doğruysa cookie oluşturur.
        // lockoutOnFailure: 5 hatalı denemede hesap 5 dakika kilitlenir.
        var sonuc = await _signInManager.PasswordSignInAsync(kullanici, model.Sifre, model.BeniHatirla, lockoutOnFailure: true);

        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme. Hesabınız 5 dakika kilitlendi.");
            return View(model);
        }

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        // Admin ve Personel panele, üyeler ana sayfaya
        if (await _userManager.IsInRoleAsync(kullanici, Roller.Admin) ||
            await _userManager.IsInRoleAsync(kullanici, Roller.Personel))
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

        return RedirectToAction("Index", "Home");
    }

    // ==================== KAYIT ====================

    [HttpGet]
    public IActionResult Kayit()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new KayitViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // AutoMapper: KayitViewModel → Kullanici
        var kullanici = _mapper.Map<Kullanici>(model);

        // Identity: şifreyi hash'leyip kullanıcıyı kaydeder
        var sonuc = await _userManager.CreateAsync(kullanici, model.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View(model);
        }

        // Yeni üyeye "Uye" rolü verilir
        await _userManager.AddToRoleAsync(kullanici, Roller.Uye);

        await _signInManager.SignInAsync(kullanici, isPersistent: false);

        // SignalR: yöneticilere "yeni üye" bildirimi
        await _bildirim.YeniUyeAsync(kullanici);

        TempData["Basari"] = "Kaydınız oluşturuldu, hoş geldiniz!";
        return RedirectToAction("Index", "Home");
    }

    // ==================== ÇIKIŞ ====================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // ==================== PROFİL ====================

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return RedirectToAction(nameof(Giris));

        // AutoMapper: Kullanici → ProfilViewModel
        var model = _mapper.Map<ProfilViewModel>(kullanici);
        model.KiralamaSayisi = await _kiralamaRepo.CountAsync(x => x.KullaniciId == kullanici.Id);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profil(ProfilViewModel model)
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return RedirectToAction(nameof(Giris));

        if (!ModelState.IsValid)
        {
            model.Email = kullanici.Email;
            model.OlusturmaTarihi = kullanici.OlusturmaTarihi;
            return View(model);
        }

        // AutoMapper: formdaki ad soyad ve telefonu mevcut kullanıcıya aktar
        _mapper.Map(model, kullanici);
        var sonuc = await _userManager.UpdateAsync(kullanici);

        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View(model);
        }

        // Ad soyad cookie'de de tutulduğu için oturumu yenile
        await _signInManager.RefreshSignInAsync(kullanici);

        TempData["Basari"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Profil));
    }

    // ==================== ŞİFRE DEĞİŞTİR ====================

    [Authorize]
    [HttpGet]
    public IActionResult SifreDegistir() => View(new SifreDegistirViewModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreDegistir(SifreDegistirViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return RedirectToAction(nameof(Giris));

        // Identity: mevcut şifreyi doğrular, yenisini hash'leyip kaydeder
        var sonuc = await _userManager.ChangePasswordAsync(kullanici, model.MevcutSifre, model.YeniSifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View(model);
        }

        await _signInManager.RefreshSignInAsync(kullanici);
        TempData["Basari"] = "Şifreniz değiştirildi.";
        return RedirectToAction(nameof(Profil));
    }

    // ==================== KİRALAMALARIM ====================

    [Authorize]
    public async Task<IActionResult> Kiralamalarim()
    {
        var id = User.KullaniciId() ?? 0;
        var liste = await _kiralamaRepo.DetayliListeAsync(kullaniciId: id);
        return View(liste);
    }

    /// <summary>Üye, henüz onaylanmamış (Beklemede) talebini iptal edebilir.</summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> KiralamaIptal(int id)
    {
        var kullaniciId = User.KullaniciId() ?? 0;
        var kiralama = await _kiralamaRepo.DetayliGetirAsync(id);

        // Başkasının kiralamasını iptal edemesin
        if (kiralama == null || kiralama.KullaniciId != kullaniciId)
            return NotFound();

        if (kiralama.Durum != KiralamaDurumu.Beklemede)
        {
            TempData["Hata"] = "Sadece onay bekleyen talepler iptal edilebilir.";
            return RedirectToAction(nameof(Kiralamalarim));
        }

        kiralama.Durum = KiralamaDurumu.IptalEdildi;
        await _kiralamaRepo.SaveAsync();

        // SignalR: yöneticilere iptal bildirimi
        await _bildirim.KiralamaIptalAsync(kiralama, User.AdSoyad(), kiralama.Arac?.TamAd ?? "");

        TempData["Basari"] = "Kiralama talebiniz iptal edildi.";
        return RedirectToAction(nameof(Kiralamalarim));
    }

    public IActionResult ErisimEngellendi() => View();
}
