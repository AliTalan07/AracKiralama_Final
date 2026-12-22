using System.ComponentModel.DataAnnotations;

namespace AracKiralama.Models.Entities;

public enum YakitTipi
{
    Benzin = 1,
    Dizel = 2,
    Hibrit = 3,
    Elektrik = 4,
    LPG = 5
}

public enum VitesTipi
{
    Manuel = 1,
    Otomatik = 2
}

public enum KiralamaDurumu
{
    Beklemede = 1,
    [Display(Name = "Onaylandı")] Onaylandi = 2,
    [Display(Name = "Teslim Edildi")] Teslimde = 3,
    [Display(Name = "Tamamlandı")] Tamamlandi = 4,
    [Display(Name = "İptal Edildi")] IptalEdildi = 5
}

/// <summary>
/// Sistemdeki hazır roller. Bunlar silinemez.
/// Admin   : her şeye erişir (kullanıcı, rol, kategori, şube yönetimi dahil)
/// Personel: yönetim paneline girer; araç ve kiralama işlemlerini yapar
/// Uye     : siteden araç kiralar
/// </summary>
public static class Roller
{
    public const string Admin = "Admin";
    public const string Personel = "Personel";
    public const string Uye = "Uye";

    /// <summary>Yönetim paneline girebilen roller (Authorize attribute'unda kullanılır).</summary>
    public const string PanelErisimi = Admin + "," + Personel;

    public static readonly string[] SistemRolleri = { Admin, Personel, Uye };
}
