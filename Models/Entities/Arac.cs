using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralama.Models.Entities;

public class Arac : BaseEntity
{
    [Required, StringLength(20)]
    public string Plaka { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Marka { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Model { get; set; } = string.Empty;

    public int Yil { get; set; }
    public YakitTipi YakitTipi { get; set; }
    public VitesTipi VitesTipi { get; set; }
    public int KoltukSayisi { get; set; } = 5;
    public decimal GunlukFiyat { get; set; }

    [StringLength(250)]
    public string? ResimYolu { get; set; }

    [StringLength(1000)]
    public string? Aciklama { get; set; }

    public bool MusaitMi { get; set; } = true;

    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    public ICollection<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();

    [NotMapped]
    public string TamAd => $"{Marka} {Model}";
}
