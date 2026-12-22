using System.ComponentModel.DataAnnotations;

namespace AracKiralama.Models.Entities;

public class Sube : BaseEntity
{
    [Required, StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Sehir { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Adres { get; set; }

    [StringLength(20)]
    public string? Telefon { get; set; }

    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();
}
