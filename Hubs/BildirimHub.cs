using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralama.Hubs;

/// <summary>
/// FİNAL: SignalR hub'ı. Tarayıcılar "/hubs/bildirim" adresine bağlanır.
/// Yönetim paneline giren kullanıcılar (Admin, Personel) "Yoneticiler" grubuna eklenir;
/// yeni kiralama talebi, yeni üye gibi olaylar bu gruba anlık olarak gönderilir.
/// Üyeler de kendi kiralamalarının durum değişikliğini anlık alır.
/// </summary>
[Authorize]
public class BildirimHub : Hub
{
    public const string YoneticiGrubu = "Yoneticiler";

    // Panelde şu an kaç yönetici çevrimiçi (basit sayaç)
    private static int _cevrimiciYonetici;

    private bool YoneticiMi =>
        Context.User != null &&
        (Context.User.IsInRole(Roller.Admin) || Context.User.IsInRole(Roller.Personel));

    public override async Task OnConnectedAsync()
    {
        if (YoneticiMi)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, YoneticiGrubu);
            var sayi = Interlocked.Increment(ref _cevrimiciYonetici);
            await Clients.Group(YoneticiGrubu).SendAsync("CevrimiciYonetici", sayi);
        }

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (YoneticiMi)
        {
            var sayi = Math.Max(0, Interlocked.Decrement(ref _cevrimiciYonetici));
            await Clients.Group(YoneticiGrubu).SendAsync("CevrimiciYonetici", sayi);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
