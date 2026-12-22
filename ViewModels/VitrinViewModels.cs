using System.ComponentModel.DataAnnotations;
using AracKiralama.Models.Entities;

namespace AracKiralama.ViewModels;

public class VitrinViewModel
{
    public List<Arac> Araclar { get; set; } = new();
    public List<Kategori> Kategoriler { get; set; } = new();
    public int? KategoriId { get; set; }
    public string? Arama { get; set; }
}

public class KiralaViewModel
{
    public int AracId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Alış Tarihi")]
    public DateTime BaslangicTarihi { get; set; } = DateTime.Today.AddDays(1);

    [DataType(DataType.Date)]
    [Display(Name = "İade Tarihi")]
    public DateTime BitisTarihi { get; set; } = DateTime.Today.AddDays(2);

    [StringLength(500)]
    [Display(Name = "Not")]
    public string? Not { get; set; }
}

public class AracDetayViewModel
{
    public Arac Arac { get; set; } = null!;
    public KiralaViewModel Form { get; set; } = new();
}
