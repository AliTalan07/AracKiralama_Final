using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AracKiralama.Models.Entities;

/// <summary>
/// FİNAL: Kullanıcı artık ASP.NET Identity'nin IdentityUser sınıfından türüyor.
/// E-posta, kullanıcı adı, şifre hash'i, telefon, kilitleme gibi alanlar Identity'den geliyor.
/// Biz sadece projeye özel alanları ekliyoruz.
/// </summary>
public class Kullanici : IdentityUser<int>
{
    [Required, StringLength(100)]
    public string AdSoyad { get; set; } = string.Empty;

    public bool AktifMi { get; set; } = true;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();
}
