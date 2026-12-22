using System.ComponentModel.DataAnnotations;
using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AracKiralama.ViewModels;

public class DashboardViewModel
{
    public int AracSayisi { get; set; }
    public int MusaitAracSayisi { get; set; }
    public int KiralamaSayisi { get; set; }
    public int AktifKiralamaSayisi { get; set; }
    public int BekleyenKiralamaSayisi { get; set; }
    public int UyeSayisi { get; set; }
    public int PersonelSayisi { get; set; }
    public decimal ToplamGelir { get; set; }
    public List<Kiralama> SonKiralamalar { get; set; } = new();
    public List<string> KategoriAdlari { get; set; } = new();
    public List<int> KategoriAracSayilari { get; set; } = new();
}

public class KategoriViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "En fazla 50 karakter.")]
    [Display(Name = "Kategori Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}

public class SubeViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şube adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Şube Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Şehir")]
    public string Sehir { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Adres")]
    public string? Adres { get; set; }

    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }
}

public class AracFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Plaka zorunludur.")]
    [StringLength(20)]
    [Display(Name = "Plaka")]
    public string Plaka { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Marka")]
    public string Marka { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Model")]
    public string ModelAdi { get; set; } = string.Empty;

    [Range(1990, 2030, ErrorMessage = "Yıl 1990-2030 arasında olmalıdır.")]
    [Display(Name = "Model Yılı")]
    public int Yil { get; set; } = DateTime.Now.Year;

    [Display(Name = "Yakıt Tipi")]
    public YakitTipi YakitTipi { get; set; } = YakitTipi.Benzin;

    [Display(Name = "Vites")]
    public VitesTipi VitesTipi { get; set; } = VitesTipi.Manuel;

    [Range(2, 9, ErrorMessage = "Koltuk sayısı 2-9 arasında olmalıdır.")]
    [Display(Name = "Koltuk Sayısı")]
    public int KoltukSayisi { get; set; } = 5;

    [Range(1, 1000000, ErrorMessage = "Geçerli bir fiyat giriniz.")]
    [Display(Name = "Günlük Fiyat (₺)")]
    public decimal GunlukFiyat { get; set; }

    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Kiralamaya müsait")]
    public bool MusaitMi { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Şube seçiniz.")]
    [Display(Name = "Şube")]
    public int SubeId { get; set; }

    [Display(Name = "Araç Resmi")]
    public IFormFile? Resim { get; set; }

    public string? MevcutResimYolu { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> Kategoriler { get; set; } = Enumerable.Empty<SelectListItem>();

    [ValidateNever]
    public IEnumerable<SelectListItem> Subeler { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class KiralamaFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Araç seçiniz.")]
    [Display(Name = "Araç")]
    public int AracId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Müşteri seçiniz.")]
    [Display(Name = "Müşteri")]
    public int KullaniciId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Alış Tarihi")]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "İade Tarihi")]
    public DateTime BitisTarihi { get; set; } = DateTime.Today.AddDays(1);

    [Display(Name = "Durum")]
    public KiralamaDurumu Durum { get; set; } = KiralamaDurumu.Beklemede;

    [StringLength(500)]
    [Display(Name = "Not")]
    public string? Not { get; set; }

    public decimal ToplamTutar { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> Araclar { get; set; } = Enumerable.Empty<SelectListItem>();

    [ValidateNever]
    public IEnumerable<SelectListItem> Kullanicilar { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class KullaniciFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Hesap aktif")]
    public bool AktifMi { get; set; } = true;

    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }

    /// <summary>FİNAL: Kullanıcıya atanan roller (birden fazla seçilebilir).</summary>
    [Display(Name = "Roller")]
    public List<string> SeciliRoller { get; set; } = new();

    [ValidateNever]
    public List<string> TumRoller { get; set; } = new();
}

/// <summary>FİNAL: Kullanıcı listesinde rolleri de göstermek için.</summary>
public class KullaniciListeViewModel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public bool AktifMi { get; set; }
    public DateTime OlusturmaTarihi { get; set; }
    public int KiralamaSayisi { get; set; }
    public IList<string> Roller { get; set; } = new List<string>();
}

/// <summary>FİNAL: Rol ekleme / düzenleme formu.</summary>
public class RolViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Rol adı zorunludur.")]
    [StringLength(50)]
    [RegularExpression(@"^[A-Za-z0-9]+$", ErrorMessage = "Rol adında boşluk ve Türkçe karakter kullanmayın (ör. Muhasebe).")]
    [Display(Name = "Rol Adı")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}

/// <summary>FİNAL: Rol listesi satırı.</summary>
public class RolListeViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public int KullaniciSayisi { get; set; }
    public bool SistemRoluMu { get; set; }
}
