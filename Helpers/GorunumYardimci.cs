using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using AracKiralama.Guvenlik;
using AracKiralama.Models.Entities;

namespace AracKiralama.Helpers;

public static class GorunumYardimci
{
    private static readonly CultureInfo Tr = new("tr-TR");

    /// <summary>1500.5 → "1.500,50 ₺"</summary>
    public static string TL(this decimal tutar) => tutar.ToString("N2", Tr) + " ₺";

    public static string Tarih(this DateTime tarih) => tarih.ToString("dd.MM.yyyy", Tr);

    /// <summary>Enum'un [Display(Name)] değerini döner, yoksa kendi adını.</summary>
    public static string GorunenAd(this Enum deger)
    {
        var uye = deger.GetType().GetMember(deger.ToString()).FirstOrDefault();
        return uye?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }

    public static string RozetSinifi(this KiralamaDurumu durum) => durum switch
    {
        KiralamaDurumu.Beklemede => "bg-warning text-dark",
        KiralamaDurumu.Onaylandi => "bg-info text-dark",
        KiralamaDurumu.Teslimde => "bg-primary",
        KiralamaDurumu.Tamamlandi => "bg-success",
        KiralamaDurumu.IptalEdildi => "bg-secondary",
        _ => "bg-light text-dark"
    };

    /// <summary>Giriş yapan kullanıcının Id'si (Identity cookie'sindeki NameIdentifier claim'i).</summary>
    public static int? KullaniciId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    /// <summary>Giriş yapan kullanıcının adı soyadı (KullaniciClaimsFactory'nin eklediği claim).</summary>
    public static string AdSoyad(this ClaimsPrincipal user)
        => user.FindFirst(KullaniciClaimsFactory.AdSoyadClaim)?.Value ?? user.Identity?.Name ?? "";

    /// <summary>Yönetim paneline girebilen bir rolde mi? (Admin veya Personel)</summary>
    public static bool PanelYetkisiVar(this ClaimsPrincipal user)
        => user.IsInRole(Roller.Admin) || user.IsInRole(Roller.Personel);
}
