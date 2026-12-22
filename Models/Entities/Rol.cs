using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AracKiralama.Models.Entities;

/// <summary>
/// FİNAL: Rol (yetki) tablosu. ASP.NET Identity'nin IdentityRole sınıfından türer.
/// </summary>
public class Rol : IdentityRole<int>
{
    public Rol() { }

    public Rol(string ad, string? aciklama = null) : base(ad)
    {
        Aciklama = aciklama;
    }

    [StringLength(250)]
    public string? Aciklama { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
