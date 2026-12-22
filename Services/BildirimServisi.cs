using AracKiralama.Helpers;
using AracKiralama.Hubs;
using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralama.Services;

/// <summary>
/// FİNAL: SignalR ile anlık bildirim gönderen servis.
/// Controller'lar doğrudan hub ile uğraşmasın diye bildirimler burada toplandı.
/// </summary>
public interface IBildirimServisi
{
    Task YeniKiralamaAsync(Kiralama kiralama, string musteriAdi, string aracAdi);
    Task KiralamaIptalAsync(Kiralama kiralama, string musteriAdi, string aracAdi);
    Task YeniUyeAsync(Kullanici kullanici);
    Task KiralamaDurumuDegistiAsync(Kiralama kiralama, string aracAdi);
}

public class BildirimServisi : IBildirimServisi
{
    private readonly IHubContext<BildirimHub> _hub;

    public BildirimServisi(IHubContext<BildirimHub> hub)
    {
        _hub = hub;
    }

    /// <summary>Üye siteden kiralama talebi gönderince yöneticilere haber ver.</summary>
    public Task YeniKiralamaAsync(Kiralama kiralama, string musteriAdi, string aracAdi)
        => _hub.Clients.Group(BildirimHub.YoneticiGrubu).SendAsync("YeniKiralama", new
        {
            id = kiralama.Id,
            musteri = musteriAdi,
            arac = aracAdi,
            tarih = $"{kiralama.BaslangicTarihi.Tarih()} - {kiralama.BitisTarihi.Tarih()}",
            tutar = kiralama.ToplamTutar.TL(),
            saat = DateTime.Now.ToString("HH:mm")
        });

    /// <summary>Üye bekleyen talebini iptal edince yöneticilere haber ver.</summary>
    public Task KiralamaIptalAsync(Kiralama kiralama, string musteriAdi, string aracAdi)
        => _hub.Clients.Group(BildirimHub.YoneticiGrubu).SendAsync("KiralamaIptal", new
        {
            id = kiralama.Id,
            musteri = musteriAdi,
            arac = aracAdi,
            saat = DateTime.Now.ToString("HH:mm")
        });

    /// <summary>Yeni üye kaydolunca yöneticilere haber ver.</summary>
    public Task YeniUyeAsync(Kullanici kullanici)
        => _hub.Clients.Group(BildirimHub.YoneticiGrubu).SendAsync("YeniUye", new
        {
            id = kullanici.Id,
            adSoyad = kullanici.AdSoyad,
            email = kullanici.Email,
            saat = DateTime.Now.ToString("HH:mm")
        });

    /// <summary>
    /// Yönetici kiralamanın durumunu değiştirince:
    /// 1) kiralamanın sahibi olan üyeye (sadece ona) bildirim gider,
    /// 2) diğer yöneticilerin ekranındaki liste de güncellenir.
    /// </summary>
    public async Task KiralamaDurumuDegistiAsync(Kiralama kiralama, string aracAdi)
    {
        var veri = new
        {
            id = kiralama.Id,
            arac = aracAdi,
            durum = kiralama.Durum.GorunenAd(),
            durumDeger = (int)kiralama.Durum,
            rozet = kiralama.Durum.RozetSinifi()
        };

        await _hub.Clients.User(kiralama.KullaniciId.ToString()).SendAsync("KiralamaDurumu", veri);
        await _hub.Clients.Group(BildirimHub.YoneticiGrubu).SendAsync("KiralamaGuncellendi", veri);
    }
}
