namespace AracKiralama.Models.Entities;

/// <summary>
/// Tüm tabloların ortak alanları. Generic repository bu sınıfı kullanır.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}
