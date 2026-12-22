using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AracKiralama.Models.Entities;

public class Kiralama : BaseEntity
{
    public int AracId { get; set; }
    public Arac? Arac { get; set; }

    public int KullaniciId { get; set; }
    public Kullanici? Kullanici { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }
    public decimal ToplamTutar { get; set; }
    public KiralamaDurumu Durum { get; set; } = KiralamaDurumu.Beklemede;

    [StringLength(500)]
    public string? Not { get; set; }

    [NotMapped]
    public int GunSayisi => GunHesapla(BaslangicTarihi, BitisTarihi);

    /// <summary>Teslim ve iade aynı günse 1 gün sayılır.</summary>
    public static int GunHesapla(DateTime baslangic, DateTime bitis)
        => Math.Max(1, (bitis.Date - baslangic.Date).Days);
}
