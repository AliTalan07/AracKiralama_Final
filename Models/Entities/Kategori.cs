using System.ComponentModel.DataAnnotations;

namespace AracKiralama.Models.Entities;

public class Kategori : BaseEntity
{
    [Required, StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Aciklama { get; set; }

    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();
}
